using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categories;
using Application.DTOs.Products;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<ProductDto>> GetProductsAsync(int page, int size);
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto?> GetByNameAsync(string name);
        Task<IReadOnlyList<ProductDto>> GetProductsContainsAsync(string name, int page, int size);
        Task<IReadOnlyList<ProductDto>> GetProductsbyCategoryAsync(int categoryId, int page, int size); 
        Task<IReadOnlyList<ProductDto>> GetProductswithinPricesAsync(string? name, decimal? minPrice,decimal? maxPrice, int page, int size);
        Task<int> AddAsync(Product product);
        Task<Product?> FindAsync(int id);        
        Task UpdateAsync(int id, Product category);
        Task<bool> DeleteAsync(int id);
        Task<Dictionary<int,Product>> ExistingOrderProducts(List<int> ids);


    }
}
