namespace Domain.Models;

public abstract class BaseEntity : IBaseEntity<Guid>
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

public interface IBaseEntity<TId>
    where TId : struct
{
    public TId Id { get; set; }
}