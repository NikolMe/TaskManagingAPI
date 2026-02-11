using Application.Models;
using Domain.Models;
using WebApi.DTO.Models;

namespace WebApi.DTO.Mapping;

public static class TodoListExtensions
{
    public static UpsertListCommand ToCommand(this UpsertTodoListDto listDto)
    {
        return new UpsertListCommand
        {
            Name = listDto.Name,
            TodoTasks = listDto.TodoTasks
        };
    }

    public static TodoListInfoDto ToInfoDto(this TodoList list)
    {
        return new TodoListInfoDto
        {
            Id = list.Id,
            Title = list.Name,
            CreatedAt = list.CreatedAt
        };
    }

    public static TodoListDto ToDto(this TodoList list)
    {
        return new TodoListDto
        {
            Id = list.Id,
            Title = list.Name,
            CreatedAt = list.CreatedAt,
            Tasks = list.Tasks == null ? [] : list.Tasks.Select(ToDto).ToArray(),
            Owner = list.Owner == null ? null : ToDto(list.Owner)
        };
    }

    public static TodoTaskDto ToDto(this TodoTask task)
    {
        return new TodoTaskDto
        {
            Id = task.Id,
            Title = task.Title,
            IsCompleted = task.IsCompleted,
        };
    }

    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
        };
    }
}