using System.Linq.Expressions;
using Application.Abstractions.Repositories;

namespace Application.Specifications;

public abstract class ProjectionSpecification<TEntity, TResult>
    : Specification<TEntity>, IProjectionSpecification<TEntity, TResult>
{
    public abstract Expression<Func<TEntity, TResult>> Selector { get; }
}