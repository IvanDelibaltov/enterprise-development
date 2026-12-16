using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
namespace VeterinaryClinic.Application.Contracts.Breeds;

/// <summary>
/// Операции сервиса пород
/// </summary>
public interface IBreedService
{
    /// <summary>
    /// Возвращает список пород животных.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список пород</returns>
    public Task<IReadOnlyList<BreedDto>> BreedsAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Находит породу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор породы</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные породы или null, если запись не найдена</returns>
    public Task<BreedDto?> GetAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Создаёт породу на основе переданных данных.
    /// </summary>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public Task<BreedDto> CreateAsync(SaveBreedRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Обновляет породу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор породы</param>
    /// <param name="request">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public Task<BreedDto> UpdateAsync(int id, SaveBreedRequest request, CancellationToken cancellationToken = default);
    /// <summary>
    /// Удаляет породу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор породы</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public Task DeleteBreedAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Подсчитывает повторные приёмы животных указанной породы.
    /// </summary>
    /// <param name="breedId">Идентификатор породы</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Количество повторных приёмов</returns>
    public Task<int> RepeatedAppointmentsAsync(int breedId, CancellationToken cancellationToken = default);
    /// <summary>
    /// Возвращает животных указанной породы.
    /// </summary>
    /// <param name="id">Идентификатор породы</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список питомцев указанной породы</returns>
    public Task<IReadOnlyList<PetDto>> PetsByBreedAsync(int id, CancellationToken cancellationToken = default);
}
