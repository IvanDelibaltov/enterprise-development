using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace VeterinaryClinic.Generator;

/// <summary>
/// Фоновая служба генерации и отправки приёмов партиями
/// </summary>
/// <param name="options">Настройки генерации</param>
/// <param name="generator">Генератор контрактов</param>
/// <param name="publisher">Отправитель контрактов</param>
/// <param name="logger">Журнал службы</param>
public sealed class AppointmentGeneratorService(
    IOptions<AppointmentGeneratorOptions> options,
    AppointmentGenerator generator,
    IAppointmentPublisher publisher,
    ILogger<AppointmentGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var remaining = settings.PayloadLimit;
        logger.LogInformation("Начата генерация {Count} приёмов", remaining);

        while (remaining > 0)
        {
            stoppingToken.ThrowIfCancellationRequested();
            var appointments = generator.Generate(Math.Min(settings.BatchSize, remaining));
            await publisher.PublishAsync(appointments, stoppingToken);
            remaining -= appointments.Count;

            logger.LogInformation("Подтверждена публикация {Count} приёмов, осталось {Remaining}",
                appointments.Count, remaining);

            if (remaining > 0)
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitTimeSeconds), stoppingToken);
        }

        logger.LogInformation("Генерация приёмов завершена");
    }
}
