using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class EmployeeEarlyLeaveHistory
    {
        public int EarlyLeaveHistoryId { get; set; }
        public int CompanyId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime LeaveDate { get; set; }
        public int EarlyMinutes { get; set; }
    }
}
