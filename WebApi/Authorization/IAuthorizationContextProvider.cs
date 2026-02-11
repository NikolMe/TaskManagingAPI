using Application.Authorization;

namespace WebApi.Authorization;

public interface IAuthorizationContextProvider
{
    Task<AuthorizationContext> GetAuthorizationContext(IDictionary<object, object?> httpContextItems);
}