using HIT.DAL.Models.ApplyLeave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApplyLeave
{
    public interface IEmployeeLeaveRepository
    {
        Task<int> CreateEmployeeApplyLeaveAsync(EmployeeLeaveMaster model);
        Task<IEnumerable<EmployeeLeaveMaster>> GetAllEmployeeApplyLeaveAsync(int companyId);
        Task<IEnumerable<EmployeeLeaveMaster>> GetAllEmployeeApplyLeaveBYIdAsync(int applyLeaveId , int companyId );

        Task AddApproverMappingAsync(int applyLeaveId, int approverId);
        Task<IEnumerable<int>> GetApproversByLeaveIdAsync(int applyLeaveId);
        Task<IEnumerable<int>> GetApproversByLeaveEmployeeIdIdAsync(int employeeId , int compnayId);
        Task<IEnumerable<EmployeeLeaveMaster>> GetEmployeeLeavesByEmployeeIdAsync(int employeeId, int companyId);
        Task<EmployeeLeaveMaster> GetEmployeeLeaveByReferenceIdAsync(int referenceId, int companyId);
        Task UpdateEmployeeLeaveStatusAsync(EmployeeLeaveMaster model);
        Task UpdateLeaveStatusAsync(int leaveId, int statusId);



    }
}
