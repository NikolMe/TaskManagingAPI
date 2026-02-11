using Domain.Models.Projections;

namespace Application.Abstractions;

public interface IUserService
{
    Task<UserLists?> GetListIdsForUser(Guid userId);
}