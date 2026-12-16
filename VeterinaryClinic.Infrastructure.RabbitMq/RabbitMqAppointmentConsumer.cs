using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using VeterinaryClinic.Application.Contracts.Appointments;

namespace VeterinaryClinic.Infrastructure.RabbitMq;

/// <summary>
/// Получает контракты приёмов и сохраняет их через прикладной сервис.
/// </summary>
/// <param name="connection">Подключение к брокеру.</param>
/// <param name="scopeFactory">Фабрика областей зависимостей.</param>
/// <param name="configuration">Настройки очереди и обменника.</param>
/// <param name="logger">Журнал получателя.</param>
public sealed class RabbitMqAppointmentConsumer(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<RabbitMqAppointmentConsumer> logger) : BackgroundService
{
    /// <summary>
    /// Имя обменника RabbitMQ
    /// </summary>
    private readonly string _exchange = configuration["RabbitMQ:ExchangeName"]
        ?? throw new InvalidOperationException("Не задан RabbitMQ:ExchangeName");
    /// <summary>
    /// Имя очереди контрактов приёмов
    /// </summary>
    private readonly string _queue = configuration["RabbitMQ:QueueName"]
        ?? throw new InvalidOperationException("Не задан RabbitMQ:QueueName");
    /// <summary>
    /// Ключ маршрутизации контрактов приёмов
    /// </summary>
    private readonly string _routingKey = configuration["RabbitMQ:RoutingKey"]
        ?? throw new InvalidOperationException("Не задан RabbitMQ:RoutingKey");

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        await channel.ExchangeDeclareAsync(_exchange, ExchangeType.Direct,
            durable: true, autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(_queue, durable: true, exclusive: false,
            autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueBindAsync(_queue, _exchange, _routingKey, cancellationToken: stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, delivery) => ReceiveAsync(channel, delivery);
        await channel.BasicConsumeAsync(queue: _queue, autoAck: false, consumer: consumer,
            cancellationToken: stoppingToken);
        logger.LogInformation("Начат приём контрактов из очереди {QueueName}", _queue);

        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }

    /// <summary>
    /// Десериализует контракт, передаёт его прикладному сервису и подтверждает либо отклоняет сообщение
    /// </summary>
    /// <param name="channel">Канал RabbitMQ для подтверждения доставки</param>
    /// <param name="delivery">Данные доставленного сообщения</param>
    private async Task ReceiveAsync(IChannel channel, BasicDeliverEventArgs delivery)
    {
        var cancellationToken = delivery.CancellationToken;
        AppointmentDto saved;
        try
        {
            var request = JsonSerializer.Deserialize<SaveAppointmentRequest>(delivery.Body.Span)
                ?? throw new JsonException("Получен пустой контракт приёма");

            // Время приёма задаётся без часового пояса.
            request = request with
            {
                AppointmentDate = DateTime.SpecifyKind(request.AppointmentDate, DateTimeKind.Unspecified)
            };

            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IAppointmentService>();
            saved = await service.CreateAsync(request, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return;
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException or InvalidOperationException)
        {
            logger.LogWarning(exception, "Отклонён контракт приёма");
            await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: false,
                cancellationToken: cancellationToken);
            return;
        }
        catch (Exception exception)
        {
            var requeue = !delivery.Redelivered;
            logger.LogError(exception, "Ошибка сохранения приёма. Возврат в очередь: {Requeue}", requeue);
            await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: requeue,
                cancellationToken: cancellationToken);
            return;
        }

        // Подтверждаем сообщение только после успешного сохранения приёма.
        await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false,
            cancellationToken: cancellationToken);
        logger.LogInformation("Сохранён приём с Id {Id}", saved.Id);
    }
}
