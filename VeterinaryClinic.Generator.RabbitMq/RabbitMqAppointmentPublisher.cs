using System.Text.Json;
using RabbitMQ.Client;
using VeterinaryClinic.Application.Contracts.Appointments;

namespace VeterinaryClinic.Generator.RabbitMq;

/// <summary>
/// Публикует контракты приёмов в RabbitMQ с подтверждением от брокера.
/// </summary>
/// <param name="connection">Подключение к брокеру.</param>
/// <param name="configuration">Настройки очереди и обменника.</param>
public sealed class RabbitMqAppointmentPublisher(
    IConnection connection, IConfiguration configuration) : IAppointmentPublisher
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
    public async Task PublishAsync(IReadOnlyList<SaveAppointmentRequest> appointments,
        CancellationToken cancellationToken)
    {
        var options = new CreateChannelOptions(publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);
        await using var channel = await connection.CreateChannelAsync(options, cancellationToken);

        await channel.ExchangeDeclareAsync(_exchange, ExchangeType.Direct,
            durable: true, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(_queue, durable: true, exclusive: false,
            autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueBindAsync(_queue, _exchange, _routingKey,
            cancellationToken: cancellationToken);

        var properties = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };

        foreach (var appointment in appointments)
        {
            await channel.BasicPublishAsync(exchange: _exchange, routingKey: _routingKey,
                mandatory: true, basicProperties: properties,
                body: JsonSerializer.SerializeToUtf8Bytes(appointment),
                cancellationToken: cancellationToken);
        }
    }
}
