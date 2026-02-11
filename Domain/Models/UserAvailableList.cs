namespace Domain.Models;

public class UserAvailableList : IBaseEntity<(Guid UserId, Guid ListId)>
{
    public (Guid UserId, Guid ListId) Id
    {
        get => (UserId, ListId);
        set
        {
            UserId = value.UserId;
            ListId = value.ListId;
        }
    }

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public Guid ListId { get; set; }

    public TodoList List { get; set; } = null!;
}