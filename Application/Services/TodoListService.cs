using Application.Abstractions;
using Application.Authorization;
using Application.Models;
using Domain.Models;

namespace Application.Services;

public class TodoListService : ITodoListService
{
    private readonly IRepository<TodoList> _repository;

    public TodoListService(IRepository<TodoList> repository)
    {
        _repository = repository;
    }


    public Task CreateTodoList(AuthorizationContext context, UpsertListCommand upsertListCommand)
    {
        throw new NotImplementedException();
    }

    public Task UpdateTodoList(AuthorizationContext context, Guid listId, UpsertListCommand upsertListCommand)
    {
        throw new NotImplementedException();
    }

    public Task DeleteTodoList(AuthorizationContext context, Guid listId)
    {
        throw new NotImplementedException();
    }

    public Task<TodoList> GetTodoList(AuthorizationContext context, Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TodoList[]> GetAllLists(AuthorizationContext context)
    {
        throw new NotImplementedException();
    }
}