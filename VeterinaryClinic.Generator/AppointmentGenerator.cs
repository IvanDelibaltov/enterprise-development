using Bogus;
using Microsoft.Extensions.Options;
using VeterinaryClinic.Application.Contracts.Appointments;

namespace VeterinaryClinic.Generator;

/// <summary>
/// Генерирует контракты приёмов на основе допустимых пар питомцев и ветеринаров.
/// </summary>
/// <param name="options">Настройки генератора.</param>
public sealed class AppointmentGenerator(IOptions<AppointmentGeneratorOptions> options)
{
    /// <summary>
    /// Настройки генерации приёмов
    /// </summary>
    private readonly AppointmentGeneratorOptions _options = options.Value;
    /// <summary>
    /// Уже использованные сочетания даты и кабинета в текущем запуске
    /// </summary>
    private readonly HashSet<(DateTime Date, int Room)> _usedSlots = [];

    /// <summary>
    /// Создаёт партию контрактов без совпадений даты и кабинета в рамках запуска.
    /// </summary>
    /// <param name="count">Количество приёмов.</param>
    /// <returns>Сгенерированные контракты.</returns>
    public IReadOnlyList<SaveAppointmentRequest> Generate(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        if (count > _options.PayloadLimit - _usedSlots.Count)
            throw new ArgumentOutOfRangeException(nameof(count), "Превышен лимит генерации");

        var firstDay = DateTime.SpecifyKind(DateTime.Today.AddDays(1), DateTimeKind.Unspecified);
        return new Faker<SaveAppointmentRequest>()
            .CustomInstantiator(faker => CreateAppointment(faker, firstDay))
            .Generate(count);
    }

    /// <summary>
    /// Формирует контракт приёма с допустимой парой питомца и ветеринара и свободным временным слотом
    /// </summary>
    /// <param name="faker">Источник случайных данных Bogus</param>
    /// <param name="firstDay">Первый допустимый день генерации</param>
    /// <returns>Сгенерированный контракт приёма</returns>
    private SaveAppointmentRequest CreateAppointment(Faker faker, DateTime firstDay)
    {
        var pair = faker.PickRandom(_options.CompatiblePairs);
        DateTime date;
        int room;
        do
        {
            date = firstDay.AddDays(faker.Random.Int(0, 29))
                .AddHours(8).AddSeconds(faker.Random.Int(0, 35999));
            room = faker.PickRandom(_options.RoomNumbers);
        } while (!_usedSlots.Add((date, room)));

        return new SaveAppointmentRequest(pair.PetId, pair.VeterinarianId,
            date, room, faker.Random.Bool());
    }
}
