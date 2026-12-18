using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using VeterinaryClinic.Domain.Shared.Enums;

namespace VeterinaryClinic.Client.Services;

/// <summary>
/// Формирует подписи для таблиц и списков выбора
/// </summary>
public static class Labels
{
    /// <summary>
    /// Возвращает название вида животного на русском языке
    /// </summary>
    /// <param name="type">Вид животного</param>
    /// <returns>Название вида</returns>
    public static string Caption(this AnimalType type) => type switch
    {
        AnimalType.Dog => "Собака",
        AnimalType.Cat => "Кошка",
        AnimalType.Bird => "Птица",
        AnimalType.Rabbit => "Кролик",
        AnimalType.Reptile => "Рептилия",
        AnimalType.Rodent => "Грызун",
        _ => "Неизвестный вид"
    };

    /// <summary>
    /// Формирует полное имя владельца питомца
    /// </summary>
    /// <param name="owner">Владелец питомца</param>
    /// <returns>Фамилия, имя и отчество при наличии</returns>
    public static string FullName(this OwnerDto owner) =>
        $"{owner.LastName} {owner.FirstName} {owner.Patronymic}".TrimEnd();

    /// <summary>
    /// Формирует полное имя ветеринара
    /// </summary>
    /// <param name="vet">Ветеринар клиники</param>
    /// <returns>Фамилия, имя и отчество при наличии</returns>
    public static string FullName(this VeterinarianDto vet) =>
        $"{vet.LastName} {vet.FirstName} {vet.Patronymic}".TrimEnd();

    /// <summary>
    /// Формирует строку приёма для регистратуры и аналитических отчётов
    /// </summary>
    /// <param name="item">Данные приёма</param>
    /// <param name="pets">Список питомцев</param>
    /// <param name="vets">Список ветеринаров</param>
    /// <returns>Дата, кличка, имя врача, кабинет и тип приёма</returns>
    public static string[] Visit(AppointmentDto item, PetDto[] pets, VeterinarianDto[] vets) =>
    [
        item.AppointmentDate.ToString("dd.MM.yyyy HH:mm:ss"),
        pets.FirstOrDefault(p => p.Id == item.PetId)?.Name ?? "—",
        vets.FirstOrDefault(v => v.Id == item.VeterinarianId)?.FullName() ?? "—",
        item.RoomNumber.ToString(), item.IsRepeated ? "Повторный" : "Первичный"
    ];
}
