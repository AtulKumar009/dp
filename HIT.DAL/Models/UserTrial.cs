using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class UserTrial
    {
        public int TrialId { get; set; }
        public int UserId { get; set; }

        public DateTime TrialStart { get; set; } = DateTime.UtcNow;
        public DateTime TrialEnd { get; set; } = DateTime.UtcNow.AddDays(7);
    }
}
