using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Authorization;
using Application.Specifications;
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
        ValidatePermissions(context, listId);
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

    public async Task<User[]> GetUsersWithAccessForList(AuthorizationContext context, Guid listId)
    {
        ValidatePermissions(context, listId);

        var spec = new GetUsersByListSpec(listId);
        var result = (await _listRepository.GetAsync(spec)).FirstOrDefault();

        if (result is null)
        {
            throw new NullReferenceException($"No list found by provided id {listId}");
        }

        result.Users.Add(result.Owner);
        return result.Users.ToArray();
    }

    public Task RemoveAccessToListForUser(AuthorizationContext context, Guid listId, Guid userId)
    {
        ValidatePermissions(context, listId);
        if (context.IsOwner(listId))
        {
            throw new InvalidOperationException("This user is owner of provided list");
        }

        return _userAvailableListRepository.DeleteAsync((userId, listId));
    }

    public static void ValidatePermissions(AuthorizationContext context, Guid listId)
    {
        if (!context.IsAuthorizedUser(listId) && !context.IsOwner(listId))
        {
            throw new UnauthorizedAccessException($"User {context.UserId} is not authorized to access a list {listId}.");
        }
    }

}