using Domain.Models;

namespace Application.Abstractions.Repositories;

public interface IRepository<TEntity, TId>
    where TEntity : IBaseEntity<TId>
    where TId : struct
{
    Task<TEntity[]> GetAsync(ISpecification<TEntity> spec);

    Task<TResult[]> GetAsync<TResult>(IProjectionSpecification<TEntity, TResult> spec);

    Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> spec);

    Task<TId> AddAsync(TEntity entity);

    Task AddRangeAsync(IEnumerable<TEntity> entities);

    Task UpdateAsync(TEntity entity);

    Task<int> DeleteAsync(ISpecification<TEntity> spec);
}

public interface IRepository<TEntity>
    : IRepository<TEntity, Guid>
    where TEntity : BaseEntity
{
}