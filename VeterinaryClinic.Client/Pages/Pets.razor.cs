using System.Globalization;
using Microsoft.AspNetCore.Components;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Client.Services;

namespace VeterinaryClinic.Client.Pages;

/// <summary>
/// Показывает питомцев с их породами и владельцами
/// </summary>
public partial class Pets
{
    /// <summary>
    /// Клиент для загрузки связанных записей
    /// </summary>
    [Inject] private ClinicApi Api { get; set; } = default!;

    /// <summary>
    /// Породы питомцев
    /// </summary>
    private BreedDto[] _breeds = [];

    /// <summary>
    /// Владельцы питомцев
    /// </summary>
    private OwnerDto[] _owners = [];

    /// <summary>
    /// Кличка
    /// </summary>
    private string _name = "";

    /// <summary>
    /// Идентификатор породы
    /// </summary>
    private int? _breedId;

    /// <summary>
    /// Дата рождения
    /// </summary>
    private DateOnly _birthDate;

    /// <summary>
    /// Вес, кг
    /// </summary>
    private double _weight;

    /// <summary>
    /// Идентификатор владельца
    /// </summary>
    private int? _ownerId;

    /// <summary>
    /// Загружает данные для списков выбора и подписей в таблице
    /// </summary>
    /// <param name="token">Токен отмены запроса</param>
    private async Task LoadRelatedAsync(CancellationToken token)
    {
        _breeds = await Api.GetAsync<BreedDto[]>("breeds", token);
        _owners = await Api.GetAsync<OwnerDto[]>("owners", token);
    }

    /// <summary>
    /// Заполняет поля формы при создании или изменении записи
    /// </summary>
    /// <param name="item">Выбранная запись или null для новой записи</param>
    private void Prepare(PetDto? item)
    {
        _name = item?.Name ?? "";
        _breedId = item?.BreedId;
        _birthDate = item?.BirthDate ?? DateOnly.FromDateTime(DateTime.Today);
        _weight = item?.Weight ?? 1;
        _ownerId = item?.OwnerId;
    }

    /// <summary>
    /// Собирает введённые данные для отправки в API
    /// </summary>
    /// <returns>Контракт сохранения</returns>
    private SavePetRequest Request() =>
        new(_name.Trim(), _breedId.GetValueOrDefault(), _birthDate, _weight, _ownerId);

    /// <summary>
    /// Формирует строку таблицы для выбранной записи
    /// </summary>
    /// <param name="item">Данные из API</param>
    /// <returns>Значения в порядке следования столбцов</returns>
    private string[] Cells(PetDto item) =>
    [
        item.Name,
        _breeds.FirstOrDefault(b => b.Id == item.BreedId)?.Name ?? "—",
        item.BirthDate.ToString("dd.MM.yyyy"),
        item.Weight.ToString("G", CultureInfo.GetCultureInfo("ru-RU")),
        _owners.FirstOrDefault(o => o.Id == item.OwnerId)?.FullName() ?? "Без владельца"
    ];
}
