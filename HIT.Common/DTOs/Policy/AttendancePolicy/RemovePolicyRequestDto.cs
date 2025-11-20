using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class RemovePolicyRequestDto
    {
        public int EmployeeId { get; set; }
        public int PolicyId { get; set; }
    }
}
