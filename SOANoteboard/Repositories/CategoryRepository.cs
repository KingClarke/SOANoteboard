using Microsoft.EntityFrameworkCore;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly Context _db;

        public CategoryRepository(Context db) => _db = db;

        public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
            => _db.Categories.AsNoTracking().AnyAsync(c => c.Id == id, ct);
    }
}