using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Specifications;
using Domain.Models;
using Domain.Models.Projections;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;

    public UserService(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserLists?> GetListIdsForUser(Guid userId)
    {
        var spec = new GetUserSpec(userId);
        var result = (await _userRepository.GetAsync(spec));

        return result.FirstOrDefault();
    }
}