using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }        
        public string Name { get; set; } = "";
        public  int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<Product>? Products { get; set; }        
        public bool IsDeleted { get; set; }

    }
}
