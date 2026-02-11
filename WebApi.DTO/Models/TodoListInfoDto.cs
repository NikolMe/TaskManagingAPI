using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO.Models;

public class TodoListInfoDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}