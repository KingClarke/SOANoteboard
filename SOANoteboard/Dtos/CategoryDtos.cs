using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    public record CategoryReadDto(
        int Id,
        string Name,
        string? Color,
        int TaskCount);

    public record CreateCategoryDto(
        [ Required, MaxLength(50)] string Name,
        [ MaxLength(9)] string? Color);

    public record UpdateCategoryDto(
        [ Required, MaxLength(50)] string Name,
        [ MaxLength(9)] string? Color);
}