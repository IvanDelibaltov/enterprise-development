using VeterinaryClinic.Application.Services;
using VeterinaryClinic.Domain.Models;
using VeterinaryClinic.Domain.Repositories;

namespace VeterinaryClinic.Tests.TestDoubles;

/// <summary>
/// Реализация аналитических запросов по владельцам для тестов без базы данных
/// </summary>
/// <param name="owners">Тестовый репозиторий владельцев</param>
public sealed class TestOwnerAnalytics(IRepository<Owner> owners) : IOwnerAnalytics
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Owner>> OwnersWithMultiplePetsAsync(CancellationToken cancellationToken = default)
        => (await owners.GetAllAsync(cancellationToken))
            .Where(o => o.Pets.Count > 1)
            .OrderBy(o => o.LastName).ThenBy(o => o.FirstName).ThenBy(o => o.Patronymic)
            .ToArray();
}
