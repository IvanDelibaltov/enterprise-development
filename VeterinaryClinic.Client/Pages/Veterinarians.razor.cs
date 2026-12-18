using Microsoft.AspNetCore.Components;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using VeterinaryClinic.Client.Services;

namespace VeterinaryClinic.Client.Pages;

/// <summary>
/// Показывает ветеринаров и их специализации
/// </summary>
public partial class Veterinarians
{
    /// <summary>
    /// Клиент для загрузки связанных записей
    /// </summary>
    [Inject] private ClinicApi Api { get; set; } = default!;

    /// <summary>
    /// Специализации ветеринаров
    /// </summary>
    private SpecializationDto[] _specializations = [];

    /// <summary>
    /// Фамилия
    /// </summary>
    private string _lastName = "";

    /// <summary>
    /// Имя
    /// </summary>
    private string _firstName = "";

    /// <summary>
    /// Отчество
    /// </summary>
    private string? _patronymic;

    /// <summary>
    /// Телефон
    /// </summary>
    private string _phone = "";

    /// <summary>
    /// Номер паспорта
    /// </summary>
    private string _passportNumber = "";

    /// <summary>
    /// Дата рождения
    /// </summary>
    private DateOnly _birthDate;

    /// <summary>
    /// Идентификатор специализации
    /// </summary>
    private int? _specializationId;

    /// <summary>
    /// Стаж в годах
    /// </summary>
    private int _experienceYears;

    /// <summary>
    /// Загружает данные для списков выбора и подписей в таблице
    /// </summary>
    /// <param name="token">Токен отмены запроса</param>
    private async Task LoadRelatedAsync(CancellationToken token)
    {
        _specializations = await Api.GetAsync<SpecializationDto[]>("specializations", token);
    }

    /// <summary>
    /// Заполняет поля формы при создании или изменении записи
    /// </summary>
    /// <param name="item">Выбранная запись или null для новой записи</param>
    private void Prepare(VeterinarianDto? item)
    {
        _lastName = item?.LastName ?? "";
        _firstName = item?.FirstName ?? "";
        _patronymic = item?.Patronymic;
        _phone = item?.Phone ?? "";
        _passportNumber = item?.PassportNumber ?? "";
        _birthDate = item?.BirthDate ?? DateOnly.FromDateTime(DateTime.Today.AddYears(-18));
        _specializationId = item?.SpecializationId;
        _experienceYears = item?.ExperienceYears ?? 0;
    }

    /// <summary>
    /// Собирает введённые данные для отправки в API
    /// </summary>
    /// <returns>Контракт сохранения</returns>
    private SaveVeterinarianRequest Request() =>
        new(_lastName.Trim(), _firstName.Trim(), _patronymic?.Trim(), _phone.Trim(),
            _passportNumber.Trim(), _birthDate, _specializationId.GetValueOrDefault(), _experienceYears);

    /// <summary>
    /// Формирует строку таблицы для выбранной записи
    /// </summary>
    /// <param name="item">Данные из API</param>
    /// <returns>Значения в порядке следования столбцов</returns>
    private string[] Cells(VeterinarianDto item) =>
    [
        item.FullName(),
        _specializations.FirstOrDefault(s => s.Id == item.SpecializationId)?.Name ?? "—",
        item.Phone, item.ExperienceYears.ToString()
    ];
}
