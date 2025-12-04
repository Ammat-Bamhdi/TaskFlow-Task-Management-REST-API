using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models.DTOs.Common;
using TaskFlow.Models.DTOs.Tasks;
using TaskFlow.Models.Entities;
using TaskFlow.Services.Interfaces;

namespace TaskFlow.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TaskDto>> GetAllAsync(TaskFilterRequest filter, string userId)
    {
        var query = _context.Tasks
            .Include(t => t.Project)
            .Where(t => t.Project.UserId == userId)
            .AsQueryable();

        // Apply filters
        if (filter.ProjectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == filter.ProjectId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(t => t.Status == filter.Status.Value);
        }

        if (filter.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == filter.Priority.Value);
        }

        if (filter.DeadlineFrom.HasValue)
        {
            query = query.Where(t => t.Deadline >= filter.DeadlineFrom.Value);
        }

        if (filter.DeadlineTo.HasValue)
        {
            query = query.Where(t => t.Deadline <= filter.DeadlineTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.ToLower();
            query = query.Where(t => 
                t.Title.ToLower().Contains(searchTerm) || 
                (t.Description != null && t.Description.ToLower().Contains(searchTerm)));
        }

        if (filter.IsOverdue.HasValue && filter.IsOverdue.Value)
        {
            var now = DateTime.UtcNow;
            query = query.Where(t => t.Deadline.HasValue && t.Deadline.Value < now && t.Status != TaskItemStatus.Done);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply sorting
        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        // Apply pagination
        var page = filter.GetValidPage();
        var pageSize = filter.GetValidPageSize();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                Deadline = t.Deadline,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                CompletedAt = t.CompletedAt,
                ProjectId = t.ProjectId,
                ProjectName = t.Project.Name
            })
            .ToListAsync();

        return new PagedResult<TaskDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<TaskDto?> GetByIdAsync(int id, string userId)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Where(t => t.Id == id && t.Project.UserId == userId)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                Deadline = t.Deadline,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                CompletedAt = t.CompletedAt,
                ProjectId = t.ProjectId,
                ProjectName = t.Project.Name
            })
            .FirstOrDefaultAsync();
    }

    public async Task<TaskDto?> CreateAsync(CreateTaskRequest request, string userId)
    {
        // Verify project belongs to user
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == request.ProjectId && p.UserId == userId);

        if (project == null)
        {
            return null;
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Deadline = request.Deadline,
            ProjectId = request.ProjectId,
            Status = TaskItemStatus.ToDo,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            Deadline = task.Deadline,
            CreatedAt = task.CreatedAt,
            ProjectId = task.ProjectId,
            ProjectName = project.Name
        };
    }

    public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskRequest request, string userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id && t.Project.UserId == userId);

        if (task == null)
        {
            return null;
        }

        // Track status change for CompletedAt
        var wasNotDone = task.Status != TaskItemStatus.Done;
        var isNowDone = request.Status == TaskItemStatus.Done;

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.Deadline = request.Deadline;
        task.UpdatedAt = DateTime.UtcNow;

        // Set CompletedAt when task is marked as Done
        if (wasNotDone && isNowDone)
        {
            task.CompletedAt = DateTime.UtcNow;
        }
        else if (!isNowDone)
        {
            task.CompletedAt = null;
        }

        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            Deadline = task.Deadline,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            CompletedAt = task.CompletedAt,
            ProjectId = task.ProjectId,
            ProjectName = task.Project.Name
        };
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id && t.Project.UserId == userId);

        if (task == null)
        {
            return false;
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }

    private static IQueryable<TaskItem> ApplySorting(IQueryable<TaskItem> query, string sortBy, bool descending)
    {
        return sortBy.ToLower() switch
        {
            "title" => descending ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
            "status" => descending ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
            "priority" => descending ? query.OrderByDescending(t => t.Priority) : query.OrderBy(t => t.Priority),
            "deadline" => descending ? query.OrderByDescending(t => t.Deadline) : query.OrderBy(t => t.Deadline),
            "updatedat" => descending ? query.OrderByDescending(t => t.UpdatedAt) : query.OrderBy(t => t.UpdatedAt),
            _ => descending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt)
        };
    }
}

