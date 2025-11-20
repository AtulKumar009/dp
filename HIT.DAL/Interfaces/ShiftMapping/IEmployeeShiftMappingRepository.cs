using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ShiftMapping
{
    public interface IEmployeeShiftMappingRepository
    {
        Task<int> AssignShiftToEmployeeAsync(int employeeId, int shiftId, int companyId, int createdBy, DateTime effectiveFrom, DateTime? effectiveTo);
        Task<EmployeeShiftMapping?> GetByIdAsync(int id);
        Task<IEnumerable<EmployeeShiftMapping>> GetAllAsync(int companyId);
        Task<IEnumerable<EmployeeShiftMapping>> GetByEmployeeAsync(int employeeId, int companyId, DateTime? onDate = null);
        
    }
}
