using Application.Authorization;
using Application.Models;
using Domain.Models;

namespace Application.Abstractions;

public interface ITodoListService
{
    Task CreateTodoList(AuthorizationContext context, UpsertListCommand upsertListCommand);

    Task UpdateTodoList(AuthorizationContext context, Guid listId, UpsertListCommand upsertListCommand);

    Task DeleteTodoList(AuthorizationContext context, Guid listId);

    Task<TodoList> GetTodoList(AuthorizationContext context, Guid listId);

    Task<TodoList[]> GetAllLists(AuthorizationContext authContext, int page, int pageSize);
}