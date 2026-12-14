using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VeterinaryClinic.Infrastructure.PostgreSQL;

/// <summary>
/// Создаёт контекст базы данных для инструментов Entity Framework Core
/// </summary>
public sealed class DesignTimeClinicDbContextFactory : IDesignTimeDbContextFactory<ClinicDbContext>
{
    /// <summary>
    /// Создаёт контекст базы данных со строкой подключения из переменной окружения
    /// </summary>
    /// <param name="args">Аргументы инструментов Entity Framework Core</param>
    /// <returns>Контекст базы данных клиники</returns>
    /// <exception cref="InvalidOperationException">Строка подключения не задана</exception>
    public ClinicDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__clinicdb")
            ?? throw new InvalidOperationException("ConnectionStrings__clinicdb is not configured.");
        return new ClinicDbContext(new DbContextOptionsBuilder<ClinicDbContext>().UseNpgsql(connection).Options);
    }
}
