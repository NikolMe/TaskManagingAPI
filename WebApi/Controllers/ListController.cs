using System.ComponentModel.DataAnnotations;
using Application.Abstractions;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTO.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/lists")]
public class ListController : ControllerBase
{
    private readonly ITodoListService _todoListService;
    private readonly IUserListManagingService _userListManagingService;

    public ListController(ITodoListService todoListService, IUserListManagingService userListManagingService)
    {
        _todoListService = todoListService;
        _userListManagingService = userListManagingService;
    }

    /// <summary>
    /// Створити новий список задач
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> CreateTaskList([FromBody, Required] UpsertTodoListDto listDto)
    {
        // await _todoListService.CreateTodoList(listDto.ToDto());
        return NotFound();
    }

    /// <summary>
    /// Змінити існуючий список задач
    /// </summary>
    [HttpPut("{listId:guid}")]
    public async Task<ActionResult> UpdateTaskList(Guid listId, [FromBody, Required] UpsertTodoListDto listDto)
    {
        return NotFound();
    }

    /// <summary>
    /// Видалити існуючий список задач
    /// </summary>
    [HttpDelete("{listId:guid}")]
    public async Task<ActionResult> DeleteTaskList(Guid listId)
    {
        return NotFound();
    }

    /// <summary>
    /// Отримати один існуючий список задач
    /// </summary>
    [HttpGet("{listId:guid}")]
    public async Task<ActionResult> GetTaskList(Guid listId)
    {
        return NotFound();
    }

    /// <summary>
    /// Отримати список списків задач
    /// з пагінацією та сортуванням за часом створення (від нових до старих)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetTaskLists([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return NotFound();
    }

    /// <summary>
    /// Додати звʼязок списку задач з користувачем
    /// </summary>
    [HttpPost("{listId:guid}/users/{userId:guid}")]
    public async Task<ActionResult> AddUserToTaskList(Guid listId, Guid userId)
    {
        return NotFound();
    }

    /// <summary>
    /// Отримати звʼязки списку задач з користувачами
    /// </summary>
    [HttpGet("{listId:guid}/users")]
    public async Task<ActionResult> GetTaskListUsers(Guid listId)
    {
        return NotFound();
    }

    /// <summary>
    /// Прибрати звʼязок списку задач з користувачем
    /// </summary>
    [HttpDelete("{listId:guid}/users/{userId:guid}")]
    public async Task<ActionResult> RemoveUserFromTaskList(Guid listId, Guid userId)
    {
        return NotFound();
    }
}
