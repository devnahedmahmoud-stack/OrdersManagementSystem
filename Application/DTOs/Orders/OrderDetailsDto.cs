using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.DTOs.Orders
{
    public class OrderDetailsDto
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int OrderId { get; set; }
        public string ProductName { get; set; } = "";

    }
}
