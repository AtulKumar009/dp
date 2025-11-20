using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HIT.Common.DTOs.Auth
{
    public class SignupResponse
    {
        public UserDTO User { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }
}
