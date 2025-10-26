using Microsoft.EntityFrameworkCore;
using ServerApi.Data;
using ServerApi.DTOs;
using ServerApi.Models;
using ServerApi.Services.Interfaces;

namespace ServerApi.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _db;
        public TaskService(ApplicationDbContext db) { _db = db; }

        public async Task<IEnumerable<TaskItem>> GetTasksAsync(int userId, int projectId)
        {
            return await _db.Tasks
                .Include(t => t.Project)
                .Where(t => t.ProjectId == projectId && t.Project!.UserId == userId)
                .ToListAsync();
        }

        public async Task<TaskItem?> CreateTaskAsync(int userId, int projectId, TaskCreateDto dto)
        {
            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);
            if (project == null) return null;

            var t = new TaskItem
            {
                Title = dto.Title,
                DueDate = dto.DueDate,
                ProjectId = projectId,
                IsCompleted = false
            };

            _db.Tasks.Add(t);
            await _db.SaveChangesAsync();
            return t;
        }

        public async Task<bool> UpdateTaskAsync(int userId, int projectId, int taskId, TaskCreateDto dto)
        {
            var t = await _db.Tasks.Include(x => x.Project).FirstOrDefaultAsync(x => x.Id == taskId && x.ProjectId == projectId && x.Project!.UserId == userId);
            if (t == null) return false;
            t.Title = dto.Title;
            t.DueDate = dto.DueDate;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int userId, int projectId, int taskId)
        {
            var t = await _db.Tasks.Include(x => x.Project).FirstOrDefaultAsync(x => x.Id == taskId && x.ProjectId == projectId && x.Project!.UserId == userId);
            if (t == null) return false;
            _db.Tasks.Remove(t);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleCompleteAsync(int userId, int projectId, int taskId, bool isCompleted)
        {
            var t = await _db.Tasks.Include(x => x.Project).FirstOrDefaultAsync(x => x.Id == taskId && x.ProjectId == projectId && x.Project!.UserId == userId);
            if (t == null) return false;
            t.IsCompleted = isCompleted;
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
