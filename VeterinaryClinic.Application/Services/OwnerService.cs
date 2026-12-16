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
/// Выполняет операции с ресурсом «владелец»
/// </summary>
/// <param name="owners">Репозиторий владельцев</param>
/// <param name="pets">Репозиторий питомцев</param>
/// <param name="analytics">Сервис аналитических запросов по владельцам</param>
public sealed class OwnerService(IRepository<Owner> owners, IRepository<Pet> pets, IOwnerAnalytics analytics) : IOwnerService
{
    /// <summary>
    /// Проверяет заполнение обязательных данных владельца
    /// </summary>
    /// <param name="x">Проверяемые данные владельца</param>
    /// <exception cref="ArgumentException">Переданы недопустимые данные</exception>
    private static void Validate(SaveOwnerRequest x)
    {
        if (string.IsNullOrWhiteSpace(x.FirstName) || string.IsNullOrWhiteSpace(x.LastName) ||
            string.IsNullOrWhiteSpace(x.Phone) || string.IsNullOrWhiteSpace(x.Address))
            throw new ArgumentException("Необходимо заполнить данные владельца");
    }

    /// <summary>
    /// Возвращает список владельцев животных
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список владельцев</returns>
    public async Task<IReadOnlyList<OwnerDto>> OwnersAsync(CancellationToken cancellationToken = default) => (await owners.GetAllAsync(cancellationToken)).Select(DtoMapper.Map).ToArray();

    /// <summary>
    /// Находит владельца по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные владельца или null, если запись не найдена</returns>
    public async Task<OwnerDto?> GetAsync(int id, CancellationToken cancellationToken = default) => (await owners.GetAsync(id, cancellationToken)) is { } o ? DtoMapper.Map(o) : null;

    /// <summary>
    /// Создаёт владельца на основе переданных данных
    /// </summary>
    /// <param name="x">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public async Task<OwnerDto> CreateAsync(SaveOwnerRequest x, CancellationToken cancellationToken = default)
    {

        Validate(x);
        return DtoMapper.Map((await owners.CreateAsync(new Owner
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Patronymic = x.Patronymic,
            Phone = x.Phone,
            Address = x.Address
        }, cancellationToken)));
    }


    /// <summary>
    /// Обновляет владельца по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="x">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public async Task<OwnerDto> UpdateAsync(int id, SaveOwnerRequest x, CancellationToken cancellationToken = default)
    {

        Validate(x);
        return DtoMapper.Map((await owners.UpdateAsync(id, o =>
        {
            o.FirstName = x.FirstName; o.LastName = x.LastName;
            o.Patronymic = x.Patronymic; o.Phone = x.Phone; o.Address = x.Address;
        }, cancellationToken)));
    }


    /// <summary>
    /// Удаляет владельца по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public async Task DeleteOwnerAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var owner = await owners.GetAsync(id, cancellationToken);

        if (owner is null)
            return;

        await owners.RemoveAsync(id, cancellationToken);

        foreach (var pet in owner.Pets.ToArray())
        {
            pet.ChangeOwner(null);
        }
    }


    /// <summary>
    /// Возвращает владельцев, у которых зарегистрировано несколько животных
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список владельцев нескольких питомцев</returns>
    public async Task<IReadOnlyList<OwnerDto>> OwnersWithMultiplePetsAsync(CancellationToken cancellationToken = default)
        => (await analytics.OwnersWithMultiplePetsAsync(cancellationToken)).Select(DtoMapper.Map).ToArray();

    /// <summary>
    /// Возвращает животных указанного владельца
    /// </summary>
    /// <param name="id">Идентификатор владельца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список питомцев владельца</returns>
    public async Task<IReadOnlyList<PetDto>> PetsByOwnerAsync(int id, CancellationToken cancellationToken = default)
    {

        if ((await owners.GetAsync(id, cancellationToken)) is null) throw new KeyNotFoundException($"Владелец {id} не найден");
        return (await pets.FindAsync(p => p.Owner != null && p.Owner.Id == id, cancellationToken)).Select(DtoMapper.Map).ToArray();
    }
}
