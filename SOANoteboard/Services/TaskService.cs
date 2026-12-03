using SOANoteboard.Dtos;
using SOANoteboard.Exceptions;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _tasks;
        private readonly IProjectRepository _projects;
        private readonly ICategoryRepository _categories;

        public TaskService(ITaskRepository tasks, IProjectRepository projects, ICategoryRepository categories)
        {
            _tasks = tasks;
            _projects = projects;
            _categories = categories;
        }

        public async Task<IReadOnlyList<TaskReadDto>> ListAsync(int ownerId, int projectId, CancellationToken ct = default)
        {
            await GetOwnedProjectAsync(ownerId, projectId, ct);
            var tasks = await _tasks.ListForProjectAsync(projectId, ct);
            return tasks.Select(ToReadDto).ToList();
        }

        public async Task<TaskReadDto> FindAsync(int ownerId, int projectId, int id, CancellationToken ct = default)
        {
            await GetOwnedProjectAsync(ownerId, projectId, ct);
            var task = await GetTaskInProjectAsync(projectId, id, ct);
            return ToReadDto(task);
        }

        public async Task<TaskReadDto> CreateAsync(int ownerId, int projectId, CreateTaskDto dto, CancellationToken ct = default)
        {
            await GetOwnedProjectAsync(ownerId, projectId, ct);
            await EnsureCategoryExistsAsync(dto.CategoryId, ct);

            var task = new TaskItem
            {
                ProjectId = projectId,
                Title = dto.Title.Trim(),
                DueDate = dto.DueDate,
                CategoryId = dto.CategoryId,
                IsComplete = false,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _tasks.AddAsync(task, ct);
            return ToReadDto(task);
        }

        public async Task<TaskReadDto> UpdateAsync(int ownerId, int projectId, int id, UpdateTaskDto dto, CancellationToken ct = default)
        {
            await GetOwnedProjectAsync(ownerId, projectId, ct);
            var task = await GetTaskInProjectAsync(projectId, id, ct);
            await EnsureCategoryExistsAsync(dto.CategoryId, ct);

            task.Title = dto.Title.Trim();
            task.DueDate = dto.DueDate;
            task.CategoryId = dto.CategoryId;
            task.IsComplete = dto.IsComplete;

            await _tasks.UpdateAsync(task, ct);
            return ToReadDto(task);
        }

        public async Task DeleteAsync(int ownerId, int projectId, int id, CancellationToken ct = default)
        {
            await GetOwnedProjectAsync(ownerId, projectId, ct);
            var task = await GetTaskInProjectAsync(projectId, id, ct);
            await _tasks.DeleteAsync(task, ct);
        }

        // Rule 1: the parent project must exist and belong to the caller.
        private async Task<Project> GetOwnedProjectAsync(int ownerId, int projectId, CancellationToken ct)
        {
            var project = await _projects.FindAsync(projectId, ct);

            if (project is null || project.OwnerId != ownerId)
                throw new NotFoundException($"Project {projectId} was not found.");

            return project;
        }

        // Rule 2: the task must actually live in the project named in the URL.
        private async Task<TaskItem> GetTaskInProjectAsync(int projectId, int id, CancellationToken ct)
        {
            var task = await _tasks.FindAsync(id, ct);

            if (task is null || task.ProjectId != projectId)
                throw new NotFoundException($"Task {id} was not found in project {projectId}.");

            return task;
        }

        // Rule 3: if a category is supplied, it must exist.
        private async Task EnsureCategoryExistsAsync(int? categoryId, CancellationToken ct)
        {
            if (categoryId is null) return;

            if (!await _categories.ExistsAsync(categoryId.Value, ct))
                throw new NotFoundException($"Category {categoryId} was not found.");
        }

        private static TaskReadDto ToReadDto(TaskItem t) =>
            new(t.Id, t.ProjectId, t.Title, t.IsComplete, t.DueDate,
                t.CategoryId, t.Category?.Name, t.CreatedAt);
    }
}