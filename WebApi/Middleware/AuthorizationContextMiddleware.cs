using System.Collections.Immutable;
using Application.Abstractions;
using Application.Authorization;

namespace WebApi.Middleware;

public class AuthorizationContextMiddleware
{
    private readonly RequestDelegate _next;

    public AuthorizationContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) &&
            Guid.TryParse(userIdHeader.FirstOrDefault(), out var userId))
        {
            var userService = context.RequestServices.GetRequiredService<IUserService>();
            var (createdListIds, availableListIds) = await userService.GetListIdsForUser(userId);
            context.Items["AuthorizationContext"] = new AuthorizationContext(userId)
            {
                CreatedListIds = createdListIds.ToImmutableHashSet(),
                AvailableListIds = availableListIds.ToImmutableHashSet(),
            };
        }

        await _next(context);
    }
}