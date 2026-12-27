using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using Domain.Enums;

namespace Application.DTOs.User
{
    public class UserDto
    {
        public int Id { get; set; }        
        public string FullName { get; set; } = "";        
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";

    }
}
