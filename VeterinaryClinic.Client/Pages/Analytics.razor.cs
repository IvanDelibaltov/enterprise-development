using System.Net;
using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using VeterinaryClinic.Client.Services;
using VeterinaryClinic.Client.Shared;
using VeterinaryClinic.Domain.Shared.Enums;

namespace VeterinaryClinic.Client.Pages;

/// <summary>
/// Выполняет аналитические запросы клиники и выводит результаты в таблице
/// </summary>
public partial class Analytics : ApiComponent
{
    /// <summary>
    /// Выбранный отчёт
    /// </summary>
    private string _report = "monthly";

    /// <summary>
    /// Номер кабинета для отчёта за текущий месяц
    /// </summary>
    private int _room = 101;

    /// <summary>
    /// Вид животного для поиска ветеринаров
    /// </summary>
    private AnimalType _species;

    /// <summary>
    /// Идентификатор выбранной записи справочника
    /// </summary>
    private int? _id;

    /// <summary>
    /// Подпись параметра текущего отчёта
    /// </summary>
    private string _parameter = "";

    /// <summary>
    /// Доступные значения параметра
    /// </summary>
    private IEnumerable<(int Id, string Name)> _options = [];

    /// <summary>
    /// Заголовки столбцов результата
    /// </summary>
    private string[] _headers = [];

    /// <summary>
    /// Результат запроса или null до его выполнения
    /// </summary>
    private string[][]? _rows;

    /// <summary>
    /// Породы питомцев
    /// </summary>
    private BreedDto[] _breeds = [];

    /// <summary>
    /// Владельцы питомцев
    /// </summary>
    private OwnerDto[] _owners = [];

    /// <summary>
    /// Питомцы клиники
    /// </summary>
    private PetDto[] _pets = [];

    /// <summary>
    /// Ветеринары клиники
    /// </summary>
    private VeterinarianDto[] _vets = [];

    /// <summary>
    /// Специализации ветеринаров
    /// </summary>
    private SpecializationDto[] _specializations = [];

    /// <summary>
    /// Подготавливает данные при открытии страницы
    /// </summary>
    protected override Task OnInitializedAsync() => ReloadAsync();

    /// <summary>
    /// Обновляет справочники для выбора параметров и расшифровки результатов
    /// </summary>
    private Task ReloadAsync() => RunAsync(async token =>
    {
        _breeds = await Api.GetAsync<BreedDto[]>("breeds", token);
        _owners = await Api.GetAsync<OwnerDto[]>("owners", token);
        _pets = await Api.GetAsync<PetDto[]>("pets", token);
        _vets = await Api.GetAsync<VeterinarianDto[]>("veterinarians", token);
        _specializations = await Api.GetAsync<SpecializationDto[]>("specializations", token);
        ChangeReport();
    });

    /// <summary>
    /// Убирает результат при изменении параметров запроса
    /// </summary>
    private void Clear()
    {
        _rows = null;
        Error = null;
    }

    /// <summary>
    /// Подбирает список значений для выбранного отчёта
    /// </summary>
    private void ChangeReport()
    {
        Clear();
        _id = null;
        (_parameter, _options) = _report switch
        {
            "repeated" or "breedPets" => ("Порода", _breeds.Select(x => (x.Id, x.Name))),
            "ownerPets" => ("Владелец", _owners.Select(x => (x.Id, x.FullName()))),
            "petVisits" or "petOwner" => ("Питомец", _pets.Select(x => (x.Id, $"{x.Name} · № {x.Id}"))),
            "specialists" => ("Специализация", _specializations.Select(x => (x.Id, $"{x.Name} · {x.AnimalType.Caption()}"))),
            "doctorVisits" or "doctorPets" => ("Ветеринар", _vets.Select(x => (x.Id, x.FullName()))),
            _ => ("", Enumerable.Empty<(int, string)>())
        };
    }

    /// <summary>
    /// Запрашивает отчёт у сервера с учётом выбранных параметров
    /// </summary>
    private Task ShowAsync() => RunAsync(async token =>
    {
        Clear();
        switch (_report)
        {
            case "monthly":
                ShowVisits(await Api.GetAsync<AppointmentDto[]>($"appointments/current-month?roomNumber={_room}", token));
                break;
            case "repeated":
                var count = await Api.GetAsync<int>($"breeds/{_id}/repeated-appointments/count", token);
                _headers = ["Количество повторных приёмов"];
                _rows = [[count.ToString()]];
                break;
            case "multiple":
                ShowOwners(await Api.GetAsync<OwnerDto[]>("owners/multiple-pets", token));
                break;
            case "species":
                ShowVets(await Api.GetAsync<VeterinarianDto[]>($"veterinarians/by-species/{_species}", token));
                break;
            case "doctorPets":
                ShowPets(await Api.GetAsync<PetDto[]>($"veterinarians/{_id}/pets", token));
                break;
            case "breedPets":
                ShowPets(await Api.GetAsync<PetDto[]>($"breeds/{_id}/pets", token));
                break;
            case "ownerPets":
                ShowPets(await Api.GetAsync<PetDto[]>($"owners/{_id}/pets", token));
                break;
            case "petVisits":
                ShowVisits(await Api.GetAsync<AppointmentDto[]>($"pets/{_id}/appointments", token));
                break;
            case "petOwner":
                try
                {
                    ShowOwners([await Api.GetAsync<OwnerDto>($"pets/{_id}/owner", token)]);
                }
                catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
                {
                    ShowOwners([]);
                }
                break;
            case "specialists":
                ShowVets(await Api.GetAsync<VeterinarianDto[]>($"specializations/{_id}/veterinarians", token));
                break;
            case "doctorVisits":
                ShowVisits(await Api.GetAsync<AppointmentDto[]>($"veterinarians/{_id}/appointments", token));
                break;
        }
    });

    /// <summary>
    /// Формирует таблицу приёмов с кличками питомцев и именами врачей
    /// </summary>
    /// <param name="visits">Приёмы из ответа сервера</param>
    private void ShowVisits(AppointmentDto[] visits)
    {
        _headers = ["Дата и время", "Питомец", "Ветеринар", "Кабинет", "Тип приёма"];
        _rows = visits.Select(x => Labels.Visit(x, _pets, _vets)).ToArray();
    }

    /// <summary>
    /// Формирует таблицу питомцев
    /// </summary>
    /// <param name="pets">Питомцы из ответа сервера</param>
    private void ShowPets(PetDto[] pets)
    {
        _headers = ["Кличка", "Порода", "Дата рождения"];
        _rows = pets.Select(x => new[]
        {
            x.Name, _breeds.FirstOrDefault(b => b.Id == x.BreedId)?.Name ?? "—",
            x.BirthDate.ToString("dd.MM.yyyy")
        }).ToArray();
    }

    /// <summary>
    /// Формирует таблицу ветеринаров
    /// </summary>
    /// <param name="vets">Ветеринары из ответа сервера</param>
    private void ShowVets(VeterinarianDto[] vets)
    {
        _headers = ["Ветеринар", "Специализация", "Телефон"];
        _rows = vets.Select(x => new[]
        {
            x.FullName(), _specializations.FirstOrDefault(s => s.Id == x.SpecializationId)?.Name ?? "—", x.Phone
        }).ToArray();
    }

    /// <summary>
    /// Формирует таблицу владельцев
    /// </summary>
    /// <param name="owners">Владельцы из ответа сервера</param>
    private void ShowOwners(OwnerDto[] owners)
    {
        _headers = ["Владелец", "Телефон", "Адрес"];
        _rows = owners.Select(x => new[] { x.FullName(), x.Phone, x.Address }).ToArray();
    }
}
