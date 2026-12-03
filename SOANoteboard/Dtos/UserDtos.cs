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
        [property: Required, EmailAddress, MaxLength(200)] string Email,
        [property: Required, MaxLength(100)] string DisplayName,
        [property: Required, MinLength(8), MaxLength(100)] string Password);

    public record UpdateUserDto(
        [property: Required, MaxLength(100)] string DisplayName);
}