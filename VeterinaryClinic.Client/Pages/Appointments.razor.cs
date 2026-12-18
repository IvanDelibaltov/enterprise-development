using Microsoft.AspNetCore.Components;
using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using VeterinaryClinic.Client.Services;

namespace VeterinaryClinic.Client.Pages;

/// <summary>
/// Управляет записью питомцев к ветеринарам
/// </summary>
public partial class Appointments
{
    /// <summary>
    /// Клиент для загрузки связанных записей
    /// </summary>
    [Inject] private ClinicApi Api { get; set; } = default!;

    /// <summary>
    /// Питомцы клиники
    /// </summary>
    private PetDto[] _pets = [];

    /// <summary>
    /// Ветеринары клиники
    /// </summary>
    private VeterinarianDto[] _vets = [];

    /// <summary>
    /// Породы для определения вида питомца
    /// </summary>
    private BreedDto[] _breeds = [];

    /// <summary>
    /// Специализации для подбора ветеринара
    /// </summary>
    private SpecializationDto[] _specializations = [];

    /// <summary>
    /// Идентификатор питомца
    /// </summary>
    private int? _petId;

    /// <summary>
    /// Идентификатор ветеринара
    /// </summary>
    private int? _veterinarianId;

    /// <summary>
    /// Дата и время приёма
    /// </summary>
    private DateTime _appointmentDate;

    /// <summary>
    /// Номер кабинета
    /// </summary>
    private int _roomNumber;

    /// <summary>
    /// Признак повторного приёма
    /// </summary>
    private bool _isRepeated;

    /// <summary>
    /// Загружает данные для списков выбора и подписей в таблице
    /// </summary>
    /// <param name="token">Токен отмены запроса</param>
    private async Task LoadRelatedAsync(CancellationToken token)
    {
        _pets = await Api.GetAsync<PetDto[]>("pets", token);
        _vets = await Api.GetAsync<VeterinarianDto[]>("veterinarians", token);
        _breeds = await Api.GetAsync<BreedDto[]>("breeds", token);
        _specializations = await Api.GetAsync<SpecializationDto[]>("specializations", token);
    }

    /// <summary>
    /// Заполняет поля формы при создании или изменении записи
    /// </summary>
    /// <param name="item">Выбранная запись или null для новой записи</param>
    private void Prepare(AppointmentDto? item)
    {
        _petId = item?.PetId;
        _veterinarianId = item?.VeterinarianId;
        _appointmentDate = item?.AppointmentDate ?? DateTime.Today.AddDays(1).AddHours(9);
        _roomNumber = item?.RoomNumber ?? 101;
        _isRepeated = item?.IsRepeated ?? false;
    }

    /// <summary>
    /// Собирает введённые данные для отправки в API
    /// </summary>
    /// <returns>Контракт сохранения</returns>
    private SaveAppointmentRequest Request() =>
        new(_petId.GetValueOrDefault(), _veterinarianId.GetValueOrDefault(),
            DateTime.SpecifyKind(_appointmentDate, DateTimeKind.Unspecified), _roomNumber, _isRepeated);

    /// <summary>
    /// Формирует строку таблицы для выбранной записи
    /// </summary>
    /// <param name="item">Данные из API</param>
    /// <returns>Значения в порядке следования столбцов</returns>
    private string[] Cells(AppointmentDto item) => Labels.Visit(item, _pets, _vets);

    /// <summary>
    /// Сбрасывает выбор врача при смене питомца
    /// </summary>
    private void ResetVet() => _veterinarianId = null;

    /// <summary>
    /// Подбирает ветеринаров, работающих с видом выбранного питомца
    /// </summary>
    /// <returns>Ветеринары с подходящей специализацией</returns>
    private IEnumerable<VeterinarianDto> AvailableVets()
    {
        var pet = _pets.FirstOrDefault(p => p.Id == _petId);
        var breed = _breeds.FirstOrDefault(b => b.Id == pet?.BreedId);
        if (breed is null) return [];

        return _vets.Where(v => _specializations.Any(s =>
            s.Id == v.SpecializationId && s.AnimalType == breed.AnimalType));
    }
}
