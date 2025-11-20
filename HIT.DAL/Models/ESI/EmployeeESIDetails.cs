using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ESI
{
    public class EmployeeESIDetails
    {
        public int EmployeeESIId { get; set; }
        public int CompanyId { get; set; } // FK -> CompanyMaster
        public int EmployeeId { get; set; } // FK -> EmployeeMaster
        public string ESINumber { get; set; } // ESIC-registered number
        public bool IsApplicable { get; set; } // True/False
        public DateTime CoverageStartDate { get; set; }
        public DateTime? CoverageEndDate { get; set; } // If exited

        // Audit fields
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

       
    }
}
