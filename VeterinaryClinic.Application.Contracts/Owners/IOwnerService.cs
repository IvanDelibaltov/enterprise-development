using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
namespace VeterinaryClinic.Application.Contracts.Owners;

/// <summary>
/// Операции сервиса владельцев
/// </summary>
public interface IOwnerService
{
    /// <summary>
    /// Возвращает список владельцев животных.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список владельцев</returns>
    public Task<IReadOnlyList<OwnerDto>> OwnersAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Находит владельца по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные владельца или null, если запись не найдена</returns>
    public Task<OwnerDto?> GetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Создаёт владельца на основе переданных данных.
    /// </summary>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public Task<OwnerDto> CreateAsync(SaveOwnerRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Обновляет владельца по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public Task<OwnerDto> UpdateAsync(int id, SaveOwnerRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Удаляет владельца по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public Task DeleteOwnerAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает владельцев, у которых зарегистрировано несколько животных.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список владельцев нескольких питомцев</returns>
    public Task<IReadOnlyList<OwnerDto>> OwnersWithMultiplePetsAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает животных указанного владельца.
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список питомцев владельца</returns>
    public Task<IReadOnlyList<PetDto>> PetsByOwnerAsync(int id, CancellationToken cancellationToken = default);
}
