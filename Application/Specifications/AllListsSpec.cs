using Domain.Models;

namespace Application.Specifications;

public class AllListsSpec : Specification<TodoList>
{
    public AllListsSpec(IEnumerable<Guid> listIds)
    {
        Filter = x =>  listIds.Contains(x.Id);
    }
}