namespace WebApi.DTO.Models;

public class TodoListDto
{
    public Guid Id { get; set; }

    public string Title  { get; set; }

    public TodoTaskDto[] Tasks { get; set; }
}