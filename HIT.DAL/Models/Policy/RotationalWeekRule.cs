using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class RotationalWeekRule
    {
        public int WeekNumber { get; set; }
        public List<string> OffDays { get; set; }
    }
}
