namespace WebApi.DTO.Models;

public class UpsertTodoListDto
{
    public string Name { get; set; }

    public string[] TodoTasks {  get; set; }
}