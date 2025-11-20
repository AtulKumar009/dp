using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class ResetWithTokenRequest
    {
        [Required]
        public string ResetToken { get; set; }

        [Required]
        public string NewPassword { get; set; }
    }
}
