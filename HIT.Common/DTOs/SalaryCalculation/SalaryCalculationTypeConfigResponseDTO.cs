using HIT.Common.Enums.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class SalaryCalculationTypeConfigResponseDTO
    {
       
            public int Id { get; set; }
            public int CompanyId { get; set; }
            public SalaryCalculationType CalculationType { get; set; }
            // AUDIT FIELDS
            public DateTime CreatedAt { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? UpdatedAt { get; set; }
            public int? UpdatedBy { get; set; }
        }
}
