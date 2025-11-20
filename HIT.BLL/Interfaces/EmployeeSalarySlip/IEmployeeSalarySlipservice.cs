using HIT.Common.DTOs.EmployeeSalarySlip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.EmployeeSalarySlip
{
    public interface IEmployeeSalarySlipservice
    {
        Task<IEnumerable<EmployeeSalarySlipResponse>> GetEmployeeSalarySlipsAsync(int employeeId, DateTime monthYear);
    }
}
