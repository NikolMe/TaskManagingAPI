using System.Linq.Expressions;
using Domain.Models;

namespace Application.Abstractions;

public interface IRepository<TEntity, TId>
    where TEntity : IBaseEntity<TId>
    where TId : struct
{
    Task<TEntity?> GetByIdAsync(TId id);

    Task<TEntity[]> GetAsync(Expression<Func<TEntity, bool>>? predicate);

    Task AddAsync(TEntity taskList);

    Task UpdateAsync(TEntity taskList);

    Task DeleteAsync(TId id);
}

public interface IRepository<TEntity>
    : IRepository<TEntity, Guid>
    where TEntity : BaseEntity
{
}