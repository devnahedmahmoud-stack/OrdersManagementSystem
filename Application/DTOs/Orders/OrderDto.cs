using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Orders
{
    public class OrderDto
    {
        public int OrderNo { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        //public decimal? Shipping { get; set; }
        public decimal Total { get; set; }
        [JsonIgnore]
        public int UserId { get; set; }
        //public string? Address { get; set; }
        //public ICollection<OrderDetailsDto> orderDetails { get; set; } = new List<OrderDetailsDto>();

    }
}
