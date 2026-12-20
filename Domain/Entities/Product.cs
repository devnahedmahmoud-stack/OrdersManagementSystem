using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }        
        public string Name { get; set; } = "";        
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<OrderItem>? OrderItems { get; set; } 
        public bool IsDeleted { get; set; }
    }
}
