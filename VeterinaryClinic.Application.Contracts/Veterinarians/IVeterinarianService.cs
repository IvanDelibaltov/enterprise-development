using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
namespace VeterinaryClinic.Application.Contracts.Veterinarians;

/// <summary>
/// Операции сервиса ветеринаров
/// </summary>
public interface IVeterinarianService
{
    /// <summary>
    /// Возвращает список ветеринаров клиники.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список ветеринаров</returns>
    public Task<IReadOnlyList<VeterinarianDto>> VeterinariansAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Находит ветеринара по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ветеринара</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные ветеринара или null, если запись не найдена</returns>
    public Task<VeterinarianDto?> GetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Создаёт ветеринара на основе переданных данных.
    /// </summary>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public Task<VeterinarianDto> CreateAsync(SaveVeterinarianRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Обновляет ветеринара по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ветеринара</param>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public Task<VeterinarianDto> UpdateAsync(int id, SaveVeterinarianRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Удаляет ветеринара по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ветеринара</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public Task DeleteVeterinarianAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает ветеринаров, работающих с указанным видом животных.
    /// </summary>
    /// <param name="species">Вид животного</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список ветеринаров, работающих с указанным видом животных</returns>
    public Task<IReadOnlyList<VeterinarianDto>> VeterinariansBySpeciesAsync(VeterinaryClinic.Domain.Shared.Enums.AnimalType species, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает животных, обслуживаемых указанным ветеринаром.
    /// </summary>
    /// <param name="id">Идентификатор ветеринара</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список питомцев ветеринара без повторов</returns>
    public Task<IReadOnlyList<PetDto>> PetsByVeterinarianAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает записи на приём к указанному ветеринару.
    /// </summary>
    /// <param name="id">Идентификатор ветеринара</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список приёмов ветеринара</returns>
    public Task<IReadOnlyList<AppointmentDto>> AppointmentsByVeterinarianAsync(int id, CancellationToken cancellationToken = default);
}
