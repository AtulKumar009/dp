using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class EmployeeWorkTypeRequest
    {
        public int EmployeeId { get; set; }
        public int WorkTypeId { get; set; }
        public int CategoryId { get; set; }       // new
        public int WorkNatureId { get; set; }     // new
        public int EmploymentTypeId { get; set; } // new
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }
}
