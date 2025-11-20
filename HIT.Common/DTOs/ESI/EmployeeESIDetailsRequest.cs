using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class EmployeeESIDetailsRequest
    {
        public int EmployeeId { get; set; } // FK -> EmployeeMaster
        public string ESINumber { get; set; } // ESIC-registered number
        public bool IsApplicable { get; set; } // True/False
        public DateTime CoverageStartDate { get; set; }
        public DateTime? CoverageEndDate { get; set; } // If exited
    }
}
