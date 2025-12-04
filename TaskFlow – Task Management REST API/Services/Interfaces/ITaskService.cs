using TaskFlow.Models.DTOs.Common;
using TaskFlow.Models.DTOs.Tasks;

namespace TaskFlow.Services.Interfaces;

public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetAllAsync(TaskFilterRequest filter, string userId);
    Task<TaskDto?> GetByIdAsync(int id, string userId);
    Task<TaskDto?> CreateAsync(CreateTaskRequest request, string userId);
    Task<TaskDto?> UpdateAsync(int id, UpdateTaskRequest request, string userId);
    Task<bool> DeleteAsync(int id, string userId);
}

