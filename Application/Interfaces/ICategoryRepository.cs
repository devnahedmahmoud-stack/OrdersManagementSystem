using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categories;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface ICategoryRepository
    {
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<CategoryDto?> GetByNameAsync(string name);
        Task<IReadOnlyList<CategoryDto>> GetCategorisAsync();
        Task<Category?> FindAsync(int id);
        Task <int> AddAsync(Category category);
        Task UpdateAsync(int id,Category category);
        Task<bool> DeleteAsync(int id);

        Task<bool> HasActiveProducts(int id);
    }
}
