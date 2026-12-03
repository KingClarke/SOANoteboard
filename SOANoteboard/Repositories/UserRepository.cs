using Microsoft.EntityFrameworkCore;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly Context _db;
        public UserRepository(Context db) => _db = db;

        public async Task<IReadOnlyList<User>> ListAsync(CancellationToken ct = default)
        {
            return await _db.Users
                .AsNoTracking()
                .Include(u => u.Projects)
                .OrderBy(u => u.Email)
                .ToListAsync(ct);
        }

        public async Task<User?> FindAsync(int id, CancellationToken ct = default)
        {
            return await _db.Users
                .Include(u => u.Projects)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public async Task<User?> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            var key = email.Trim().ToLower();

            return await _db.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == key, ct);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default)
        {
            var key = email.Trim().ToLower();

            return _db.Users
                .AsNoTracking()
                .AnyAsync(u => u.Email.ToLower() == key
                            && (excludeId == null || u.Id != excludeId), ct);
        }

        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(User user, CancellationToken ct = default)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(User user, CancellationToken ct = default)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync(ct);
        }
    }
}