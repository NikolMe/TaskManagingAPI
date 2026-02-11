using System.Linq.Expressions;
using Domain.Models;

namespace Application.Specifications;

public class OwnerIdByListSpec : ProjectionSpecification<TodoList, Guid>
{
    public OwnerIdByListSpec(Guid listId)
    {
        Filter = list => list.Id == listId;
    }

    public override Expression<Func<TodoList, Guid>> Selector { get; } = list => list.OwnerId;
}