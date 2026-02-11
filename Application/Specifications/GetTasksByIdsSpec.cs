using Domain.Models;

namespace Application.Specifications;

public class GetTasksByIdsSpec : Specification<TodoTask>
{
    public GetTasksByIdsSpec(IEnumerable<Guid> ids)
    {
        Filter = x => ids.Contains(x.Id);
    }
}