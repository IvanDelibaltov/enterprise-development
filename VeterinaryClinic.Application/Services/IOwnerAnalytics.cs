using VeterinaryClinic.Application.Contracts.Appointments;
using VeterinaryClinic.Application.Contracts.Breeds;
using VeterinaryClinic.Application.Contracts.Owners;
using VeterinaryClinic.Application.Contracts.Pets;
using VeterinaryClinic.Application.Contracts.Specializations;
using VeterinaryClinic.Application.Contracts.Veterinarians;
using VeterinaryClinic.Domain.Models;

namespace VeterinaryClinic.Application.Services;

/// <summary>
/// Контракт аналитических запросов по владельцам питомцев
/// </summary>
public interface IOwnerAnalytics
{
    /// <summary>
    /// Возвращает владельцев нескольких питомцев в алфавитном порядке
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список владельцев нескольких питомцев</returns>
    public Task<IReadOnlyList<Owner>> OwnersWithMultiplePetsAsync(CancellationToken cancellationToken = default);
}
