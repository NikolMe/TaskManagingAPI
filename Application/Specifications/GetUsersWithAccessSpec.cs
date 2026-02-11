using Domain.Models;

namespace Application.Specifications;

public class GetUsersWithAccessSpec : Specification<TodoList>
{
    public GetUsersWithAccessSpec(Guid listId)
    {
        Filter = l => l.Id == listId;
    }
}