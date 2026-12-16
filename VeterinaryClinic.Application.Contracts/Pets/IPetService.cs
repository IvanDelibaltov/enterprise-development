using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
namespace VeterinaryClinic.Application.Contracts.Pets;

/// <summary>
/// Операции сервиса питомцев
/// </summary>
public interface IPetService
{
    /// <summary>
    /// Возвращает список животных клиники.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список питомцев</returns>
    public Task<IReadOnlyList<PetDto>> PetsAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Находит животное по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные питомца или null, если запись не найдена</returns>
    public Task<PetDto?> GetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Создаёт животное на основе переданных данных.
    /// </summary>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public Task<PetDto> CreateAsync(SavePetRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Обновляет животное по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public Task<PetDto> UpdateAsync(int id, SavePetRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Удаляет животное по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public Task DeletePetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает владельца указанного животного.
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Владелец питомца или null, если владелец не назначен</returns>
    public Task<OwnerDto?> OwnerByPetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает записи на приём указанного животного.
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список приёмов питомца</returns>
    public Task<IReadOnlyList<AppointmentDto>> AppointmentsByPetAsync(int id, CancellationToken cancellationToken = default);
}
