using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs
{
    public class RegisterUserRequest
    {
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        [Required(ErrorMessage = "Enter password")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Enter confirm password")]
        public string ConfirmPassword { get; set; }
    }
}
