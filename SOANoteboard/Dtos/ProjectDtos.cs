using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    // What the API returns to the client
    public record ProjectReadDto(
        int Id,
        string Name,
        string? Description,
        int TaskCount,
        DateTimeOffset CreatedAt);

    // What the client sends to create a project
    public record CreateProjectDto(
        [property: Required, MaxLength(100)] string Name,
        [property: MaxLength(500)] string? Description);

    // What the client sends to replace a project
    public record UpdateProjectDto(
        [property: Required, MaxLength(100)] string Name,
        [property: MaxLength(500)] string? Description);
}