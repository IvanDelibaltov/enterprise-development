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
/// Выполняет операции с ресурсом «питомец»
/// </summary>
/// <param name="pets">Репозиторий питомцев</param>
/// <param name="breeds">Репозиторий пород</param>
/// <param name="owners">Репозиторий владельцев</param>
/// <param name="appointments">Репозиторий приёмов</param>
public sealed class PetService(IRepository<Pet> pets, IRepository<Breed> breeds, IRepository<Owner> owners, IRepository<Appointment> appointments) : IPetService
{
    /// <summary>
    /// Проверяет кличку, вес и дату рождения питомца
    /// </summary>
    /// <param name="x">Проверяемые данные питомца</param>
    /// <exception cref="ArgumentException">Переданы недопустимые данные</exception>
    private static void Validate(SavePetRequest x)
    {
        if (string.IsNullOrWhiteSpace(x.Name) || x.Weight <= 0 || !double.IsFinite(x.Weight) ||
            x.BirthDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Некорректные данные питомца");
    }

    /// <summary>
    /// Возвращает список животных клиники
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список питомцев</returns>
    public async Task<IReadOnlyList<PetDto>> PetsAsync(CancellationToken cancellationToken = default) => (await pets.GetAllAsync(cancellationToken)).Select(DtoMapper.Map).ToArray();

    /// <summary>
    /// Находит животное по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные питомца или null, если запись не найдена</returns>
    public async Task<PetDto?> GetAsync(int id, CancellationToken cancellationToken = default) => (await pets.GetAsync(id, cancellationToken)) is { } p ? DtoMapper.Map(p) : null;

    /// <summary>
    /// Создаёт животное на основе переданных данных
    /// </summary>
    /// <param name="x">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные созданного ресурса</returns>
    public async Task<PetDto> CreateAsync(SavePetRequest x, CancellationToken cancellationToken = default)
    {

        Validate(x);
        var breed = (await breeds.GetAsync(x.BreedId, cancellationToken)) ?? throw new ArgumentException("Порода не найдена");
        var owner = await ResolveOwnerAsync(x.OwnerId, cancellationToken);
        var pet = new Pet
        {
            Name = x.Name,
            Breed = breed,
            BirthDate = x.BirthDate,
            Weight = x.Weight
        };
        pet.ChangeOwner(owner);
        var saved = await pets.CreateAsync(pet, cancellationToken);
        return DtoMapper.Map(saved);
    }


    /// <summary>
    /// Обновляет животное по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="x">Данные для сохранения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные обновлённого ресурса</returns>
    public async Task<PetDto> UpdateAsync(int id, SavePetRequest x, CancellationToken cancellationToken = default)
    {

        Validate(x);
        var breed = (await breeds.GetAsync(x.BreedId, cancellationToken)) ?? throw new ArgumentException("Порода не найдена");
        var owner = await ResolveOwnerAsync(x.OwnerId, cancellationToken);
        if ((await appointments.AnyAsync(a => a.Pet.Id == id && a.Veterinarian.Specialization.AnimalType != breed.AnimalType, cancellationToken)))
            throw new InvalidOperationException("Порода несовместима с существующими приёмами");
        return DtoMapper.Map((await pets.UpdateAsync(id, p =>
        {
            p.Name = x.Name; p.Breed = breed;
            p.Weight = x.Weight; p.BirthDate = x.BirthDate; p.ChangeOwner(owner);
        }, cancellationToken)));
    }


    /// <summary>
    /// Удаляет животное по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public async Task DeletePetAsync(int id, CancellationToken cancellationToken = default)
    {

        var pet = (await pets.GetAsync(id, cancellationToken));
        if (pet is null) return;
        if ((await appointments.AnyAsync(a => a.Pet.Id == id, cancellationToken))) throw new InvalidOperationException("У питомца есть записи на приём");
        pet.ChangeOwner(null);
        await pets.RemoveAsync(id, cancellationToken);
    }


    /// <summary>
    /// Возвращает записи на приём указанного животного
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список приёмов питомца</returns>
    public async Task<IReadOnlyList<AppointmentDto>> AppointmentsByPetAsync(int id, CancellationToken cancellationToken = default)
    {

        if ((await pets.GetAsync(id, cancellationToken)) is null) throw new KeyNotFoundException($"Питомец {id} не найден");
        return (await appointments.FindAsync(a => a.Pet.Id == id, cancellationToken)).OrderBy(a => a.AppointmentDate)
            .Select(DtoMapper.Map).ToArray();
    }


    /// <summary>
    /// Возвращает владельца указанного животного
    /// </summary>
    /// <param name="id">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Владелец питомца или null, если владелец не назначен</returns>
    public async Task<OwnerDto?> OwnerByPetAsync(int id, CancellationToken cancellationToken = default)
    {

        var pet = (await pets.GetAsync(id, cancellationToken)) ?? throw new KeyNotFoundException($"Питомец {id} не найден");
        return pet.Owner is { } o ? DtoMapper.Map(o) : null;
    }

    /// <summary>
    /// Получает владельца по идентификатору, если он указан
    /// </summary>
    /// <param name="id">Идентификатор владельца или null</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Владелец или null, если идентификатор не указан</returns>
    /// <exception cref="ArgumentException">Владелец не найден</exception>
    private async Task<Owner?> ResolveOwnerAsync(int? id, CancellationToken cancellationToken)
    {
        if (id is not int ownerId) return null;
        return await owners.GetAsync(ownerId, cancellationToken) ?? throw new ArgumentException("Владелец не найден");
    }
}
