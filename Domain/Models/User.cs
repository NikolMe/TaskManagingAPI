namespace Domain.Models;

public class User : BaseEntity
{
    public string Name { get; set; }

    public ICollection<TodoList> CreatedLists { get; set; } = new List<TodoList>();

    public ICollection<UserAvailableList> AvailableLists { get; set; } = new List<UserAvailableList>();
}