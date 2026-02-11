namespace Application.Abstractions;

public record ListsInfo(
    IReadOnlyCollection<Guid> CreatedListIds,
    IReadOnlyCollection<Guid> AvailableListIds);

public interface IUserListAccessService
{
    Task<ListsInfo> GetListIdsForUser(Guid userId);
}