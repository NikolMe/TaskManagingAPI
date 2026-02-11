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

        return query.ToArrayAsync();
    }

    public Task<TResult[]> GetAsync<TResult>(IProjectionSpecification<TEntity, TResult> spec)
    {
        IQueryable<TEntity> query = Context.Set<TEntity>();
        query = ApplySpecification(query, spec);

        return query.Select(spec.Selector).ToArrayAsync();
    }

    public Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> spec)
    {
        IQueryable<TEntity> query = Context.Set<TEntity>();
        query = ApplySpecification(query, spec);

        return query.FirstOrDefaultAsync();
    }

    public async Task<TId> AddAsync(TEntity entity)
    {
        Context.Set<TEntity>().Add(entity);
        await Context.SaveChangesAsync();
        return entity.Id;
    }

    public Task AddRangeAsync(IEnumerable<TEntity> entities)
    {
        Context.Set<TEntity>().AddRange(entities);
        return Context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TEntity entity)
    {
        Context.Attach(entity);
        Context.Entry(entity).State = EntityState.Modified;

        await Context.SaveChangesAsync();
        Context.Entry(entity).State = EntityState.Detached;
    }

    public Task<int> DeleteAsync(ISpecification<TEntity> spec)
    {
        IQueryable<TEntity> query = Context.Set<TEntity>();
        query = ApplySpecification(query, spec);
        return query.ExecuteDeleteAsync();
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

        if (spec is { Skip: not null, Take: not null })
        {
            query = query.Skip(spec.Skip.Value).Take(spec.Take.Value);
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