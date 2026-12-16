using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
namespace VeterinaryClinic.Application.Contracts.Appointments;

/// <summary>
/// Операции сервиса приёмов
/// </summary>
public interface IAppointmentService
{
    /// <summary>
    /// Возвращает все записи на приём.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список приёмов</returns>
    public Task<IReadOnlyList<AppointmentDto>> AppointmentsAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Находит приём по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор приёма</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные приёма или null, если запись не найдена</returns>
    public Task<AppointmentDto?> GetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Создаёт приём на основе переданных данных.
    /// </summary>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public Task<AppointmentDto> CreateAsync(SaveAppointmentRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Обновляет приём по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор приёма</param>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public Task<AppointmentDto> UpdateAsync(int id, SaveAppointmentRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Удаляет приём по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор приёма</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public Task DeleteAppointmentAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает записи на приём за указанный месяц и для заданного кабинета.
    /// </summary>
    /// <param name="room">Номер кабинета</param>
    /// <param name="today">Дата, определяющая месяц отбора</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список приёмов за указанный месяц</returns>
    public Task<IReadOnlyList<AppointmentDto>> AppointmentsThisMonthAsync(int room, DateTime today, CancellationToken cancellationToken = default);
}
