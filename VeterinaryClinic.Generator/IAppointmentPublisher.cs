using VeterinaryClinic.Application.Contracts.Appointments;

namespace VeterinaryClinic.Generator;

/// <summary>
/// Контракт отправки сгенерированных приёмов
/// </summary>
public interface IAppointmentPublisher
{
    /// <summary>
    /// Отправляет партию приёмов
    /// </summary>
    /// <param name="appointments">Контракты приёмов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task PublishAsync(IReadOnlyList<SaveAppointmentRequest> appointments, CancellationToken cancellationToken);
}
