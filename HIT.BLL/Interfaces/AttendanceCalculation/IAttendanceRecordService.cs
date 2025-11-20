using HIT.Common.DTOs.AttendanceCalculation;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.AttendanceCalculation
{
    public interface IAttendanceRecordService
    {
       Task<AttendanceRecordResponse> CreateAttendanceRecordAsync(AttendanceRecordRequest request);
        // Task<List<AttendanceRecordResponse>> GetAllAttendanceRecordsAsync();
        //  Task<List<AttendanceRecordResponse?>> GetAttendanceRecordsByIdAsync(int AttendanceRecordId);
        Task<AttendanceRecordResponse> GetAttendanceRecordByIdAsync(int attendanceRecordId);
        Task<List<AttendanceRecordResponse>> GetAllAttendanceRecordsAsync();
        Task<List<AttendanceRecordResponse>> GenerateAttendanceForDateAsync(DateTime date);
        Task<(List<AttendanceRecordResponse> Records, string Message)> GenerateMonthlyAttendanceAsync(MonthlyAttendanceRecordRequest request);
        Task<List<AttendanceRecordResponse>> GetAttendanceRecordsForEmployeeMonthAsync(int employeeId, int month, int year);




    }
}
