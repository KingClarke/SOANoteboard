using Microsoft.EntityFrameworkCore;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly Context _db;

        public ProjectRepository(Context db) => _db = db;

        public async Task<IReadOnlyList<Project>> ListForOwnerAsync(int ownerId, CancellationToken ct = default)
        {
            return await _db.Projects
                .AsNoTracking()
                .Include(p => p.Tasks)
                .Where(p => p.OwnerId == ownerId)
                .OrderBy(p => p.Name)
                .ToListAsync(ct);
        }

        public async Task<Project?> FindAsync(int id, CancellationToken ct = default)
        {
            return await _db.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<bool> NameExistsAsync(int ownerId, string name, int? excludeId = null, CancellationToken ct = default)
        {
            return await _db.Projects
                .AsNoTracking()
                .AnyAsync(p => p.OwnerId == ownerId
                    && p.Name == name
                    && (excludeId == null || p.Id != excludeId), ct);
        }

        public async Task AddAsync(Project project, CancellationToken ct = default)
        {
            _db.Projects.Add(project);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Project project, CancellationToken ct = default)
        {
            _db.Projects.Update(project);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Project project, CancellationToken ct = default)
        {
            _db.Projects.Remove(project);
            await _db.SaveChangesAsync(ct);
        }
    }
}