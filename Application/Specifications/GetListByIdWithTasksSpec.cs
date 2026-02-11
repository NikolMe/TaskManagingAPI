using Domain.Models;

namespace Application.Specifications;

public class GetListByIdWithTasksSpec : Specification<TodoList>
{
    public GetListByIdWithTasksSpec(Guid id)
    {
        Filter = l => l.Id == id;
        AddInclude(l => l.Tasks);
        AddInclude(l => l.Owner);
    }
}