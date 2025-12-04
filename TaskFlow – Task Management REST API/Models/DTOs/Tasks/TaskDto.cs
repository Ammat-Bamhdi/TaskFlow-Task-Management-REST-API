using TaskFlow.Models.Entities;

namespace TaskFlow.Models.DTOs.Tasks;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public TaskPriority Priority { get; set; }
    public string PriorityName => Priority.ToString();
    public DateTime? Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public bool IsOverdue => Deadline.HasValue && Deadline.Value < DateTime.UtcNow && Status != TaskItemStatus.Done;
}

