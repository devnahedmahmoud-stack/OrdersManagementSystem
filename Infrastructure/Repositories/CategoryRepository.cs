using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categories;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDBContext _context;

        public CategoryRepository(AppDBContext context)
        {
            _context = context;
        }                              

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category= await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id && !c.IsDeleted)
                .Select(c=> CategoryMapping.ToDto(c))
                .FirstOrDefaultAsync();            
            return category;
        }

        public async Task<CategoryDto?> GetByNameAsync(string name)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Name==name && !c.IsDeleted)
                .Select(c => CategoryMapping.ToDto(c))
                .FirstOrDefaultAsync();                
            return category;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetCategorisAsync()
        {
            var categories=await _context.Categories
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .Select(c => CategoryMapping.ToDto(c))
                .ToListAsync();
            return categories;
        }
        public async Task<Category?> FindAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<int> AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category.Id; 
        }

        public async Task UpdateAsync(int id, Category category)
        {
            var categoryExist = await _context.Categories.FindAsync(id);
            if (categoryExist == null)
                return ;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
               return false;           

            category.IsDeleted = true;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return true;

        }
        public async Task<bool> HasActiveProducts(int id)
        {
            return _context.Products.Any(p => p.CategoryId == id && !p.IsDeleted);
        }

    }
}
