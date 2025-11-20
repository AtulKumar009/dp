using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class OTCalculationRequest
    {
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }    // Which day
        public int AttendanceRecordId { get; set; }

    }
}
