using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.Enums;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HIT.Common.DTOs.Auth
{
    public class SignupRequest
    {
        [Required]
        
        public string EmailOrPhone { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#\$%\^&\*])(?=.{6,}).*$",
            ErrorMessage = "Password must be at least 6 characters long and include 1 capital letter, 1 number, and 1 special character.")]
        public string Password { get; set; } = string.Empty;
        [Required]
        public RoleEnum Role { get; set; }

        
    }
   }
 