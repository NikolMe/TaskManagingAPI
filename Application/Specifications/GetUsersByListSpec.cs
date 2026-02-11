using System.Linq.Expressions;
using Domain.Models;
using Domain.Models.Projections;

namespace Application.Specifications;

public class GetUsersByListSpec : ProjectionSpecification<TodoList, UsersWithAccess>
{
    public GetUsersByListSpec(Guid userId)
    {
        Filter = t => t.Id == userId;
    }

    public override Expression<Func<TodoList, UsersWithAccess>> Selector { get; } = list =>
        new UsersWithAccess
        {
            Owner = list.Owner,
            Users = list.AuthorizedUsers.Select(x => x.User).ToList()
        };

}