using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Products
{
    public class PostProductDto
    {

        [Required(ErrorMessage = "Enter Product Name")]
        [MaxLength(ErrorMessage = "Use 250 characters or fewer for the Name")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Enter Product Price")]        
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Enter Category")]
        //[RegularExpression(@"^\d*$", ErrorMessage = "CategoryId must contain only numeric digits.")]
        public int CategoryId { get; set; } 

    }
}
