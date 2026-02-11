using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Authorization;
using Application.Exceptions;
using Application.Models;
using Application.Specifications;
using Domain.Models;

namespace Application.Services;

public class TodoListService : ITodoListService
{
    private readonly IRepository<TodoList> _repository;

    public TodoListService(IRepository<TodoList> repository)
    {
        _repository = repository;
    }


    public async Task CreateTodoList(AuthorizationContext context, UpsertListCommand upsertListCommand)
    {
        if (!context.UserId.HasValue)
        {
            throw new InvalidOperationException("Cannot create a list without a user ID.");
        }

        var list = new TodoList
        {
            Name = upsertListCommand.Name,
            OwnerId = context.UserId.Value,
            Tasks = upsertListCommand.TodoTasks.Select(CreateTask).ToList()
        };

        await _repository.AddAsync(list);
    }

    public Task UpdateTodoList(AuthorizationContext context, Guid listId, UpsertListCommand upsertListCommand)
    {
        throw new NotImplementedException();
    }

    public Task DeleteTodoList(AuthorizationContext context, Guid listId)
    {
        if (!context.IsOwner(listId))
        {
            throw new UnauthorizedAccessException($"User {context.UserId} is not authorized to delete a list {listId}.");
        }

        return _repository.DeleteAsync(listId);
    }

    public async Task<TodoList> GetTodoList(AuthorizationContext context, Guid listId)
    {
        if (!context.IsAuthorizedUser(listId) && !context.IsOwner(listId))
        {
            throw new UnauthorizedAccessException($"User {context.UserId} is not authorized to access a list {listId}.");
        }

        var spec = new GetByIdSpec(listId);
        var list = await _repository.FirstOrDefaultAsync(spec);
        return list ?? throw new NotFoundException("Cannot find list with listId " + listId);
    }

    public Task<TodoList[]> GetAllLists(AuthorizationContext context)
    {
        if (!context.UserId.HasValue)
        {
            return Task.FromResult(Array.Empty<TodoList>());
        }

        var listIds = context.AvailableListIds.Concat(context.CreatedListIds);
        var spec = new AllListsSpec(listIds);
        return _repository.GetAsync(spec);
    }

    private static TodoTask CreateTask(string todoTask)
    {
        return new TodoTask
        {
            Title = todoTask
        };
    }
}