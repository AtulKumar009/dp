using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.SalaryCalculation
{
    public class SalaryCalculationTypeConfig:AuditInfo
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int CalculationType { get; set; } // store enum as int
    }
}
