using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow.Models.DTOs.Common;
using TaskFlow.Models.DTOs.Tasks;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>
    /// Get all tasks with filtering, sorting, and pagination
    /// </summary>
    /// <remarks>
    /// Filter options:
    /// - ProjectId: Filter by specific project
    /// - Status: 0=ToDo, 1=InProgress, 2=Done
    /// - Priority: 0=Low, 1=Medium, 2=High, 3=Critical
    /// - DeadlineFrom/DeadlineTo: Date range filter
    /// - SearchTerm: Search in title and description
    /// - IsOverdue: Filter overdue tasks (deadline passed and not done)
    /// 
    /// Sort options (SortBy): Title, Status, Priority, Deadline, CreatedAt, UpdatedAt
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] TaskFilterRequest filter)
    {
        var result = await _taskService.GetAllAsync(filter, GetUserId());
        return Ok(ApiResponse<PagedResult<TaskDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get a specific task by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id, GetUserId());

        if (task == null)
        {
            return NotFound(ApiResponse<TaskDto>.ErrorResponse("Task not found"));
        }

        return Ok(ApiResponse<TaskDto>.SuccessResponse(task));
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var task = await _taskService.CreateAsync(request, GetUserId());

        if (task == null)
        {
            return BadRequest(ApiResponse<TaskDto>.ErrorResponse(
                "Failed to create task. Make sure the project exists and belongs to you."));
        }

        return CreatedAtAction(
            nameof(GetById), 
            new { id = task.Id }, 
            ApiResponse<TaskDto>.SuccessResponse(task, "Task created successfully"));
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    /// <remarks>
    /// Status workflow: ToDo (0) → InProgress (1) → Done (2)
    /// When status changes to Done, CompletedAt timestamp is automatically set.
    /// </remarks>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        var task = await _taskService.UpdateAsync(id, request, GetUserId());

        if (task == null)
        {
            return NotFound(ApiResponse<TaskDto>.ErrorResponse("Task not found"));
        }

        return Ok(ApiResponse<TaskDto>.SuccessResponse(task, "Task updated successfully"));
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteAsync(id, GetUserId());

        if (!result)
        {
            return NotFound(ApiResponse<bool>.ErrorResponse("Task not found"));
        }

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Task deleted successfully"));
    }
}

