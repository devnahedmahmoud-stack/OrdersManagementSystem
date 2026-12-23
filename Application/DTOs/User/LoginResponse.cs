using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.User
{
    public class LoginResponse
    {
        public string Token { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public DateTime ExpiresAt { get; set; }

    }
}
