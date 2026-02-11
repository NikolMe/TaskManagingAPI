using System.Collections.Immutable;

namespace Application.Authorization;

public record struct AuthorizationContext(Guid UserId)
{
    public ImmutableHashSet<Guid> CreatedListIds { get; init; }

    public ImmutableHashSet<Guid> AvailableListIds { get; init; }

    public bool IsUserOwner(Guid listId) => CreatedListIds.Contains(listId);
}