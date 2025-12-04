using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models.DTOs.Projects;

public class UpdateProjectRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }
}

