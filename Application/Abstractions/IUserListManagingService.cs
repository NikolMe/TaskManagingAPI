using Application.Authorization;
using Domain.Models;

namespace Application.Abstractions;

public interface IUserListManagingService
{
    Task ProvideAccessToListForList(AuthorizationContext context, Guid listId, Guid userId);

    Task<User[]> GetAuthorizedUsersForList(AuthorizationContext context, Guid listId);

    Task RemoveAccessToListForUser(AuthorizationContext context, Guid listId, Guid userId);
}