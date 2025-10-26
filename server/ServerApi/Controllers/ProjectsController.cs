using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerApi.DTOs;
using ServerApi.Services.Interfaces;
using System.Security.Claims;

namespace ServerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _svc;
        public ProjectsController(IProjectService svc) { _svc = svc; }

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _svc.GetProjectsForUserAsync(UserId));

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _svc.GetProjectAsync(UserId, id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProjectCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var p = await _svc.CreateProjectAsync(UserId, dto);
            return Ok(p);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProjectCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ok = await _svc.UpdateProjectAsync(UserId, id, dto);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _svc.DeleteProjectAsync(UserId, id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
