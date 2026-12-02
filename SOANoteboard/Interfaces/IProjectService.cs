using SOANoteboard.Dtos;

namespace SOANoteboard.Interfaces
{
    public interface IProjectService
    {
        // mapping happens in the service, so repository never sees Dtos
        Task<IReadOnlyList<ProjectReadDto>> ListAsync(int ownerId, CancellationToken ct = default);
        Task<ProjectReadDto?> FindAsync(int ownerId, int id, CancellationToken ct = default);
        Task<ProjectReadDto> CreateAsync(int ownerId, CreateProjectDto dto, CancellationToken ct = default);
        Task<ProjectReadDto> UpdateAsync(int ownerId, int id, UpdateProjectDto dto, CancellationToken ct = default);
        Task DeleteAsync(int ownerId, int id, CancellationToken ct = default);
    }
}