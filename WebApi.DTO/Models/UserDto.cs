using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO.Models;

public class UserDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}