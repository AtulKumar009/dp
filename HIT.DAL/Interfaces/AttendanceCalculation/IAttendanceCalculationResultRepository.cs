using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.AttendanceCalculation
{
    public interface IAttendanceCalculationResultRepository
    {
        Task<int> CreateAttendanceCalculationResultAsync(AttendanceCalculationResult attendanceCalculationResult);

        Task<AttendanceCalculationResult> GetAttendanceCalculationResultById(int attendanceCalculationResultID, int companyId);
        Task<AttendanceCalculationResult> GetAttendanceCalculationResultByEmployeeIdId(int employeeId, int companyId);

        Task<IEnumerable<AttendanceCalculationResult>> GetAllAttendanceCalculationResult(int companyId);
    }
}
