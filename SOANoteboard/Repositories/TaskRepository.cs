using Microsoft.EntityFrameworkCore;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly Context _db;

        public TaskRepository(Context db) => _db = db;

        public async Task<IReadOnlyList<TaskItem>> ListForProjectAsync(int projectId, CancellationToken ct = default)
        {
            return await _db.Tasks
                .AsNoTracking()
                .Include(t => t.Category)
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.IsComplete)
                .ThenBy(t => t.DueDate)
                .ToListAsync(ct);
        }

        public async Task<TaskItem?> FindAsync(int id, CancellationToken ct = default)
        {
            return await _db.Tasks
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        public async Task AddAsync(TaskItem task, CancellationToken ct = default)
        {
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
        {
            _db.Tasks.Update(task);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(TaskItem task, CancellationToken ct = default)
        {
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync(ct);
        }
    }
}