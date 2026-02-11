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
    public async Task<ActionResult> CreateTaskList(UpsertTodoListDto listDto)
    {
        // await _todoListService.CreateTodoList(listDto.ToDto());
        return NotFound();
    }

    /// <summary>
    /// Змінити існуючий список задач
    /// </summary>
    [HttpPut("{taskListId:guid}")]
    public async Task<ActionResult> UpdateTaskList(Guid taskListId, UpsertTodoListDto listDto)
    {
        return NotFound();
    }

    /// <summary>
    /// Видалити існуючий список задач
    /// </summary>
    [HttpDelete("{taskListId:guid}")]
    public async Task<ActionResult> DeleteTaskList(Guid taskListId)
    {
        return NotFound();
    }

    /// <summary>
    /// Отримати один існуючий список задач
    /// </summary>
    [HttpGet("{taskListId:guid}")]
    public async Task<ActionResult> GetTaskList(Guid taskListId)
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
    [HttpPost("{taskListId:guid}/users/{userId:guid}")]
    public async Task<ActionResult> AddUserToTaskList(Guid taskListId, Guid userId)
    {
        return NotFound();
    }

    /// <summary>
    /// Отримати звʼязки списку задач з користувачами
    /// </summary>
    [HttpGet("{taskListId:guid}/users")]
    public async Task<ActionResult> GetTaskListUsers(Guid taskListId)
    {
        return NotFound();
    }

    /// <summary>
    /// Прибрати звʼязок списку задач з користувачем
    /// </summary>
    [HttpDelete("{taskListId:guid}/users/{userId:guid}")]
    public async Task<ActionResult> RemoveUserFromTaskList(Guid taskListId, Guid userId)
    {
        return NotFound();
    }
}
