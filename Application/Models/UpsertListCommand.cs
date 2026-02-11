namespace Application.Models;

public class UpsertListCommand
{
    public string Name { get; set; } = string.Empty;

    public string[] TodoTasks {  get; set; } = [];
}