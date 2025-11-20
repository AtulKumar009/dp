using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AttendanceCalculation
{
    public class BulkEmployeeAttendanceRequest
    {
        public DateTime AttendanceDate { get; set; }
       
        public string? Remarks { get; set; }
    }
}
