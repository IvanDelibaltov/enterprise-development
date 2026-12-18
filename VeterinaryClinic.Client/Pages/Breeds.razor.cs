using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Client.Services;
using VeterinaryClinic.Domain.Shared.Enums;

namespace VeterinaryClinic.Client.Pages;

/// <summary>
/// Ведёт справочник пород животных
/// </summary>
public partial class Breeds
{
    /// <summary>
    /// Название
    /// </summary>
    private string _name = "";

    /// <summary>
    /// Вид животного
    /// </summary>
    private AnimalType _animalType;

    /// <summary>
    /// Заполняет поля формы при создании или изменении записи
    /// </summary>
    /// <param name="item">Выбранная запись или null для новой записи</param>
    private void Prepare(BreedDto? item)
    {
        _name = item?.Name ?? "";
        _animalType = item?.AnimalType ?? AnimalType.Dog;
    }

    /// <summary>
    /// Собирает введённые данные для отправки в API
    /// </summary>
    /// <returns>Контракт сохранения</returns>
    private SaveBreedRequest Request() =>
        new(_name.Trim(), _animalType);

    /// <summary>
    /// Формирует строку таблицы для выбранной записи
    /// </summary>
    /// <param name="item">Данные из API</param>
    /// <returns>Значения в порядке следования столбцов</returns>
    private static string[] Cells(BreedDto item) =>
    [
        item.Name, item.AnimalType.Caption()
    ];
}
