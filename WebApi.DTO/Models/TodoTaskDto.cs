using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO.Models;

public class TodoTaskDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public string Title { get; set; }

    public bool IsCompleted { get; set; }
}