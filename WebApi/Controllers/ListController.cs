using System.ComponentModel.DataAnnotations;
using Application.Abstractions;
using Microsoft.AspNetCore.Mvc;
using WebApi.Authorization;
using WebApi.DTO.Mapping;
using WebApi.DTO.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/lists")]
public class ListController : ControllerBase
{
    private readonly ITodoListService _todoListService;
    private readonly IUserListManagingService _userListManagingService;
    private readonly IAuthorizationContextProvider _authorizationContextProvider;

    public ListController(
        ITodoListService todoListService,
        IUserListManagingService userListManagingService,
        IAuthorizationContextProvider authorizationContextProvider)
    {
        _todoListService = todoListService;
        _userListManagingService = userListManagingService;
        _authorizationContextProvider = authorizationContextProvider;
    }

    /// <summary>
    /// Створити новий список задач
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> CreateList([FromBody, Required] UpsertTodoListDto listDto)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        await _todoListService.CreateTodoList(authContext, listDto.ToCommand());

        return Ok();
    }

    /// <summary>
    /// Змінити існуючий список задач
    /// </summary>
    [HttpPut("{listId:guid}")]
    public async Task<ActionResult> UpdateList(Guid listId, [FromBody, Required] UpsertTodoListDto listDto)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        await _todoListService.UpdateTodoList(authContext, listId, listDto.ToCommand());
        return Ok();
    }

    /// <summary>
    /// Видалити існуючий список задач
    /// </summary>
    [HttpDelete("{listId:guid}")]
    public async Task<ActionResult> DeleteList(Guid listId)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        await _todoListService.DeleteTodoList(authContext, listId);

        return NoContent();
    }

    /// <summary>
    /// Отримати один існуючий список задач
    /// </summary>
    [HttpGet("{listId:guid}")]
    public async Task<ActionResult> GetList(Guid listId)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        var list = await _todoListService.GetTodoList(authContext, listId);

        return Ok(list.ToDto());
    }

    /// <summary>
    /// Отримати список списків задач
    /// з пагінацією та сортуванням за часом створення (від нових до старих)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetLists([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        var lists = await _todoListService.GetAllLists(authContext, page, pageSize);

        return Ok(lists.Select(x => x.ToInfoDto()));
    }

    /// <summary>
    /// Додати звʼязок списку задач з користувачем
    /// </summary>
    [HttpPost("{listId:guid}/users/{userId:guid}")]
    public async Task<ActionResult> AddUserToList(Guid listId, Guid userId)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        await _userListManagingService.ProvideAccessToListForList(authContext, listId, userId);

        return Ok();
    }

    /// <summary>
    /// Отримати звʼязки списку задач з користувачами
    /// </summary>
    [HttpGet("{listId:guid}/users")]
    public async Task<ActionResult> GetListUsers(Guid listId)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        var users = await _userListManagingService.GetUsersWithAccessForList(authContext, listId);

        return Ok(users.Select(x => x.ToDto()));
    }

    /// <summary>
    /// Прибрати звʼязок списку задач з користувачем
    /// </summary>
    [HttpDelete("{listId:guid}/users/{userId:guid}")]
    public async Task<ActionResult> RemoveUserFromList(Guid listId, Guid userId)
    {
        var authContext = await _authorizationContextProvider.GetAuthorizationContext(HttpContext.Items);
        await _userListManagingService.RemoveAccessToListForUser(authContext, listId, userId);

        return NoContent();
    }
}
