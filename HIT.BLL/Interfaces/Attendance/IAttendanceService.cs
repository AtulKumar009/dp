using HIT.Common.DTOs.Attendance;
using HIT.DAL.Models.Attendance;
using System.Collections.Generic;
using System.Threading.Tasks;
using static HIT.BLL.Services.Attendance.AttendanceService;

namespace HIT.BLL.Interfaces.Attendance
{
    public interface IAttendanceService
    {
        Task<AttendanceResponse> CreateAttendanceAsync(
             CreateAttendanceRequest request,
             double? latitude,
             double? longitude,
             double? accuracyMeters = null,
             string? source = null,
             string? address = null,
             string? city = null,
             string? state = null,
             string? country = null,
             string? postalCode = null,
             string? locationType = null,
             string? deviceInfo = null,
             string? ipAddress = null,
             DateTime? capturedAt = null,
             string? remarks = null);
        Task<bool> UpdateAttendanceAsync(UpdateAttendanceRequest request, double? latitude, double? longitude);
        Task<bool> DeleteAttendanceAsync(int attendanceId);
        Task<AttendanceResponse?> GetAttendanceByIdAsync(int attendanceId);
        Task<IEnumerable<AttendanceResponse>> GetAllAttendancesAsync();
        Task<IEnumerable<AttendanceResponse>> GetAttendancesByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<AttendanceResponse>> GetAttendancesByEmployeeIdAndDateAsync(int employeeId , DateTime dateTime);
        
        Task<int> GetPunchCountByEmployeeIdAndDateAsync(int employeeId, DateTime date);
        Task<byte[]> ExportAttendanceToExcelAsync();
        Task<int> ImportAttendanceFromExcelAsync(Stream fileStream);
        Task<MonthlyAttendanceSummaryResponse> SaveMonthlySummaryAsync(MonthlyAttendanceSummaryRequest request);
        Task<byte[]> ExportMonthlySummaryToExcelAsync();
         Task<MonthlySummaryImportResult> ImportMonthlySummaryFromExcelAsync(Stream fileStream);
        Task<List<MonthlyAttendanceSummary>> GetAllMonthlyAttendanceSummariesAsync();

    }
}
