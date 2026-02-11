using Application.Abstractions;
using Application.Authorization;
using Domain.Models;

namespace Application.Services;

public class UserListManagingService : IUserListManagingService
{
    private readonly IRepository<TodoList> _repository;

    public UserListManagingService(IRepository<TodoList> repository)
    {
        _repository = repository;
    }


    public Task ProvideAccessToListForList(AuthorizationContext context, Guid listId, Guid userId)
    {
        throw new NotImplementedException();
    }

    public Task<User[]> GetAuthorizedUsersForList(AuthorizationContext context, Guid listId)
    {
        throw new NotImplementedException();
    }

    public Task RemoveAccessToListForUser(AuthorizationContext context, Guid listId, Guid userId)
    {
        throw new NotImplementedException();
    }
}