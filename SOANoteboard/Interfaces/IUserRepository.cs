using SOANoteboard.Models;

namespace SOANoteboard.Interfaces
{
    public interface IUserRepository
    {
        Task<IReadOnlyList<User>> ListAsync(CancellationToken ct = default);
        Task<User?> FindAsync(int id, CancellationToken ct = default);
        Task<User?> FindByEmailAsync(string email, CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default);
        Task AddAsync(User user, CancellationToken ct = default);
        Task UpdateAsync(User user, CancellationToken ct = default);
        Task DeleteAsync(User user, CancellationToken ct = default);
    }
}