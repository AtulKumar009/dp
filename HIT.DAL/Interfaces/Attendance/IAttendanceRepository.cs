using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models.Attendance;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IAttendanceRepository
    {
        Task<int> CreateAttendanceAsync(EmployeeAttendance attendance);
        Task<List<EmployeeAttendance>> GetAllAttendancesAsync(int companyId);
        Task<EmployeeAttendance?> GetAttendanceByIdAsync(int attendanceId, int companyId);
        Task<bool> UpdateAttendanceAsync(EmployeeAttendance attendance);
        Task<bool> DeleteAttendanceAsync(int attendanceId, int companyId);
        Task<List<EmployeeAttendance>>GetAllAttendecneByEmployeeId(int employeeId , int companyId);
        Task<List<EmployeeAttendance>> GetAttendancesByEmployeeIdAndDateAsync(int employeeId, DateTime dateTime, int companyId);
        Task<int> GetPunchCountByEmployeeIdAndDateAsync(int employeeId, DateTime date, int companyId);
        Task<List<EmployeeAttendance>> GetAllAttendancesByCompanyAsync(int companyId);
        Task<int> SaveMonthlyAttendanceSummaryAsync(MonthlyAttendanceSummary model, int companyId);
        Task<List<MonthlyAttendanceSummary>> GetAllMonthlyAttendanceSummariesAsync(int companyId);
        Task<int> UpdateMonthlyAttendanceSummaryAsync(MonthlyAttendanceSummary model);


    }
}

