using System.Collections.Immutable;
using Application.Abstractions;
using Application.Authorization;

namespace WebApi.Authorization;

public class AuthorizationContextProvider : IAuthorizationContextProvider
{
    private readonly IUserService _userService;

    public AuthorizationContextProvider(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<AuthorizationContext> GetAuthorizationContext(IDictionary<object, object?> httpContextItems)
    {
        if (!httpContextItems.TryGetValue("UserId", out var userIdObj) || userIdObj is not Guid userId)
        {
            return new AuthorizationContext();
        }

        var listInfo = await _userService.GetListIdsForUser(userId);
        if (listInfo != null)
        {
            return new AuthorizationContext(userId)
            {
                CreatedListIds = listInfo.CreatedListIds.ToImmutableHashSet(),
                AvailableListIds = listInfo.AvailableListIds.ToImmutableHashSet(),
            };
        }

        return new AuthorizationContext();
    }
}