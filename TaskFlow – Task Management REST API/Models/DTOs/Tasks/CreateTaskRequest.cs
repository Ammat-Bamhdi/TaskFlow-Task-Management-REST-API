using System.ComponentModel.DataAnnotations;
using TaskFlow.Models.Entities;

namespace TaskFlow.Models.DTOs.Tasks;

public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? Deadline { get; set; }

    [Required]
    public int ProjectId { get; set; }
}

