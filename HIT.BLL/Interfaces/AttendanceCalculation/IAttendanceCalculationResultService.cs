using HIT.Common.DTOs.Policy.AttendancePolicy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.AttendanceCalculation
{
    public interface IAttendanceCalculationResultService
    {
        Task<int>CreateAttendanceCalculationResultAsync(AttendanceCalculationRequest attendanceCalculationRequest);
        Task<AttendanceCalculationResponse> GetAttendanceCalculationResultByIdAsync(int attendanceCalculationResultId);
        Task<IEnumerable<AttendanceCalculationResponse>> GetAllAttendanceCalculationResultsAsync();
        Task<AttendanceCalculationResponse> GetAttendanceCalculationResultByEmployeeIdAsync(int EmployeeId);
    }
}
