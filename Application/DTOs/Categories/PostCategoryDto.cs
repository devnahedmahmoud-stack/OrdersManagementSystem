using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Categories
{
    public class PostCategoryDto
    {        
        [Required(ErrorMessage = "Enter Category Name")]
        [MaxLength(ErrorMessage = "Use 250 characters or fewer for the Name")]
        public string Name { get; set; } = "";

    }
}
