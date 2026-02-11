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
        if (!context.IsOwner(listId) && !context.IsAuthorizedUser(listId))
        {
            throw new UnauthorizedAccessException($"User {context.UserId} is not authorized to update a list {listId}.");
        }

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

        var spec = new GetListByIdSpec(listId);
        var list = await _repository.FirstOrDefaultAsync(spec);
        return list ?? throw new NotFoundException("Cannot find list with listId " + listId);
    }

    public Task<TodoList[]> GetAllLists(AuthorizationContext authContext, int page, int pageSize)
    {
        if (!authContext.UserId.HasValue ||
            (authContext.CreatedListIds.Count == 0 && authContext.AvailableListIds.Count == 0))
        {
            return Task.FromResult(Array.Empty<TodoList>());
        }

        var allAvailableListIds = authContext.AvailableListIds.Concat(authContext.CreatedListIds);
        var spec = new AllListsSpec(allAvailableListIds, take: pageSize, skip: pageSize *  (page - 1));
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