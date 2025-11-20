using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.OT;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy.AttendancePolicy
{
    public interface IOTCalculationService
    {
        
        // Create OT calculation for an attendance record
        Task<OTCalculationResponse> CreateOTCalculationAsync(OTCalculationRequest dto);

        // Get OT (raw slab-based) for an attendance record
        Task<OTCalculationResponse?> GetRawOTByAttendanceAsync(int attendanceRecordId);

        // Get OT (adjusted as per policy) for an attendance record
        Task<OTCalculationResponse?> GetAdjustedOTByAttendanceAsync(int attendanceRecordId);

        // Get all OT calculations for a company
        Task<IEnumerable<OTCalculationResponse>> GetAllOTCalculationsAsync();

        Task <OTCalculationResponse> GetOTCalculationByAttendanceAsync(int attendanceRecordId);

        // Get OT for employee for a month (could be used in payroll)
        Task<IEnumerable<OTCalculationResponse>> GetOTByEmployeeAndMonthAsync(int employeeId, int month, int year);
        //Task<OTCalculationResponse?> GetRawOTByAttendanceAsync(int attendanceRecordId, int companyId);
    }
}
