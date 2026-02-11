using Domain.Models;

namespace Application.Specifications;

public class UserAvailableListSpec : Specification<UserAvailableList>
{
    public UserAvailableListSpec(Guid listId, Guid userId)
    {
        Filter = t => t.ListId == listId && t.UserId == userId;
    }
}