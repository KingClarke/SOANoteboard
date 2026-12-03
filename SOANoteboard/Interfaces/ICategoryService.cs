using SOANoteboard.Dtos;

namespace SOANoteboard.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryReadDto>> ListAsync(CancellationToken ct = default);
        Task<CategoryReadDto> FindAsync(int id, CancellationToken ct = default);
        Task<CategoryReadDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default);
        Task<CategoryReadDto> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}