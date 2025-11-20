using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class ResendOtpRequest
    {
        public string EmailOrPhone { get; set; }
        public string Purpose { get; set; } // optional (signup/login/forgot)
    }
}
