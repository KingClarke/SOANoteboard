using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    public record CategoryReadDto(
        int Id,
        string Name,
        string? Color,
        int TaskCount);

    public record CreateCategoryDto(
        [property: Required, MaxLength(50)] string Name,
        [property: MaxLength(9)] string? Color);

    public record UpdateCategoryDto(
        [property: Required, MaxLength(50)] string Name,
        [property: MaxLength(9)] string? Color);
}