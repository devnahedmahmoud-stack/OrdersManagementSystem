using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Products;
using Domain.Entities;

namespace Application.Mapping
{
    public static class ProductMapping
    {
        public static ProductDto ToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryName = product.Category.Name
            };
        }
    }
}
