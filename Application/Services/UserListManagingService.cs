using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Authorization;
using Domain.Models;

namespace Application.Services;

public class UserListManagingService : IUserListManagingService
{
    private readonly IRepository<TodoList> _listRepository;
    private readonly IRepository<UserAvailableList, (Guid UserId, Guid ListId)> _userAvailableListRepository;

    public UserListManagingService(
        IRepository<TodoList> listRepository,
        IRepository<UserAvailableList, (Guid UserId, Guid ListId)> userAvailableListRepository)
    {
        _listRepository = listRepository;
        _userAvailableListRepository = userAvailableListRepository;
    }

    public async Task ProvideAccessToListForList(AuthorizationContext context, Guid listId, Guid userId)
    {
        if (!context.IsAuthorizedUser(listId) && !context.IsOwner(listId))
        {
            throw new UnauthorizedAccessException($"User {context.UserId} is not authorized to access a list {listId}.");
        }

        if (context.IsOwner(listId))
        {
            throw new InvalidOperationException("This user is owner of provided list");
        }

        var userAvailableList = new UserAvailableList
        {
            ListId = listId,
            UserId = userId
        };

        await _userAvailableListRepository.AddAsync(userAvailableList);
    }

    public Task<User[]> GetUsersWithAccessForList(AuthorizationContext context, Guid listId)
    {
        throw new NotImplementedException();
    }

    public Task RemoveAccessToListForUser(AuthorizationContext context, Guid listId, Guid userId)
    {
        if (!context.IsAuthorizedUser(listId) && !context.IsOwner(listId))
        {
            throw new UnauthorizedAccessException($"User {context.UserId} is not authorized to access a list {listId}.");
        }

        if (context.IsOwner(listId))
        {
            throw new InvalidOperationException("This user is owner of provided list");
        }

        return Task.CompletedTask;
    }
}