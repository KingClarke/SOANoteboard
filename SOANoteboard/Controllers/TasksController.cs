using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;
using System.Security.Claims;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/projects/{projectId:int}/tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private readonly ITaskService _tasks;
        public TasksController(ITaskService tasks) => _tasks = tasks;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TaskReadDto>>> GetAll(int projectId, CancellationToken ct)
            => Ok(await _tasks.ListAsync(CurrentUserId, projectId, ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskReadDto>> GetById(int projectId, int id, CancellationToken ct)
            => Ok(await _tasks.FindAsync(CurrentUserId, projectId, id, ct));

        [HttpPost]
        public async Task<ActionResult<TaskReadDto>> Create(int projectId, CreateTaskDto dto, CancellationToken ct)
        {
            var created = await _tasks.CreateAsync(CurrentUserId, projectId, dto, ct);
            return CreatedAtAction(nameof(GetById), new { projectId, id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TaskReadDto>> Update(int projectId, int id, UpdateTaskDto dto, CancellationToken ct)
            => Ok(await _tasks.UpdateAsync(CurrentUserId, projectId, id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int projectId, int id, CancellationToken ct)
        {
            await _tasks.DeleteAsync(CurrentUserId, projectId, id, ct);
            return NoContent();
        }
    }
}