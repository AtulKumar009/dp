using HIT.Common.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Attendance
{
    public interface IEmployeeOTPermissionService
    {
        Task<EmployeeOTPermissionResponse> CreateOrUpdateAsync(EmployeeOTPermissionRequest request);
        Task<EmployeeOTPermissionResponse?> GetByEmployeeIdAsync(int employeeId);
        Task<EmployeeOTPermissionResponse> UpdateAsync(EmployeeOTPermissionUpdateRequest request);
        Task<List<EmployeeOTPermissionResponse>> GetAllByCompanyIdAsync();
    }
}
