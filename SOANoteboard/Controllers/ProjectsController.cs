using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        // Temporary: replaced by the JWT user id once authentication exists
        private const int DemoOwnerId = 1;

        private readonly IProjectService _projects;
        public ProjectsController(IProjectService projects) => _projects = projects;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProjectReadDto>>> GetAll(CancellationToken ct)
            => Ok(await _projects.ListAsync(DemoOwnerId, ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProjectReadDto>> GetById(int id, CancellationToken ct)
            => Ok(await _projects.FindAsync(DemoOwnerId, id, ct));

        [HttpPost]
        public async Task<ActionResult<ProjectReadDto>> Create(CreateProjectDto dto, CancellationToken ct)
        {
            var created = await _projects.CreateAsync(DemoOwnerId, dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProjectReadDto>> Update(int id, UpdateProjectDto dto, CancellationToken ct)
            => Ok(await _projects.UpdateAsync(DemoOwnerId, id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _projects.DeleteAsync(DemoOwnerId, id, ct);
            return NoContent();
        }
    }
}