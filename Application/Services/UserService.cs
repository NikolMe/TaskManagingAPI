using Application.Abstractions;

namespace Application.Services;

public class UserService : IUserService
{
    public Task<ListsInfo> GetListIdsForUser(Guid userId)
    {
        throw new NotImplementedException();
    }
}