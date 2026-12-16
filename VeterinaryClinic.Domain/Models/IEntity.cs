namespace VeterinaryClinic.Domain.Models;

/// <summary>
/// Общий контракт сущности с целочисленным идентификатором
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Идентификатор сущности
    /// </summary>
    public int Id { get; set; }
}
