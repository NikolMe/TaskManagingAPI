using Domain.Models;

namespace Application.Specifications;

public class GetByIdSpec : Specification<TodoList>
{
    public GetByIdSpec(Guid id)
    {
        Filter = l => l.Id == id;
        AddInclude(l => l.Tasks);
        AddInclude(l => l.Owner);
    }
}