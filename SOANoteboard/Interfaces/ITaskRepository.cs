using SOANoteboard.Models;

namespace SOANoteboard.Interfaces
{
    public interface ITaskRepository
    {
        Task<IReadOnlyList<TaskItem>> ListForProjectAsync(int projectId, CancellationToken ct = default);
        Task<TaskItem?> FindAsync(int id, CancellationToken ct = default);
        Task AddAsync(TaskItem task, CancellationToken ct = default);
        Task UpdateAsync(TaskItem task, CancellationToken ct = default);
        Task DeleteAsync(TaskItem task, CancellationToken ct = default);
    }
}