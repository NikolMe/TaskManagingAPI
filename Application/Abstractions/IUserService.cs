namespace Application.Abstractions;

public record ListsInfo(
    IReadOnlyCollection<Guid> CreatedListIds,
    IReadOnlyCollection<Guid> AvailableListIds);

public interface IUserService
{
    Task<ListsInfo> GetListIdsForUser(Guid userId);
}