using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class CreateUserFromEmployeeResponse
    {
        public int UserId { get; set; }
        public int EmployeeId { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Message { get; set; }
    }

}
