using SOANoteboard.Dtos;

namespace SOANoteboard.Interfaces
{
    public interface ITaskService
    {
        Task<IReadOnlyList<TaskReadDto>> ListAsync(int ownerId, int projectId, CancellationToken ct = default);
        Task<TaskReadDto> FindAsync(int ownerId, int projectId, int id, CancellationToken ct = default);
        Task<TaskReadDto> CreateAsync(int ownerId, int projectId, CreateTaskDto dto, CancellationToken ct = default);
        Task<TaskReadDto> UpdateAsync(int ownerId, int projectId, int id, UpdateTaskDto dto, CancellationToken ct = default);
        Task DeleteAsync(int ownerId, int projectId, int id, CancellationToken ct = default);
    }
}