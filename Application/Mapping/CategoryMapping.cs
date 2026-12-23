using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categories;
using Domain.Entities;

namespace Application.Mapping
{
    public static class CategoryMapping
    {
        public static CategoryDto ToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
            };
        }
    }
}
