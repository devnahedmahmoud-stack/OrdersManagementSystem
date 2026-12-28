using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Orders
{
    public class PostOrderItemRequest
    {

        [Required(ErrorMessage = "Enter ProductId")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Enter Quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Enter Price")]
        public decimal Price { get; set; }

    }
}
