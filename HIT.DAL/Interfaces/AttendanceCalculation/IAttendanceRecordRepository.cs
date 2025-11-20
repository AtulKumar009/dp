using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.AttendanceCalculation
{
    public interface IAttendanceRecordRepository
    {

        Task<int> CreateAttendanceRecordAsync(AttendanceRecord createRecord);
        Task<List<AttendanceRecord>> GetAllAttendanceRecordsAsync(int companyId);
        Task<AttendanceRecord> GetAttendanceRecordByIdAsync(int recordId, int companyId);
        Task<int> UpdateAttendanceRecordAsync(AttendanceRecord updateRecord);
        Task<List<AttendanceRecord>> GetAllAttendanceRecordsWithSegmentsAsync(int companyId);
        Task<List<AttendanceRecord>> GetAttendanceRecordsByEmployeeAndDateRangeAsync(
            int employeeId, DateTime startDate, DateTime endDate, int companyId);

        Task<List<AttendanceRecord>> GetAttendanceRecordsByEmployeeAndDateRangeWithSegmentsAsync(
    int employeeId, DateTime startDate, DateTime endDate, int companyId);

        Task<int> SaveLateEntryAsync(EmployeeLateHistory entry);
        Task<int> GetLateCountAsync(int companyId, int employeeId, int month, int year);
        Task<int> GetEarlyLeaveCountAsync(int companyId, int employeeId, int month, int year);
        Task<int> SaveEarlyLeaveEntryAsync(EmployeeEarlyLeaveHistory entry);
        Task<(int lateCount, int earlyCount)> GetMonthlyLateEarlyCountAsync(int companyId, int employeeId, int month, int year);

        Task<int> CreateAttendanceRecordsBulkAsync(List<AttendanceRecord> records);
        Task<List<AttendanceRecord>> GetAttendanceRecordsForEmployeeMonthWithSegmentsAsync(
   int employeeId, int month, int year, int companyId);
        Task<double> GetTotalHoursWorkedForEmployeeMonthAsync(int companyId, int employeeId, int month, int year);
    }
}
