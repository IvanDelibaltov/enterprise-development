using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Domain.Models;
using VeterinaryClinic.Domain.Repositories;

namespace VeterinaryClinic.Infrastructure.PostgreSQL;

/// <summary>
/// Выполняет операции чтения и изменения сущностей в PostgreSQL
/// </summary>
/// <typeparam name="T">Тип сущности</typeparam>
/// <param name="db">Контекст базы данных</param>
public sealed class PostgreSqlRepository<T>(ClinicDbContext db) : IRepository<T> where T : class, IEntity
{
    /// <summary>
    /// Формирует запрос к сущностям с загрузкой необходимых связей
    /// </summary>
    /// <returns>Запрос к набору сущностей</returns>
    private IQueryable<T> Query()
    {
        if (typeof(T) == typeof(Pet))
            return (IQueryable<T>)db.Pets.Include(p => p.Breed).Include(p => p.Owner);
        if (typeof(T) == typeof(Veterinarian))
            return (IQueryable<T>)db.Veterinarians.Include(v => v.Specialization);
        if (typeof(T) == typeof(Appointment))
            return (IQueryable<T>)db.Appointments
                .Include(a => a.Pet).ThenInclude(p => p.Breed)
                .Include(a => a.Pet).ThenInclude(p => p.Owner)
                .Include(a => a.Veterinarian).ThenInclude(v => v.Specialization);
        if (typeof(T) == typeof(Owner))
            return (IQueryable<T>)db.Owners.Include(o => o.Pets);
        return db.Set<T>();
    }

    /// <summary>
    /// Возвращает все сущности из хранилища.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список сущностей.</returns>
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Query().AsSplitQuery().ToListAsync(cancellationToken);

    /// <summary>
    /// Находит сущности, соответствующие условию.
    /// </summary>
    /// <param name="predicate">Условие отбора сущностей.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список найденных сущностей.</returns>
    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await Query().Where(predicate).AsSplitQuery().ToListAsync(cancellationToken);

    /// <summary>
    /// Проверяет наличие хотя бы одной сущности, соответствующей условию.
    /// </summary>
    /// <param name="predicate">Условие проверки.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если подходящая сущность существует; иначе false.</returns>
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => db.Set<T>().AnyAsync(predicate, cancellationToken);

    /// <summary>
    /// Подсчитывает сущности, соответствующие условию.
    /// </summary>
    /// <param name="predicate">Условие отбора.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Количество подходящих сущностей.</returns>
    public Task<int> CountAsync(Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => db.Set<T>().CountAsync(predicate, cancellationToken);

    /// <summary>
    /// Получает сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная сущность или null, если она отсутствует.</returns>
    public Task<T?> GetAsync(int id, CancellationToken cancellationToken = default)
        => Query().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    /// <summary>
    /// Добавляет сущность в хранилище.
    /// </summary>
    /// <param name="entity">Создаваемая сущность.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Сохранённая сущность.</returns>
    public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await db.Set<T>().AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <summary>
    /// Изменяет существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой сущности.</param>
    /// <param name="apply">Действие, применяющее изменения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновлённая сущность.</returns>
    /// <exception cref="KeyNotFoundException">Сущность не найдена.</exception>
    public async Task<T> UpdateAsync(int id, Action<T> apply, CancellationToken cancellationToken = default)
    {
        var entity = await GetAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Сущность с идентификатором {id} не найдена");
        apply(entity);
        await db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если сущность удалена; иначе false.</returns>
    public async Task<bool> RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetAsync(id, cancellationToken);
        if (entity is null) return false;
        db.Set<T>().Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
