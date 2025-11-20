using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Auth
{
    public class UserWithEmployeesDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<EmployeeDTO> Employees { get; set; } = new();
    }

    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
    }
}
