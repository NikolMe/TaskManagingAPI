namespace WebApi.DTO.Models;

public class TodoTaskDto
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public bool IsCompleted { get; set; }
}