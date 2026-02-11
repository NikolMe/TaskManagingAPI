using Application.Models;
using WebApi.DTO.Models;

namespace WebApi.DTO.Mapping;

public static class TodoListExtensions
{
    public static UpsertListCommand ToDto(this UpsertTodoListDto listDto)
    {
        return new UpsertListCommand
        {
            Name = listDto.Name,
            TodoTasks = listDto.TodoTasks
        };
    }
}