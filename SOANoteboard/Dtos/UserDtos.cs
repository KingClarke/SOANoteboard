using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    public record UserReadDto(
        int Id,
        string Email,
        string DisplayName,
        DateTimeOffset CreatedAt,
        int ProjectCount);

    public record CreateUserDto(
        [ Required, EmailAddress, MaxLength(200)] string Email,
        [ Required, MaxLength(100)] string DisplayName,
        [ Required, MinLength(8), MaxLength(100)] string Password);

    public record UpdateUserDto(
        [ Required, MaxLength(100)] string DisplayName);
}