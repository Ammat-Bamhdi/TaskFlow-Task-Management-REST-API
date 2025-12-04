using TaskFlow.Models.Entities;

namespace TaskFlow.Models.DTOs.Tasks;

/// <summary>
/// Filter, sort, and pagination parameters for task lists
/// </summary>
public class TaskFilterRequest
{
    // Filtering
    public int? ProjectId { get; set; }
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public DateTime? DeadlineFrom { get; set; }
    public DateTime? DeadlineTo { get; set; }
    public string? SearchTerm { get; set; }
    public bool? IsOverdue { get; set; }

    // Sorting
    public string SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;

    // Pagination
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Validation
    public int GetValidPage() => Page < 1 ? 1 : Page;
    public int GetValidPageSize() => PageSize < 1 ? 10 : PageSize > 100 ? 100 : PageSize;
}

