using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    public record RegisterRequestDto(
        [property: Required, EmailAddress, MaxLength(200)] string Email,
        [property: Required, MaxLength(100)] string DisplayName,
        [property: Required, MinLength(8), MaxLength(100)] string Password);

    public record LoginRequestDto(
        [property: Required, EmailAddress] string Email,
        [property: Required] string Password);

    public record AuthResponseDto(
        string Token,
        string TokenType,
        UserReadDto User);
}