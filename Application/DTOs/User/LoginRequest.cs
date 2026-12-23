using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.User
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Enter Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Enter PassWord")]        
        public string PassWord { get; set; } = "";

    }
}
