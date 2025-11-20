using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IEmployeeOTPermissionRepository
    {
        Task<EmployeeOTPermission?> GetByEmployeeIdAsync(int employeeId, int companyId);
        Task<int> CreateOrUpdateAsync(EmployeeOTPermission permission);
        Task<int> UpdateAsync(EmployeeOTPermission permission);
        Task<List<EmployeeOTPermission>> GetAllByCompanyIdAsync(int companyId);

    }
}
