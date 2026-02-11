using System.Collections.Immutable;

namespace Application.Authorization;

public record struct AuthorizationContext(Guid? UserId)
{
    public ImmutableHashSet<Guid> CreatedListIds { get; init; }

    public ImmutableHashSet<Guid> AvailableListIds { get; init; }

    public bool IsOwner(Guid listId) => UserId.HasValue && CreatedListIds.Contains(listId);

    public bool IsAuthorizedUser(Guid listId) => UserId.HasValue && AvailableListIds.Contains(listId);
}