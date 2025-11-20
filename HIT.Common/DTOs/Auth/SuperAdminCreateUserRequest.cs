using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class SuperAdminCreateUserRequest
    {
        public string Name { get; set; } = string.Empty;
        public string EmailOrPhone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } 
       //public int? CompanyId { get; set; }
    }

}
