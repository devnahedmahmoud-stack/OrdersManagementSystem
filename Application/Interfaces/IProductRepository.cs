using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Products;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductDto>> GetProducts(int page, int size);

        
        
    }
}
