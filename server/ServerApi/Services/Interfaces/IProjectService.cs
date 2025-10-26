using ServerApi.Models;
using ServerApi.DTOs;

namespace ServerApi.Services.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetProjectsForUserAsync(int userId);
        Task<Project?> GetProjectAsync(int userId, int projectId);
        Task<Project> CreateProjectAsync(int userId, ProjectCreateDto dto);
        Task<bool> UpdateProjectAsync(int userId, int projectId, ProjectCreateDto dto);  // 👈 ADD THIS
        Task<bool> DeleteProjectAsync(int userId, int projectId);                        // 👈 AND THIS
    }
}
