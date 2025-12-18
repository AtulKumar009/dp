using HIT.Common.DTOs.ShiftMapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HIT.BLL.Services.ShiftMapping.EmployeeShiftMappingService;

namespace HIT.BLL.Interfaces.ShiftMapping
{
    public interface IEmployeeShiftMappingService
    {
        Task<EmployeeShiftMappingResponse> AssignShiftAsync(EmployeeShiftMappingRequest dto);
        Task<EmployeeShiftMappingResponse?> GetByIdAsync(int id);
        Task<IEnumerable<EmployeeShiftMappingResponse>> GetByEmployeeAsync(int employeeId, DateTime? onDate = null);
        Task<IEnumerable<EmployeeShiftMappingResponse>> GetAllAsync();
        Task<bool> CanMarkAttendanceAsync(int employeeId);
        Task<ShiftMappingImportResult> ImportShiftMappingsAsync(Stream fileStream);
        Task<byte[]> ExportShiftMappingsAsync();
    }
}
