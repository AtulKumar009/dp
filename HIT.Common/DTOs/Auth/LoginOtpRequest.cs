using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class LoginOtpRequest
    {
        public string EmailOrPhone { get; set; } = string.Empty;
    }
}
