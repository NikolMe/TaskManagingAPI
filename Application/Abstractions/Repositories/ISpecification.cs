using System.Linq.Expressions;

namespace Application.Abstractions.Repositories;

public interface ISpecification<TEntity>
{
    Expression<Func<TEntity, bool>>? Filter { get; }

    List<Expression<Func<TEntity, object>>> Includes { get; }

    Expression<Func<TEntity, object>>? OrderBy { get; }

    bool OrderByDescending { get; }

    int? Take { get; }

    int? Skip { get; }
}