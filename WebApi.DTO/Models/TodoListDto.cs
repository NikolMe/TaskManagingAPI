using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO.Models;

public class TodoListDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public string Title  { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public TodoTaskDto[] Tasks { get; set; } = [];

    public UserDto? Owner { get; set; }
}