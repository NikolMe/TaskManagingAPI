using Application.Abstractions.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementation;

public class Repository<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : class, IBaseEntity<TId>
    where TId : struct
{
    protected readonly DatabaseContext Context;

    public Repository(DatabaseContext context)
    {
        Context = context;
    }

    public Task<TEntity[]> GetAsync(ISpecification<TEntity> spec)
    {
        IQueryable<TEntity> query = Context.Set<TEntity>();
        query = ApplySpecification(query, spec);
        return query.AsNoTracking().ToArrayAsync();
    }

    public Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> spec)
    {
        IQueryable<TEntity> query = Context.Set<TEntity>();
        query = ApplySpecification(query, spec);
        return query.AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task<TId> AddAsync(TEntity entity)
    {
        Context.Set<TEntity>().Add(entity);
        await Context.SaveChangesAsync();
        return entity.Id;
    }

    public Task UpdateAsync(TEntity entity)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(TId id)
    {
        return Context.Set<TEntity>()
            .Where(e => e.Id.Equals(id))
            .ExecuteDeleteAsync();
    }

    private static IQueryable<TEntity> ApplySpecification(IQueryable<TEntity> query, ISpecification<TEntity> spec)
    {
        if (spec.Filter != null)
        {
            query = query.Where(spec.Filter);
        }

        query = spec.Includes.Aggregate(query,
            (current, include) => current.Include(include));

        if (spec.OrderBy != null)
        {
            query = spec.OrderByDescending
                ? query.OrderByDescending(spec.OrderBy)
                : query.OrderBy(spec.OrderBy);
        }

        return query;
    }
}

public class Repository<TEntity>
    : Repository<TEntity, Guid>, IRepository<TEntity>
    where TEntity : BaseEntity
{
    public Repository(DatabaseContext context) : base(context)
    {
    }
}
