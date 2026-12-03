using Microsoft.AspNetCore.Mvc;
using SOANoteboard.Dtos;
using SOANoteboard.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SOANoteboard.Controllers
{
    [ApiController]
    [Route("api/categories")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categories;

        public CategoriesController(ICategoryService categories) => _categories = categories;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CategoryReadDto>>> GetAll(CancellationToken ct)
            => Ok(await _categories.ListAsync(ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryReadDto>> GetById(int id, CancellationToken ct)
            => Ok(await _categories.FindAsync(id, ct));

        [HttpPost]
        public async Task<ActionResult<CategoryReadDto>> Create(CreateCategoryDto dto, CancellationToken ct)
        {
            var created = await _categories.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CategoryReadDto>> Update(int id, UpdateCategoryDto dto, CancellationToken ct)
            => Ok(await _categories.UpdateAsync(id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _categories.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}