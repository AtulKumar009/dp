using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class EmployeeSalaryComponent
    {
        public int Id { get; set; }
        public int EmployeeSalaryId { get; set; }

        public string ComponentName { get; set; }         // Basic, HRA, etc.
        public string CalculationType { get; set; }       // Fixed, % of CTC, etc.
        public decimal Value { get; set; }
    }
}
