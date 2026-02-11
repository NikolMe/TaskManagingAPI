using System.Linq.Expressions;

namespace Application.Abstractions.Repositories;

public interface IProjectionSpecification<TEntity, TResult> : ISpecification<TEntity>
{
    Expression<Func<TEntity, TResult>> Selector { get; }
}