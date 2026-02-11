using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class TodoList : BaseEntity
{
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    public Guid OwnerId { get; set; }

    public User Owner { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();

    public ICollection<UserAvailableList> AuthorizedUsers { get; set; } = new List<UserAvailableList>();
}