using Domain.Models;

namespace Application.Specifications;

public class AllListsSpec : Specification<TodoList>
{
    public AllListsSpec(IEnumerable<Guid> listIds, int take, int skip)
    {
        Filter = x =>  listIds.Contains(x.Id);
        Take = take;
        Skip = skip;
        OrderBy = x => x.CreatedAt;
    }
}