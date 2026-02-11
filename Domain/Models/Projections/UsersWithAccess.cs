namespace Domain.Models.Projections;

public class UsersWithAccess
{
    public User Owner { get; set; } = null!;

    public List<User> Users { get; set; } = new();
}