using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categories;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDBContext _context;

        public ProductRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(int page, int size)
        {
            var products = await _context.Products
                .AsNoTracking()
                .Where(p => !p.IsDeleted)
                .Skip((page - 1) * size).Take(size)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();
            return products;

        }
        public async Task<IReadOnlyList<ProductDto>> GetProductswithinPricesAsync(string? name, decimal? minPrice, decimal? maxPrice, int page, int size)
        {
            if (string.IsNullOrWhiteSpace(name) && minPrice is null && maxPrice is null)
                return await GetProductsAsync(page, size);

            IQueryable<Product> query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(name))
            {
                var trimmedName = name.Trim();
                query = query.Where(p => p.Name.Contains(trimmedName));
            }

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            return await query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(p => ProductMapping.ToDto(p))
                .ToListAsync();
        }


        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Id == id && !p.IsDeleted)
                .Select(p => ProductMapping.ToDto(p))
                .FirstOrDefaultAsync();
            return product;
        }

        public async Task<ProductDto?> GetByNameAsync(string name)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Name == name && !p.IsDeleted)
                .Select(p => ProductMapping.ToDto(p))
                .FirstOrDefaultAsync();
            return product;
        }
        public async Task<IReadOnlyList<ProductDto>> GetProductsContainsAsync(string name, int page, int size)
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(name) && !p.IsDeleted)
                .Skip((page - 1) * size).Take(size)
                .Select(p => ProductMapping.ToDto(p))
                .ToListAsync();
            return products;
        }


        public async Task<IReadOnlyList<ProductDto>> GetProductsbyCategoryAsync(int categoryId, int page, int size)
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId && !p.IsDeleted)
                .Skip((page - 1) * size).Take(size)
                .Select(p => ProductMapping.ToDto(p))
                .ToListAsync();
            return products;
        }

        public async Task<Product?> FindAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<int> AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product.Id;
        }

        public async Task UpdateAsync(int id, Product product)
        {

            var productExist = await _context.Products.FindAsync(id);
            if (productExist == null)
                return;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            product.IsDeleted = true;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return true;

        }
        public async Task<Dictionary<int, Product>> ExistingOrderProducts(List<int> ids)
        {
            return await _context.Products
                .AsNoTracking()
             .Where(p => ids.Contains(p.Id) && !p.IsDeleted)
             .ToDictionaryAsync(p => p.Id);

        }

    }
}
