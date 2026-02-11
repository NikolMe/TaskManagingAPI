using System.ComponentModel.DataAnnotations;
using WebApi.DTO.Attributes;

namespace WebApi.DTO.Models;

public class UpsertTodoListDto
{
    [StringLength(255, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringCollectionValidation(15, 255, 3)]
    public string[] TodoTasks {  get; set; } = [];
}