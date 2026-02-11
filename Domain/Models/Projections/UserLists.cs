namespace Domain.Models.Projections;

public class UserLists
{
    public Guid[] AvailableListIds { get; set; } = [];

    public Guid[] CreatedListIds { get; set; } = [];
}