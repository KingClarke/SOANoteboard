using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]

    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;
        public UsersController(IUserService users) => _users = users;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<UserReadDto>>> GetAll(CancellationToken ct)
            => Ok(await _users.ListAsync(ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserReadDto>> GetById(int id, CancellationToken ct)
            => Ok(await _users.FindAsync(id, ct));

        [HttpPost]
        public async Task<ActionResult<UserReadDto>> Create(CreateUserDto dto, CancellationToken ct)
        {
            var created = await _users.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserReadDto>> Update(int id, UpdateUserDto dto, CancellationToken ct)
            => Ok(await _users.UpdateAsync(id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _users.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}