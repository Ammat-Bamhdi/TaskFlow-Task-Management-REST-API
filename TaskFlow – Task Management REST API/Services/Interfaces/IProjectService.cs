using TaskFlow.Models.DTOs.Projects;

namespace TaskFlow.Services.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllAsync(string userId);
    Task<ProjectDto?> GetByIdAsync(int id, string userId);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, string userId);
    Task<ProjectDto?> UpdateAsync(int id, UpdateProjectRequest request, string userId);
    Task<bool> DeleteAsync(int id, string userId);
}

