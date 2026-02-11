using Domain.Models;

namespace Application.Specifications;

public class GetListByIdSpec : Specification<TodoList>
{
    public GetListByIdSpec(Guid id)
    {
        Filter = l => l.Id == id;
        AddInclude(l => l.Tasks);
        AddInclude(l => l.Owner);
    }
}