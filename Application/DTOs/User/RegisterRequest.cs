using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.DTOs.User
{
    public class RegisterRequest
    {                
        [Required(ErrorMessage = "Enter User Full Name")]
        [MaxLength(ErrorMessage = "Use 250 characters or fewer for the Full Name")]
        public string FullName { get; set; } = "";        

        [Required(ErrorMessage = "Enter Email")]
        [MaxLength(ErrorMessage = "Use 50 characters or fewer for the Email")]
        [EmailAddress(ErrorMessage ="Enter valid Email")]        
        public string Email { get; set; } = "";
        
        [Required(ErrorMessage = "Enter PassWord")]
        [MaxLength(ErrorMessage = "Use 10 characters or fewer for the PassWord")]
        public string PassWord { get; set; } = "";        

    }
}
