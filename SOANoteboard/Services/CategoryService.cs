using SOANoteboard.Dtos;
using SOANoteboard.Exceptions;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categories;
        public CategoryService(ICategoryRepository categories) => _categories = categories;

        public async Task<IReadOnlyList<CategoryReadDto>> ListAsync(CancellationToken ct = default)
        {
            var categories = await _categories.ListAsync(ct);
            return categories.Select(ToReadDto).ToList();
        }

        public async Task<CategoryReadDto> FindAsync(int id, CancellationToken ct = default)
        {
            var category = await _categories.FindAsync(id, ct)
                ?? throw new NotFoundException($"Category {id} was not found.");

            return ToReadDto(category);
        }

        public async Task<CategoryReadDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default)
        {
            var name = dto.Name.Trim();

            if (await _categories.NameExistsAsync(name, null, ct))
                throw new ConflictException($"A category called '{name}' already exists.");

            var category = new Category
            {
                Name = name,
                Color = dto.Color
            };

            await _categories.AddAsync(category, ct);
            return ToReadDto(category);
        }

        public async Task<CategoryReadDto> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default)
        {
            var category = await _categories.FindAsync(id, ct)
                ?? throw new NotFoundException($"Category {id} was not found.");

            var name = dto.Name.Trim();

            if (await _categories.NameExistsAsync(name, id, ct))
                throw new ConflictException($"A category called '{name}' already exists.");

            category.Name = name;
            category.Color = dto.Color;

            await _categories.UpdateAsync(category, ct);
            return ToReadDto(category);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var category = await _categories.FindAsync(id, ct)
                ?? throw new NotFoundException($"Category {id} was not found.");

            await _categories.DeleteAsync(category, ct);
        }

        private static CategoryReadDto ToReadDto(Category c) =>
            new(c.Id, c.Name, c.Color, c.Tasks.Count);
    }
}