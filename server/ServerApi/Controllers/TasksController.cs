using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerApi.DTOs;
using ServerApi.Services.Interfaces;
using System.Security.Claims;

namespace ServerApi.Controllers
{
    [ApiController]
    [Route("api/projects/{projectId}/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _svc;
        public TasksController(ITaskService svc) { _svc = svc; }

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Get(int projectId) => Ok(await _svc.GetTasksAsync(UserId, projectId));

        [HttpPost]
        public async Task<IActionResult> Create(int projectId, TaskCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var t = await _svc.CreateTaskAsync(UserId, projectId, dto);
            if (t == null) return NotFound("Project not found");
            return Ok(t);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int projectId, int id, TaskCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ok = await _svc.UpdateTaskAsync(UserId, projectId, id, dto);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int projectId, int id)
        {
            var ok = await _svc.DeleteTaskAsync(UserId, projectId, id);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> Toggle(int projectId, int id, [FromBody] bool isCompleted)
        {
            var ok = await _svc.ToggleCompleteAsync(UserId, projectId, id, isCompleted);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
