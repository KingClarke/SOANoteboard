using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _users;
        private readonly ITokenService _tokens;

        public AuthController(IUserService users, ITokenService tokens)
        {
            _users = users;
            _tokens = tokens;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterRequestDto dto, CancellationToken ct)
        {
            var user = await _users.CreateAsync(new CreateUserDto(dto.Email, dto.DisplayName, dto.Password), ct);
            return Ok(BuildResponse(user));
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto dto, CancellationToken ct)
        {
            var user = await _users.VerifyCredentialsAsync(dto.Email, dto.Password, ct);

            if (user is null)
                return Unauthorized(new { error = "Invalid email or password." });

            return Ok(BuildResponse(user));
        }

        private AuthResponseDto BuildResponse(UserReadDto user) =>
            new(_tokens.CreateToken(user.Id, user.Email, user.DisplayName), "Bearer", user);
    }
}