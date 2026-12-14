using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Application.Services;
using VeterinaryClinic.Domain.Models;

namespace VeterinaryClinic.Infrastructure.PostgreSQL;

/// <summary>
/// Выполняет аналитические запросы по владельцам питомцев в PostgreSQL
/// </summary>
/// <param name="db">Контекст базы данных</param>
public sealed class PostgreSqlOwnerAnalytics(ClinicDbContext db) : IOwnerAnalytics
{
    /// <summary>
    /// Возвращает владельцев нескольких питомцев в алфавитном порядке
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список владельцев нескольких питомцев</returns>
    public async Task<IReadOnlyList<Owner>> OwnersWithMultiplePetsAsync(CancellationToken cancellationToken = default)
        => await db.Owners.AsNoTracking()
            .Where(o => o.Pets.Count > 1)
            .OrderBy(o => o.LastName).ThenBy(o => o.FirstName).ThenBy(o => o.Patronymic)
            .ToListAsync(cancellationToken);
}
