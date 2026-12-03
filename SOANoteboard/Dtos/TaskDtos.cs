using System.ComponentModel.DataAnnotations;

namespace SOANoteboard.Dtos
{
    public record TaskReadDto(
        int Id,
        int ProjectId,
        string Title,
        bool IsComplete,
        DateTimeOffset? DueDate,
        int? CategoryId,
        string? CategoryName,
        DateTimeOffset CreatedAt);

    public record CreateTaskDto(
        [ Required, MaxLength(200)] string Title,
        DateTimeOffset? DueDate,
        int? CategoryId);

    public record UpdateTaskDto(
        [ Required, MaxLength(200)] string Title,
        DateTimeOffset? DueDate,
        int? CategoryId,
        bool IsComplete);
}