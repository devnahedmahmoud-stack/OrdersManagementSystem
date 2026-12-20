using Application.DTOs.Categories;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _categoryRepository.GetCategoris();
            return Ok(categories);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }
        [HttpGet("search")]
        public async Task<ActionResult<CategoryDto?>> GetByName([FromQuery] string name)
        {
            var category = await _categoryRepository.GetByNameAsync(name);
            if (category == null)
                return NotFound();

            return Ok(category);
        }
        [HttpPost]
        public async Task<ActionResult<int>> Create(PostCategoryDto postCategory)
        {
            var category = new Category
            {
                Name = postCategory.Name,
                UserId = 1,
                IsDeleted = false
            };
            var id = await _categoryRepository.AddAsync(category);
            return CreatedAtAction(nameof(GetById), new { id }, category);
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id,PostCategoryDto postCategory)
        {
            var category =await _categoryRepository.FindAsync(id);
            if (category == null)
                return NotFound();

            category.Name = postCategory.Name;
            
            await _categoryRepository.UpdateAsync(category);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var category = await _categoryRepository.FindAsync(id);
            if (category == null)
                return NotFound();

            await _categoryRepository.DeleteAsync(id);
            return NoContent();

        }



    }
}
