using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class TodoTask : BaseEntity
{
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public Guid ListId { get; set; }
}