using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class EmployeeActivePolicyRequestDto
    {
        public int EmployeeId { get; set; }
        public DateTime? OnDate { get; set; } // null = today
    }
}
