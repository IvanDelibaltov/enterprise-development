using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using VeterinaryClinic.Domain.Models;
using VeterinaryClinic.Domain.Repositories;

namespace VeterinaryClinic.Application.Services;

/// <summary>
/// Выполняет операции с ресурсом «специализация»
/// </summary>
/// <param name="specializations">Репозиторий специализаций</param>
/// <param name="veterinarians">Репозиторий ветеринаров</param>
public sealed class SpecializationService(IRepository<Specialization> specializations, IRepository<Veterinarian> veterinarians) : ISpecializationService
{
    /// <summary>
    /// Проверяет название специализации и допустимость вида животного
    /// </summary>
    /// <param name="x">Проверяемые данные специализации</param>
    /// <exception cref="ArgumentException">Переданы недопустимые данные</exception>
    private static void Validate(SaveSpecializationRequest x)
    {
        if (string.IsNullOrWhiteSpace(x.Name) || !Enum.IsDefined(x.AnimalType))
            throw new ArgumentException("Некорректные данные специализации");
    }
    /// <summary>
    /// Возвращает список специализаций ветеринаров
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список специализаций</returns>
    public async Task<IReadOnlyList<SpecializationDto>> SpecializationsAsync(CancellationToken cancellationToken = default) => (await specializations.GetAllAsync(cancellationToken)).Select(DtoMapper.Map).ToArray();

    /// <summary>
    /// Находит специализацию по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор специализации</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные специализации или null, если запись не найдена</returns>
    public async Task<SpecializationDto?> GetAsync(int id, CancellationToken cancellationToken = default) => (await specializations.GetAsync(id, cancellationToken)) is { } s ? DtoMapper.Map(s) : null;

    /// <summary>
    /// Создаёт специализацию на основе переданных данных
    /// </summary>
    /// <param name="x">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public async Task<SpecializationDto> CreateAsync(SaveSpecializationRequest x, CancellationToken cancellationToken = default)
    {

        Validate(x);
        await EnsureUniqueAsync(x, null, cancellationToken);
        return DtoMapper.Map((await specializations.CreateAsync(new Specialization
        { Name = x.Name.Trim(), AnimalType = x.AnimalType }, cancellationToken)));
    }


    /// <summary>
    /// Обновляет специализацию по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор специализации</param>
    /// <param name="x">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public async Task<SpecializationDto> UpdateAsync(int id, SaveSpecializationRequest x, CancellationToken cancellationToken = default)
    {

        Validate(x);
        var current = (await specializations.GetAsync(id, cancellationToken)) ?? throw new KeyNotFoundException($"Специализация {id} не найдена");
        await EnsureUniqueAsync(x, id, cancellationToken);
        if (current.AnimalType != x.AnimalType && (await veterinarians.AnyAsync(v => v.Specialization.Id == id, cancellationToken)))
            throw new InvalidOperationException("Нельзя изменить вид используемой специализации");
        return DtoMapper.Map((await specializations.UpdateAsync(id, s => { s.Name = x.Name.Trim(); s.AnimalType = x.AnimalType; }, cancellationToken)));
    }


    /// <summary>
    /// Удаляет специализацию по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор специализации</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public async Task DeleteSpecializationAsync(int id, CancellationToken cancellationToken = default)
    {

        if ((await veterinarians.AnyAsync(v => v.Specialization.Id == id, cancellationToken)))
            throw new InvalidOperationException("Специализация используется");
        await specializations.RemoveAsync(id, cancellationToken);
    }


    /// <summary>
    /// Возвращает ветеринаров заданной специализации
    /// </summary>
    /// <param name="id">Идентификатор специализации</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список ветеринаров указанной специализации</returns>
    public async Task<IReadOnlyList<VeterinarianDto>> VeterinariansBySpecializationAsync(int id, CancellationToken cancellationToken = default)
    {

        if ((await specializations.GetAsync(id, cancellationToken)) is null) throw new KeyNotFoundException($"Специализация {id} не найдена");
        return (await veterinarians.FindAsync(v => v.Specialization.Id == id, cancellationToken)).Select(DtoMapper.Map).ToArray();
    }

    /// <summary>
    /// Проверяет уникальность названия специализации для вида животного
    /// </summary>
    /// <param name="x">Данные специализации</param>
    /// <param name="exceptId">Идентификатор специализации, исключаемой при обновлении</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <exception cref="InvalidOperationException">Специализация уже существует</exception>
    private async Task EnsureUniqueAsync(SaveSpecializationRequest x, int? exceptId, CancellationToken cancellationToken)
    {
        if (await specializations.AnyAsync(s => s.Id != exceptId && s.AnimalType == x.AnimalType &&
            s.Name.ToLower() == x.Name.Trim().ToLower(), cancellationToken))
            throw new InvalidOperationException("Специализация уже существует");
    }
}
