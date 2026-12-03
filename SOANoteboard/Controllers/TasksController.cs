using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/projects/{projectId:int}/tasks")]
    public class TasksController : ControllerBase
    {
        // Temporary until authentication provides the real user id.
        private const int DemoOwnerId = 1;

        private readonly ITaskService _tasks;
        public TasksController(ITaskService tasks) => _tasks = tasks;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TaskReadDto>>> GetAll(int projectId, CancellationToken ct)
            => Ok(await _tasks.ListAsync(DemoOwnerId, projectId, ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskReadDto>> GetById(int projectId, int id, CancellationToken ct)
            => Ok(await _tasks.FindAsync(DemoOwnerId, projectId, id, ct));

        [HttpPost]
        public async Task<ActionResult<TaskReadDto>> Create(int projectId, CreateTaskDto dto, CancellationToken ct)
        {
            var created = await _tasks.CreateAsync(DemoOwnerId, projectId, dto, ct);
            return CreatedAtAction(nameof(GetById), new { projectId, id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TaskReadDto>> Update(int projectId, int id, UpdateTaskDto dto, CancellationToken ct)
            => Ok(await _tasks.UpdateAsync(DemoOwnerId, projectId, id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int projectId, int id, CancellationToken ct)
        {
            await _tasks.DeleteAsync(DemoOwnerId, projectId, id, ct);
            return NoContent();
        }
    }
}