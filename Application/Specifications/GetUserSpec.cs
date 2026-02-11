using System.Linq.Expressions;
using Domain.Models;
using Domain.Models.Projections;

namespace Application.Specifications;

public class GetUserSpec : ProjectionSpecification<User, UserLists>
{
    public GetUserSpec(Guid userId)
    {
        Filter = t => t.Id == userId;
        AddInclude(t => t.CreatedLists);
        AddInclude(t => t.AvailableLists);
    }

    public override Expression<Func<User, UserLists>> Selector { get; } = user => new UserLists()
    {
        AvailableListIds = user.AvailableLists.Select(x => x.ListId).ToArray(),
        CreatedListIds = user.CreatedLists.Select(x => x.Id).ToArray()
    };
}