using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    public record RegisterRequestDto(
        [ Required, EmailAddress, MaxLength(200)] string Email,
        [ Required, MaxLength(100)] string DisplayName,
        [ Required, MinLength(8), MaxLength(100)] string Password);

    public record LoginRequestDto(
        [ Required, EmailAddress] string Email,
        [ Required] string Password);

    public record AuthResponseDto(
        string Token,
        string TokenType,
        UserReadDto User);
}