using System.Security.Claims;
using Application.DTOs.Categories;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Mapping;
using Azure;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Orders.Extensions;
using Orders.Filters;
using Orders.Middleware;

namespace Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseApiController // ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        //private int userId => User.GetUserId();
        //protected int CurrentUserId => User.GetUserId();


        //private int CurrentUserId => int.Parse(User.FindFirstValue("sub")!);
        //private int CurrentUserId
        //{
        //    get
        //    {
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
        //            ?? User.FindFirstValue("sub");

        //        if (string.IsNullOrEmpty(userId))
        //            throw new UnauthorizedAccessException("User ID claim is missing.");

        //        return int.Parse(userId);
        //    }
        //}


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] string? name,[FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice,[FromQuery] int pageNo=1,[FromQuery] int pageSize=10)
        {

            if (pageNo < 0 ||  pageSize < 0)
                return BadRequest("PageNo and pageSize values cannot be negative.");
            
            if ((minPrice.HasValue && minPrice < 0) || (maxPrice.HasValue && maxPrice < 0))
                return BadRequest("Price values cannot be negative.");

            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                return BadRequest("minPrice cannot be greater than maxPrice.");

            var products = await _productRepository.GetProductswithinPricesAsync(name,minPrice,maxPrice,pageNo,pageSize);
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }
        [HttpGet("SearchByProductName")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetByName([FromQuery] string name)
        {
            var product = await _productRepository.GetByNameAsync(name);
            if (product == null)
                return NotFound();

            return Ok(product);
        }


        [HttpGet("SearchProductsbyCategory")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProductsbyCategory([FromQuery] int categoryId,int pageNo =1, int pageSize=10)
        {
            if (pageNo < 0 || pageSize < 0)
                return BadRequest("PageNo and pageSize values cannot be negative.");

            var category = await _categoryRepository.FindAsync(categoryId);
            if (category == null || category.IsDeleted)
                return NotFound("Category does not exist.");

            var products = await _productRepository.GetProductsbyCategoryAsync(categoryId, pageNo, pageSize);
            return Ok(products);
        }


        [HttpGet("SearchProductNameContains")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProductsContains([FromQuery] string name, int pageNo = 1, int pageSize = 10)
        {
            if (pageNo < 0 || pageSize < 0)
                return BadRequest("PageNo and pageSize values cannot be negative.");

            var products = await _productRepository.GetProductsContainsAsync(name, pageNo, pageSize);
            return Ok(products);
        }


        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(PostProductDto postProductDto)
        {
            var existProduct = await _productRepository.GetByNameAsync(postProductDto.Name);
            if (existProduct != null)
                return Conflict( "Product exists." );
            if (postProductDto.Price <= 0)
                return BadRequest("Price should be greater than 0" );

            var category = await _categoryRepository.FindAsync(postProductDto.CategoryId);
            if (category == null || category.IsDeleted)
                return NotFound("Category does not exist.");

            //try
            //{
                var product = new Product
                {
                    Name = postProductDto.Name,
                    Price = postProductDto.Price,
                    CategoryId= postProductDto.CategoryId,
                    UserId = CurrentUserId,
                    IsDeleted = false
                };
                var id = await _productRepository.AddAsync(product);
                return CreatedAtAction(nameof(GetById), new { id }, ProductMapping.ToDto(product));
            //}
            //catch (Exception)
            //{
            //    return Unauthorized(new { message = "Sub claim is missing or invalid." });
            //}

        }

        [Authorize(Policy = "AdminOnly")]
        [AuditChanges<Product>]
        [HttpPatch("{id:int}")]
        public async Task<ActionResult> Update(int id, PostProductDto postProductDto)
        {
            var product = await _productRepository.FindAsync(id);
            if (product == null || product.IsDeleted)
                return NotFound();

            var existProduct = await _productRepository.GetByNameAsync(postProductDto.Name);
            if (existProduct != null && existProduct.Id != id)
                return Conflict("Product exists.");
            if (postProductDto.Price <= 0)
                return BadRequest("Price should be greater than 0");

            var category = await _categoryRepository.FindAsync(postProductDto.CategoryId);
            if (category == null || category.IsDeleted)
                return NotFound("Category does not exist.");

            //if (category.UserId != CurrentUserId)
            //    return Forbid();

            product.Name = postProductDto.Name;
            product.Price = postProductDto.Price;
            product.CategoryId = postProductDto.CategoryId;

            await _productRepository.UpdateAsync(id, product);
            return NoContent();
        }

        [Authorize(Policy = "AdminOnly")]
        [AuditChanges<Product>]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await _productRepository.FindAsync(id);
            if (product == null || product.IsDeleted)
                return NotFound();

            //if (category.UserId != CurrentUserId)
            //    return Forbid();
            
            await _productRepository.DeleteAsync(id);
            return NoContent();

        }

    }
}
