using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Base;
namespace HIT.DAL.Models
{
    public class User : AuditInfo
    {
        public int UserId { get; set; }
        public string Name { get; set; }  = string.Empty;
        public string EmailOrPhone { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;
        public ICollection<RefreshToken>? RefreshTokens { get; set; }
        public string? ImageUrl { get; set; }
        // public IFormFile? ProfileImage { get; set; }
        public int? CompanyId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

    }
}
