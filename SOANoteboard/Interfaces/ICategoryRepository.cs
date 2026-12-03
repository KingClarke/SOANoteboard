using SOANoteboard.Models;

namespace SOANoteboard.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default);
        Task<Category?> FindAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsAsync(int id, CancellationToken ct = default);
        Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken ct = default);
        Task AddAsync(Category category, CancellationToken ct = default);
        Task UpdateAsync(Category category, CancellationToken ct = default);
        Task DeleteAsync(Category category, CancellationToken ct = default);
    }
}