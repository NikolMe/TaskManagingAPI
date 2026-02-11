using System.Collections.Immutable;
using Application.Abstractions;
using Application.Authorization;

namespace WebApi.Middleware;

public class AuthorizationContextMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IUserListAccessService _iiUserListAccessService;

    public AuthorizationContextMiddleware(RequestDelegate next, IUserListAccessService iiUserListAccessService)
    {
        _next = next;
        _iiUserListAccessService = iiUserListAccessService;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) &&
            Guid.TryParse(userIdHeader.FirstOrDefault(), out var userId))
        {
            var (createdListIds, availableListIds) = await _iiUserListAccessService.GetListIdsForUser(userId);
            context.Items["AuthorizationContext"] = new AuthorizationContext(userId)
            {
                CreatedListIds = createdListIds.ToImmutableHashSet(),
                AvailableListIds = availableListIds.ToImmutableHashSet(),
            };
        }

        await _next(context);
    }
}