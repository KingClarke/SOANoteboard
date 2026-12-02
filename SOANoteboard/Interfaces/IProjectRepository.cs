using SOANoteboard.Models;

namespace SOANoteboard.Interfaces
{
    public interface IProjectRepository
    {
        // All Async to prevent blocking the thread pool
        Task<IReadOnlyList<Project>> ListForOwnerAsync(int ownerId, CancellationToken ct = default);
        Task<Project?> FindAsync(int id, CancellationToken ct = default);
        Task<bool> NameExistsAsync(int ownerId, string name, int? excludeId = null, CancellationToken ct = default);
        Task AddAsync(Project project, CancellationToken ct = default);
        Task UpdateAsync(Project project, CancellationToken ct = default);
        Task DeleteAsync(Project project, CancellationToken ct = default);
    }
}