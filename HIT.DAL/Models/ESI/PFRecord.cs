using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ESI
{
    public class PFRecord
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public decimal TotalWage { get; set; }
        public decimal Basic { get; set; }
        public decimal DA { get; set; }
        public decimal OtherComponents { get; set; }
        public decimal EmployeePF { get; set; }
        public decimal EmployerPF { get; set; }
        public int Other1 { get; set; }
        public int Other2 { get; set; }
    }
}
