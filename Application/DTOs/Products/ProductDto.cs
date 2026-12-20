using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Domain.Entities;

namespace Application.DTOs.Products
{
    public class ProductDto
    {        
        public int Id { get; set; }
        [Required, MaxLength(250)]
        public string Name { get; set; } = "";
        [Required]
        public decimal Price { get; set; }        
        public string CategoryName { get; set; } = "";
    }
}
