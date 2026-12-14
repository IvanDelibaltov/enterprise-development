using VeterinaryClinic.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VeterinaryClinic.Domain.Repositories;

namespace VeterinaryClinic.Infrastructure.PostgreSQL;

/// <summary>
/// Предоставляет методы регистрации инфраструктуры PostgreSQL
/// </summary>
public static class PostgreSqlRegistration
{
    /// <summary>
    /// Регистрирует контекст базы данных, репозитории и сервис аналитики
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения</param>
    /// <param name="connectionString">Строка подключения к PostgreSQL</param>
    /// <returns>Коллекция сервисов с зарегистрированными зависимостями</returns>
    public static IServiceCollection AddClinicPostgreSql(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ClinicDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped(typeof(IRepository<>), typeof(PostgreSqlRepository<>));
        services.AddScoped<IOwnerAnalytics, PostgreSqlOwnerAnalytics>();
        return services;
    }
}
