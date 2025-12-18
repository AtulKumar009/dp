using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class EmployeeWorkTypeResponse
    {
        public int EmployeeWorkTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int WorkTypeId { get; set; }
        public int CategoryId { get; set; }
        public int WorkNatureId { get; set; }
        public int EmploymentTypeId { get; set; }

        // Optional: names for convenience
        public string? WorkTypeName { get; set; }
        public string? CategoryName { get; set; }
        public string? WorkNatureName { get; set; }
        public string? EmploymentTypeName { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public int CompanyId { get; set; }
        public bool IsActive { get; set; }

        // Audit fields
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
