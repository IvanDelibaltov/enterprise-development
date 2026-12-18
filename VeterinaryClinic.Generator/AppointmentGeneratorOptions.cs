namespace VeterinaryClinic.Generator;

/// <summary>
/// Параметры генерации приёмов
/// </summary>
public sealed class AppointmentGeneratorOptions
{
    /// <summary>
    /// Размер партии контрактов
    /// </summary>
    public int BatchSize { get; set; } = 5;

    /// <summary>
    /// Количество контрактов за один запуск
    /// </summary>
    public int PayloadLimit { get; set; } = 10;

    /// <summary>
    /// Интервал между партиями в секундах
    /// </summary>
    public int WaitTimeSeconds { get; set; } = 1;

    /// <summary>
    /// Номера кабинетов для генерации приёмов
    /// </summary>
    public int[] RoomNumbers { get; set; } = [];

    /// <summary>
    /// Пары питомцев и ветеринаров с совместимыми специализациями
    /// </summary>
    public AppointmentPair[] CompatiblePairs { get; set; } = [];
}

/// <summary>
/// Пара идентификаторов питомца и подходящего ветеринара
/// </summary>
public sealed class AppointmentPair
{
    /// <summary>
    /// Идентификатор питомца
    /// </summary>
    public int PetId { get; set; }

    /// <summary>
    /// Идентификатор ветеринара
    /// </summary>
    public int VeterinarianId { get; set; }
}
