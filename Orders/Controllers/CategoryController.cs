using System.Security.Claims;
using Application.DTOs.Categories;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Orders.Filters;

namespace Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController :BaseApiController // ControllerBase
    {

        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        //private int CurrentUserId => int.Parse(User.FindFirstValue("sub")!);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _categoryRepository.GetCategorisAsync();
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

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(PostCategoryDto postCategory)
        {
            var existCategory = await _categoryRepository.GetByNameAsync(postCategory.Name);
            if (existCategory != null)
                return Conflict(new { message = "Category exists." });

            //try
            //{
                var category = new Category
                {
                    Name = postCategory.Name,
                    UserId = CurrentUserId,
                    IsDeleted = false
                };
                var id = await _categoryRepository.AddAsync(category);
                return CreatedAtAction(nameof(GetById), new { id }, CategoryMapping.ToDto(category));
            //}
            //catch (Exception)
            //{
            //    return Unauthorized(new {message= "Sub claim is missing or invalid." });
            //}
            
        }

        [Authorize(Policy = "AdminOnly")]
        [AuditChanges<Category>]
        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Update(int id,PostCategoryDto postCategory)
        {
            var category =await _categoryRepository.FindAsync(id);
            if (category == null || category.IsDeleted)
                return NotFound();

            var existCategory = await _categoryRepository.GetByNameAsync(postCategory.Name);
            if (existCategory != null && existCategory.Id !=id)
                return Conflict(new { message = "Category exists." });

            //if (category.UserId != CurrentUserId)
            //    return Forbid();

            category.Name = postCategory.Name;
            
            await _categoryRepository.UpdateAsync(id,category);
            return NoContent();
        }

        [Authorize(Policy = "AdminOnly")]
        [AuditChanges<Category>]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete( int id)
        {
            var category = await _categoryRepository.FindAsync(id);
            if (category == null || category.IsDeleted)
                return NotFound();
            
            if (await _categoryRepository.HasActiveProducts(id))
            return Conflict("Can not delete category ,there are products related to it.");

            await _categoryRepository.DeleteAsync(id);
            return NoContent();

        }



    }
}
