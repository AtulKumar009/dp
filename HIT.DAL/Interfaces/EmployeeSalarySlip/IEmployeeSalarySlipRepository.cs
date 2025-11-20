using HIT.DAL.Models.Employee_Salary_Slip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.EmployeeSalarySlip
{
    public interface IEmployeeSalarySlipRepository
    {
        Task<IEnumerable<EmployeeSalarySlipModel>> GetEmployeeSalarySlipsAsync(int employeeId, DateTime monthYear);

    }
}
