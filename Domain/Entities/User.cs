using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using Domain.Enums;


namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }        
        public string FullName { get; set; } = "";
        [EmailAddress]
        public string Email { get; set; } = "";
        [JsonIgnore]
        public string PassWordHash { get; set; } = "";        
        public UserRole Role { get; set; } = UserRole.Customer;
        public bool IsDeleted { get; set; }= false;
        public ICollection<Category>? Categories { get; set; }
        public ICollection<Product>? Products { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
