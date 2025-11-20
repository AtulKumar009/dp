using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    
    public class ResetPasswordRequest
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required]
        public string Otp { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#\$%\^&\*])(?=.{6,}).*$",
            ErrorMessage = "New password must be at least 6 characters long and include 1 capital letter, 1 number, and 1 special character.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
