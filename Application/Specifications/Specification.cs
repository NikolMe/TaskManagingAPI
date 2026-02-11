using System.Linq.Expressions;
using Application.Abstractions.Repositories;

namespace Application.Specifications;

public abstract class Specification<TEntity> : ISpecification<TEntity>
{
    public Expression<Func<TEntity, bool>>? Filter { get; protected set; }

    public List<Expression<Func<TEntity, object>>> Includes { get; } = [];

    public Expression<Func<TEntity, object>>? OrderBy { get; protected set; }

    public bool OrderByDescending { get; protected set; } = true;

    public int? Take { get; protected set; }

    public int? Skip { get; protected set; }

    protected void AddInclude(Expression<Func<TEntity, object>> include)
        => Includes.Add(include);
}