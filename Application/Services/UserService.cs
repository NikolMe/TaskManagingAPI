using Application.Abstractions;
using Application.Abstractions.Repositories;
using Domain.Models;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;

    public UserService(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<ListsInfo> GetListIdsForUser(Guid userId)
    {
        throw new NotImplementedException();
    }
}