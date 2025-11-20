using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class AuthResponse
    {
        public UserDTO User { get; set; } = new();
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public bool SubscriptionActive { get; set; }
        public string SubscriptionMessage { get; set; } = string.Empty;

    }
}
