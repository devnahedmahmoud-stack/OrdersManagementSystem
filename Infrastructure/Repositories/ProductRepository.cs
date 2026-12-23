using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Products;
using Application.Interfaces;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository:IProductRepository
    {
        private readonly AppDBContext _context;

        public ProductRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDto>> GetProducts(int page, int size)
        {
            var products =await _context.Products.Skip((page-1)*size).Take(size)
                .Select(p=>new ProductDto
                {
                    Id=p.Id,
         Name=p.Name,
        Price=p.Price,
        CategoryName=p.Category.Name
                })
                .ToListAsync();
            return products;

        }
    }
}
