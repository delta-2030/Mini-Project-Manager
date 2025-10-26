using ServerApi.Models;
using ServerApi.DTOs;

namespace ServerApi.Services.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetTasksAsync(int userId, int projectId);
        Task<TaskItem?> CreateTaskAsync(int userId, int projectId, TaskCreateDto dto);
        Task<bool> UpdateTaskAsync(int userId, int projectId, int taskId, TaskCreateDto dto);
        Task<bool> DeleteTaskAsync(int userId, int projectId, int taskId);
        Task<bool> ToggleCompleteAsync(int userId, int projectId, int taskId, bool isCompleted);
    }
}
