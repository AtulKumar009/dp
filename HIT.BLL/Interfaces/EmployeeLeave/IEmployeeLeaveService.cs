using HIT.Common.DTOs.EmployeeLeave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.EmployeeLeave
{
    public interface IEmployeeLeaveService
    {
        Task<EmployeeLeaveResponse>CreateEmployeeApplyLeave(EmployeeLeaveRequest request);
        Task<List<EmployeeLeaveResponse>> GetAllEmployeeLeaves();
        Task<List<EmployeeLeaveResponse>> GetLeavesByEmployeeId(int employeeId);
        Task<List<EmployeeLeaveResponse>> GetAllEmployeeApplyLeavesById(int applyLeaveId);


    }
}
