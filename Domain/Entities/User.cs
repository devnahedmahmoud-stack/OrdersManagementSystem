using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        [Required,MaxLength(250)]
        public string FullName { get; set; } = "";
        [Required, MaxLength(50),EmailAddress]
        public string Email { get; set; } = "";
        [JsonIgnore, Required, MaxLength(50)]
        public string PassWord { get; set; } = "";
        [Required, MaxLength(50)]
        public string Role { get; set; } = "";
        public bool IsDeleted { get; set; }
        public ICollection<Category>? Categories { get; set; }
        public ICollection<Product>? Products { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
