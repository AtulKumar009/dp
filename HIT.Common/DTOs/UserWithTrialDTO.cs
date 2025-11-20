using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs
{
    public class UserWithTrialDTO
    {
        public bool HasActiveSubscription;

        // 🔹 User Info
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string EmailOrPhone { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ProfileImageUrl { get; set; }
        public int? CompanyId { get; set; }

        // 🔹 Trial Info
        public DateTime? TrialStart { get; set; }
        public DateTime? TrialEnd { get; set; }

        // 🔹 Computed property
        public bool IsTrialActive => TrialEnd.HasValue && TrialEnd.Value >= DateTime.UtcNow;
    }
}
