using HIT.DAL.Models.Policy.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.LatePolicy
{
    public interface IEmployeeLatePolicyRepository
    {
        Task<LatePolicyMaster?> GetActiveLatePolicyForEmployeeAsync(int employeeId, DateTime attendanceDate, int companyId);
        Task AssignPolicyToEmployeeAsync(int employeeId, int latePolicyId, int companyId);
    }
}
