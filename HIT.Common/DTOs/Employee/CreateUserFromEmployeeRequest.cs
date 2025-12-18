using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class CreateUserFromEmployeeRequest
    {
        public int EmployeeId { get; set; }
        public string Role { get; set; } // Example: HRAdmin, Manager, etc.
    }
}
