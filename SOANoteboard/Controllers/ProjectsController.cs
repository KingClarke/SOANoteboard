using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;
using System.Security.Claims;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/projects")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private readonly IProjectService _projects;
        public ProjectsController(IProjectService projects) => _projects = projects;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProjectReadDto>>> GetAll(CancellationToken ct)
            => Ok(await _projects.ListAsync(CurrentUserId, ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProjectReadDto>> GetById(int id, CancellationToken ct)
            => Ok(await _projects.FindAsync(CurrentUserId, id, ct));

        [HttpPost]
        public async Task<ActionResult<ProjectReadDto>> Create(CreateProjectDto dto, CancellationToken ct)
        {
            var created = await _projects.CreateAsync(CurrentUserId, dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProjectReadDto>> Update(int id, UpdateProjectDto dto, CancellationToken ct)
            => Ok(await _projects.UpdateAsync(CurrentUserId, id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _projects.DeleteAsync(CurrentUserId, id, ct);
            return NoContent();
        }
    }
}