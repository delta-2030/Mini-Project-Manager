using Microsoft.EntityFrameworkCore;
using ServerApi.Data;
using ServerApi.DTOs;
using ServerApi.Models;
using ServerApi.Services.Interfaces;



namespace ServerApi.Services.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _db;
        public ProjectService(ApplicationDbContext db) { _db = db; }

        public async Task<IEnumerable<Project>> GetProjectsForUserAsync(int userId)
        {
            return await _db.Projects
                        .Where(p => p.UserId == userId)
                        .Include(p => p.Tasks)
                        .ToListAsync();
        }

        public async Task<Project?> GetProjectAsync(int userId, int projectId)
        {
            return await _db.Projects
                        .Where(p => p.UserId == userId && p.Id == projectId)
                        .Include(p => p.Tasks)
                        .FirstOrDefaultAsync();
        }

        public async Task<Project> CreateProjectAsync(int userId, ProjectCreateDto dto)
        {
            var p = new Project
            {
                Title = dto.Title,
                Description = dto.Description,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            _db.Projects.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }

        public async Task<bool> UpdateProjectAsync(int userId, int projectId, ProjectCreateDto dto)
        {
            var p = await _db.Projects.FirstOrDefaultAsync(x => x.Id == projectId && x.UserId == userId);
            if (p == null) return false;
            p.Title = dto.Title;
            p.Description = dto.Description;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProjectAsync(int userId, int projectId)
        {
            var p = await _db.Projects.FirstOrDefaultAsync(x => x.Id == projectId && x.UserId == userId);
            if (p == null) return false;
            _db.Projects.Remove(p);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
