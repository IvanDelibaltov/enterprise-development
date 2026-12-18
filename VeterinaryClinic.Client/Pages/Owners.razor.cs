using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Client.Services;

namespace VeterinaryClinic.Client.Pages;

/// <summary>
/// Показывает владельцев питомцев и позволяет изменять их данные
/// </summary>
public partial class Owners
{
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
    /// Адрес
    /// </summary>
    private string _address = "";

    /// <summary>
    /// Заполняет поля формы при создании или изменении записи
    /// </summary>
    /// <param name="item">Выбранная запись или null для новой записи</param>
    private void Prepare(OwnerDto? item)
    {
        _lastName = item?.LastName ?? "";
        _firstName = item?.FirstName ?? "";
        _patronymic = item?.Patronymic;
        _phone = item?.Phone ?? "";
        _address = item?.Address ?? "";
    }

    /// <summary>
    /// Собирает введённые данные для отправки в API
    /// </summary>
    /// <returns>Контракт сохранения</returns>
    private SaveOwnerRequest Request() =>
        new(_lastName.Trim(), _firstName.Trim(), _patronymic?.Trim(), _phone.Trim(), _address.Trim());

    /// <summary>
    /// Формирует строку таблицы для выбранной записи
    /// </summary>
    /// <param name="item">Данные из API</param>
    /// <returns>Значения в порядке следования столбцов</returns>
    private static string[] Cells(OwnerDto item) =>
    [
        item.FullName(), item.Phone, item.Address
    ];
}
