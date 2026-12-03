using Microsoft.EntityFrameworkCore;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly Context _db;
        public CategoryRepository(Context db) => _db = db;

        public async Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default)
        {
            return await _db.Categories
                .AsNoTracking()
                .Include(c => c.Tasks)
                .OrderBy(c => c.Name)
                .ToListAsync(ct);
        }

        public async Task<Category?> FindAsync(int id, CancellationToken ct = default)
        {
            return await _db.Categories
                .Include(c => c.Tasks)
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
            => _db.Categories.AsNoTracking().AnyAsync(c => c.Id == id, ct);

        public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var key = name.ToLower();

            return _db.Categories
                .AsNoTracking()
                .AnyAsync(c => c.Name.ToLower() == key
                            && (excludeId == null || c.Id != excludeId), ct);
        }

        public async Task AddAsync(Category category, CancellationToken ct = default)
        {
            _db.Categories.Add(category);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Category category, CancellationToken ct = default)
        {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Category category, CancellationToken ct = default)
        {
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync(ct);
        }
    }
}