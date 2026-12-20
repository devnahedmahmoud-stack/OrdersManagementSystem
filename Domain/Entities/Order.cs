using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }= DateTime.Now;
        public  decimal? Shipping { get; set; }
        [Required]
        public decimal Total { get; set; }
        [MaxLength(250)]
        public string? Address { get; set; } 
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public bool IsDeleted { get; set; }
    }
}
