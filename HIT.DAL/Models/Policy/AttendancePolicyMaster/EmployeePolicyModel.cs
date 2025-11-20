using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.AttendancePolicyMaster
{
    public class EmployeePolicyModel
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int PolicyId { get; set; }
        public string PolicyName { get; set; } = string.Empty;

        public int CompanyId { get; set; }
    }
}
