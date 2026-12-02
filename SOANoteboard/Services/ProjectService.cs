using SOANoteboard.Dtos;
using SOANoteboard.Exceptions;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projects;

        public ProjectService(IProjectRepository projects) => _projects = projects;

        public async Task<IReadOnlyList<ProjectReadDto>> ListAsync(int ownerId, CancellationToken ct = default)
        {
            var projects = await _projects.ListForOwnerAsync(ownerId, ct);
            return projects.Select(ToReadDto).ToList();
        }

        public async Task<ProjectReadDto> FindAsync(int ownerId, int id, CancellationToken ct = default)
        {
            var project = await GetOwnedProjectAsync(ownerId, id, ct);
            return ToReadDto(project);
        }

        public async Task<ProjectReadDto> CreateAsync(int ownerId, CreateProjectDto dto, CancellationToken ct = default)
        {
            var name = dto.Name.Trim();

            if (await _projects.NameExistsAsync(ownerId, name, null, ct))
                throw new ConflictException($"A project called '{name}' already exists.");

            var project = new Project
            {
                OwnerId = ownerId,
                Name = name,
                Description = dto.Description?.Trim(),
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _projects.AddAsync(project, ct);
            return ToReadDto(project);
        }

        public async Task<ProjectReadDto> UpdateAsync(int ownerId, int id, UpdateProjectDto dto, CancellationToken ct = default)
        {
            var project = await GetOwnedProjectAsync(ownerId, id, ct);
            var name = dto.Name.Trim();

            if (await _projects.NameExistsAsync(ownerId, name, id, ct))
                throw new ConflictException($"A project called '{name}' already exists.");

            project.Name = name;
            project.Description = dto.Description?.Trim();

            await _projects.UpdateAsync(project, ct);
            return ToReadDto(project);
        }

        public async Task DeleteAsync(int ownerId, int id, CancellationToken ct = default)
        {
            var project = await GetOwnedProjectAsync(ownerId, id, ct);
            await _projects.DeleteAsync(project, ct);
        }

        // Returns 404 rather than 403 on purpose:
        // telling a stranger that /api/projects/7 exists but isn't theirs leaks information.
        private async Task<Project> GetOwnedProjectAsync(int ownerId, int id, CancellationToken ct)
        {
            var project = await _projects.FindAsync(id, ct);

            if (project is null || project.OwnerId != ownerId)
                throw new NotFoundException($"Project {id} was not found.");

            return project;
        }

        // The DTO entity mapping lives here and nowhere else
        private static ProjectReadDto ToReadDto(Project p) =>
            new(p.Id, p.Name, p.Description, p.Tasks.Count, p.CreatedAt);
    }
}