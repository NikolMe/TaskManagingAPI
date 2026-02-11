using System.Linq.Expressions;
using Application.Abstractions;
using Domain.Models;

namespace DAL.Implementation;

public class Repository<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : IBaseEntity<TId>
    where TId : struct
{
    protected readonly DatabaseContext _context;

    public Repository(DatabaseContext context)
    {
        _context = context;
    }

    public Task<TEntity?> GetByIdAsync(TId id)
    {
        throw new NotImplementedException();
    }

    public Task<TEntity[]> GetAsync(Expression<Func<TEntity, bool>>? predicate)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(TEntity taskList)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(TEntity taskList)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(TId id)
    {
        throw new NotImplementedException();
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
