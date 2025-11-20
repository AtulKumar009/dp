using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.AttendanceCalculation
{
    public class AttendanceRecordRepository : BaseRepository, IAttendanceRecordRepository
    {

        private readonly ILogger<AttendanceRecordRepository> _logger;

        public AttendanceRecordRepository(ILogger<AttendanceRecordRepository> logger)
        {
            _logger = logger;
        }
        public async Task<int> CreateAttendanceRecordAsync(AttendanceRecord createRecord)
        {
            try
            {
                if (createRecord == null)
                    throw new ArgumentNullException(nameof(createRecord), "createRecord is null!");

                using var connection = DbContextHelper.GetConnection();

                // DEBUG: log all values
                Console.WriteLine("[DEBUG] Creating AttendanceRecord with values:");
                Console.WriteLine($"EmployeeId: {createRecord.EmployeeId}");
                Console.WriteLine($"AttendanceId: {createRecord.AttendanceId}");
                Console.WriteLine($"AttendanceDate: {createRecord.AttendanceDate}");
                Console.WriteLine($"CompanyId: {createRecord.CompanyId}");
                Console.WriteLine($"DepartmentId: {createRecord.DepartmentId}");
                Console.WriteLine($"InTime: {createRecord.InTime}");
                Console.WriteLine($"OutTime: {createRecord.OutTime}");
                Console.WriteLine($"ShiftId: {createRecord.ShiftId}");
                Console.WriteLine($"TotalHoursWorked: {createRecord.TotalHoursWorked}");
                Console.WriteLine($"IsWeekend: {createRecord.IsWeekend}");
                Console.WriteLine($"IsHoliday: {createRecord.IsHoliday}");
                Console.WriteLine($"HolidayId: {createRecord.HolidayId}");
                Console.WriteLine($"LeaveTypeId: {createRecord.LeaveTypeId}");
                Console.WriteLine($"DeductionAmount: {createRecord.DeductionAmount}");
                Console.WriteLine($"IsDeductedHalfDay: {createRecord.IsDeductedHalfDay}");
                Console.WriteLine($"IsDeductedFullDay: {createRecord.IsDeductedFullDay}");
                Console.WriteLine($"Remarks: {createRecord.Remarks}");
                Console.WriteLine($"ProcessedOn: {createRecord.ProcessedOn}");
                Console.WriteLine($"ProcessedBy: {createRecord.ProcessedBy}");

                // Explicitly map parameters
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", createRecord.EmployeeId);
                parameters.Add("@AttendanceId", createRecord.AttendanceId);
                parameters.Add("@AttendanceDate", createRecord.AttendanceDate);
                parameters.Add("@CompanyId", createRecord.CompanyId);
                parameters.Add("@DepartmentId", createRecord.DepartmentId);
                parameters.Add("@InTime", createRecord.InTime);
                parameters.Add("@OutTime", createRecord.OutTime);
                parameters.Add("@ShiftId", createRecord.ShiftId);
                parameters.Add("@TotalHoursWorked", createRecord.TotalHoursWorked);
                parameters.Add("@IsWeekend", createRecord.IsWeekend);
                parameters.Add("@IsHoliday", createRecord.IsHoliday);
                parameters.Add("@InPunchType", createRecord.InPunchType ?? "");
                parameters.Add("@OutPunchType", createRecord.OutPunchType ?? "");
                parameters.Add("@HolidayId", createRecord.HolidayId);
                parameters.Add("@LeaveTypeId", createRecord.LeaveTypeId);
                parameters.Add("@DeductionAmount", createRecord.DeductionAmount);
                parameters.Add("@IsDeductedHalfDay", createRecord.IsDeductedHalfDay);
                parameters.Add("@IsDeductedFullDay", createRecord.IsDeductedFullDay);
                parameters.Add("@Remarks", createRecord.Remarks ?? "");
                parameters.Add("@ProcessedOn", createRecord.ProcessedOn);
                parameters.Add("@ProcessedBy", createRecord.ProcessedBy);

                string sql = @"
INSERT INTO AttendanceRecord (
    EmployeeId, AttendanceId, AttendanceDate, CompanyId, DepartmentId,
    InTime, OutTime, ShiftId, TotalHoursWorked, InPunchType, OutPunchType,
    IsWeekend, IsHoliday, HolidayId, LeaveTypeId,
    DeductionAmount, IsDeductedHalfDay, IsDeductedFullDay,
    Remarks, ProcessedOn, ProcessedBy
)
VALUES (
    @EmployeeId, @AttendanceId, @AttendanceDate, @CompanyId, @DepartmentId,
    @InTime, @OutTime, @ShiftId, @TotalHoursWorked, @InPunchType, @OutPunchType,
    @IsWeekend, @IsHoliday, @HolidayId, @LeaveTypeId,
    @DeductionAmount, @IsDeductedHalfDay, @IsDeductedFullDay,
    @Remarks, @ProcessedOn, @ProcessedBy
);
SELECT CAST(SCOPE_IDENTITY() as int);
";

                var recordId = await connection.ExecuteScalarAsync<int>(sql, parameters);

                Console.WriteLine($"[DEBUG] AttendanceRecord created with ID: {recordId}");
                return recordId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateAttendanceRecordAsync] ERROR: {ex}");
                throw;
            }
        }

        // =====================================================================
        // 1️⃣ SAVE LATE ENTRY (With CompanyId)
        // =====================================================================
        public async Task<int> SaveLateEntryAsync(EmployeeLateHistory entry)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
INSERT INTO EmployeeLateHistory (CompanyId, EmployeeId, LateDate, LateMinutes, CreatedOn)
VALUES (@CompanyId, @EmployeeId, @LateDate, @LateMinutes, GETDATE());

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                int id = await connection.ExecuteScalarAsync<int>(sql, new
                {
                    entry.CompanyId,
                    entry.EmployeeId,
                    entry.LateDate,
                    entry.LateMinutes
                });

                _logger.LogInformation(
                    "Late entry saved | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Date:{LateDate} | Minutes:{LateMinutes} | EntryId:{Id}",
                    entry.CompanyId, entry.EmployeeId, entry.LateDate, entry.LateMinutes, id
                );

                return id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ ERROR: SaveLateEntryAsync failed | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Date:{LateDate}",
                    entry.CompanyId, entry.EmployeeId, entry.LateDate
                );

                throw new Exception("Failed to save late entry. Check logs for details.");
            }
        }



        // =====================================================================
        // 2️⃣ GET LATE COUNT FOR EMPLOYEE IN A MONTH (SaaS Scoped)
        // =====================================================================
        public async Task<int> GetLateCountAsync(int companyId, int employeeId, int month, int year)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
SELECT COUNT(*) 
FROM EmployeeLateHistory
WHERE CompanyId = @CompanyId
  AND EmployeeId = @EmployeeId
  AND MONTH(LateDate) = @Month
  AND YEAR(LateDate) = @Year;
";

                int count = await connection.ExecuteScalarAsync<int>(sql, new
                {
                    CompanyId = companyId,
                    EmployeeId = employeeId,
                    Month = month,
                    Year = year
                });

                _logger.LogInformation(
                    "Late count fetched | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year} | Total:{Count}",
                    companyId, employeeId, month, year, count
                );

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ ERROR: GetLateCountAsync failed | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year}",
                    companyId, employeeId, month, year
                );

                throw new Exception("Failed to fetch late count. Check logs.");
            }
        }
        public async Task<(int lateCount, int earlyCount)> GetMonthlyLateEarlyCountAsync(int companyId, int employeeId, int month, int year)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
SELECT 
    ISNULL(SUM(CASE WHEN LateMinutes > 0 THEN 1 ELSE 0 END), 0) AS LateCount,
    ISNULL(SUM(CASE WHEN EarlyMinutes > 0 THEN 1 ELSE 0 END), 0) AS EarlyCount
FROM 
(
    SELECT LateMinutes, 0 AS EarlyMinutes FROM EmployeeLateHistory
    WHERE CompanyId = @CompanyId AND EmployeeId = @EmployeeId AND MONTH(LateDate) = @Month AND YEAR(LateDate) = @Year

    UNION ALL

    SELECT 0 AS LateMinutes, EarlyMinutes FROM EmployeeEarlyLeaveHistory
    WHERE CompanyId = @CompanyId AND EmployeeId = @EmployeeId AND MONTH(LeaveDate) = @Month AND YEAR(LeaveDate) = @Year
) AS Combined;
";

                var result = await connection.QuerySingleAsync<(int LateCount, int EarlyCount)>(sql, new
                {
                    CompanyId = companyId,
                    EmployeeId = employeeId,
                    Month = month,
                    Year = year
                });

                _logger.LogInformation(
                    "Fetched combined late/early count | Emp:{Emp} Month:{Month} Year:{Year} Late:{Late} Early:{Early}",
                    employeeId, month, year, result.LateCount, result.EarlyCount
                );

                return (result.LateCount, result.EarlyCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ ERROR: GetMonthlyLateEarlyCountAsync failed | Emp:{Emp} Month:{Month} Year:{Year}",
                    employeeId, month, year);
                throw new Exception("Failed to fetch combined late/early count. Check logs.");
            }
        }
        public async Task<int> SaveEarlyLeaveEntryAsync(EmployeeEarlyLeaveHistory entry)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // ✅ Ensure connection is open
                if (connection.State != System.Data.ConnectionState.Open)
                    await connection.OpenAsync();

                string sql = @"
INSERT INTO EmployeeEarlyLeaveHistory (CompanyId, EmployeeId, LeaveDate, EarlyMinutes, CreatedOn)
VALUES (@CompanyId, @EmployeeId, @LeaveDate, @EarlyMinutes, GETDATE());

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                // ✅ Log before insert
                _logger.LogInformation(
                    "Attempting to save early leave | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Date:{LeaveDate} | Minutes:{EarlyMinutes}",
                    entry.CompanyId, entry.EmployeeId, entry.LeaveDate, entry.EarlyMinutes
                );

                int id = await connection.ExecuteScalarAsync<int>(sql, new
                {
                    entry.CompanyId,
                    entry.EmployeeId,
                    entry.LeaveDate,
                    entry.EarlyMinutes
                });

                // ✅ Log after insert
                _logger.LogInformation(
                    "Early leave entry saved successfully | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Date:{LeaveDate} | Minutes:{EarlyMinutes} | EntryId:{Id}",
                    entry.CompanyId, entry.EmployeeId, entry.LeaveDate, entry.EarlyMinutes, id
                );

                return id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ ERROR: SaveEarlyLeaveEntryAsync failed | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Date:{LeaveDate}",
                    entry.CompanyId, entry.EmployeeId, entry.LeaveDate
                );

                throw; // Keep original exception for stack trace
            }
        }
        public async Task<int> GetEarlyLeaveCountAsync(int companyId, int employeeId, int month, int year)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
SELECT COUNT(*) 
FROM EmployeeEarlyLeaveHistory
WHERE CompanyId = @CompanyId
  AND EmployeeId = @EmployeeId
  AND MONTH(LeaveDate) = @Month
  AND YEAR(LeaveDate) = @Year;
";

                int count = await connection.ExecuteScalarAsync<int>(sql, new
                {
                    CompanyId = companyId,
                    EmployeeId = employeeId,
                    Month = month,
                    Year = year
                });

                _logger.LogInformation(
                    "Early leave count fetched | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year} | Total:{Count}",
                    companyId, employeeId, month, year, count
                );

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ ERROR: GetEarlyLeaveCountAsync failed | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year}",
                    companyId, employeeId, month, year
                );

                throw new Exception("Failed to fetch early leave count. Check logs.");
            }
        }
        public async Task<List<AttendanceRecord>> GetAllAttendanceRecordsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM AttendanceRecord 
                    WHERE CompanyId = @CompanyId
                    ORDER BY AttendanceDate DESC
                ";

                var result = await connection.QueryAsync<AttendanceRecord>(sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllAttendanceRecordsAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<AttendanceRecord> GetAttendanceRecordByIdAsync(int recordId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT * FROM AttendanceRecord 
                    WHERE AttendanceRecordId = @RecordId AND CompanyId = @CompanyId
                ";

                var result = await connection.QuerySingleOrDefaultAsync<AttendanceRecord>(
                    sql, new { RecordId = recordId, CompanyId = companyId });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAttendanceRecordByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdateAttendanceRecordAsync(AttendanceRecord updateRecord)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    UPDATE AttendanceRecord SET
                        EmployeeId = @EmployeeId,
                        AttendanceId = @AttendanceId,
                        AttendanceDate = @AttendanceDate,
                        DepartmentId = @DepartmentId,
                        InTime = @InTime,
                       InPunchType = @InPunchType,
                      OutPunchType = @OutPunchType,
                        OutTime = @OutTime,
                        TotalHoursWorked = @TotalHoursWorked,
                        IsWeekend = @IsWeekend,
                        IsHoliday = @IsHoliday,
                        HolidayId = @HolidayId,
                        LeaveTypeId = @LeaveTypeId,
                        Remarks = @Remarks,
                        ProcessedOn = @ProcessedOn,
                        ProcessedBy = @ProcessedBy
                    WHERE AttendanceRecordId = @AttendanceRecordId AND CompanyId = @CompanyId
                ";

                var affectedRows = await connection.ExecuteAsync(sql, updateRecord);
                return affectedRows;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateAttendanceRecordAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<List<AttendanceRecord>> GetAllAttendanceRecordsWithSegmentsAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT ar.*, ss.*
                    FROM AttendanceRecord ar
                    LEFT JOIN ShiftSegment ss ON ar.AttendanceRecordId = ss.AttendanceRecordId
                    WHERE ar.CompanyId = @CompanyId
                    ORDER BY ar.AttendanceDate DESC
                ";

                var attendanceDict = new Dictionary<int, AttendanceRecord>();

                var result = await connection.QueryAsync<AttendanceRecord, ShiftSegment, AttendanceRecord>(
                    sql,
                    (attendance, segment) =>
                    {
                        if (!attendanceDict.TryGetValue(attendance.AttendanceRecordId, out var attendanceEntry))
                        {
                            attendanceEntry = attendance;
                            attendanceEntry.ShiftSegments = new List<ShiftSegment>();
                            attendanceDict.Add(attendanceEntry.AttendanceRecordId, attendanceEntry);
                        }

                        if (segment != null)
                        {
                            attendanceEntry.ShiftSegments.Add(segment);
                        }

                        return attendanceEntry;
                    },
                    new { CompanyId = companyId },
                    splitOn: "ShiftSegmentId"
                );

                return attendanceDict.Values.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllAttendanceRecordsWithSegmentsAsync failed: {ex.Message}");
                throw;
            }
        }



        public async Task<List<AttendanceRecord>> GetAttendanceRecordsByEmployeeAndDateRangeAsync(
     int employeeId, DateTime startDate, DateTime endDate, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // normalize inside repo
                var normalizedStart = startDate.Date;
                var normalizedEnd = endDate.Date.AddDays(1).AddTicks(-1);

                string sql = @"
            SELECT * 
            FROM AttendanceRecord
            WHERE EmployeeId = @EmployeeId
              AND CompanyId = @CompanyId
              AND AttendanceDate BETWEEN @StartDate AND @EndDate
            ORDER BY AttendanceDate ASC;
        ";

                var result = await connection.QueryAsync<AttendanceRecord>(
                    sql,
                    new { EmployeeId = employeeId, CompanyId = companyId, StartDate = normalizedStart, EndDate = normalizedEnd });

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAttendanceRecordsByEmployeeAndDateRangeAsync failed: {ex.Message}");
                throw;
            }
        }
        public async Task<int> CreateAttendanceRecordsBulkAsync(List<AttendanceRecord> records)
        {
            if (records == null || !records.Any())
                throw new ArgumentNullException(nameof(records), "No records provided for bulk insert.");

            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
INSERT INTO AttendanceRecord (
    EmployeeId, AttendanceId, AttendanceDate, CompanyId, DepartmentId,
    InTime, OutTime, ShiftId, TotalHoursWorked, InPunchType, OutPunchType,
    IsWeekend, IsHoliday, HolidayId, LeaveTypeId,
    DeductionAmount, IsDeductedHalfDay, IsDeductedFullDay,
    Remarks, ProcessedOn, ProcessedBy
)
VALUES (
    @EmployeeId, @AttendanceId, @AttendanceDate, @CompanyId, @DepartmentId,
    @InTime, @OutTime, @ShiftId, @TotalHoursWorked, @InPunchType, @OutPunchType,
    @IsWeekend, @IsHoliday, @HolidayId, @LeaveTypeId,
    @DeductionAmount, @IsDeductedHalfDay, @IsDeductedFullDay,
    @Remarks, @ProcessedOn, @ProcessedBy
);
";

                // Dapper will loop over the list and insert all records
                var rowsInserted = await connection.ExecuteAsync(sql, records);
                return rowsInserted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERROR: Bulk insert failed for {Count} records", records.Count);
                throw;
            }
        }
        public async Task<List<AttendanceRecord>> GetAttendanceRecordsByEmployeeAndDateRangeWithSegmentsAsync(
     int employeeId, DateTime startDate, DateTime endDate, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // Normalize dates to cover full day range
                var normalizedStart = startDate.Date;
                var normalizedEnd = endDate.Date.AddDays(1).AddTicks(-1);

                string sql = @"
            SELECT ar.*, ss.*
            FROM AttendanceRecord ar
            LEFT JOIN ShiftSegment ss ON ar.AttendanceRecordId = ss.AttendanceRecordId
            WHERE ar.EmployeeId = @EmployeeId
              AND ar.CompanyId = @CompanyId
              AND ar.AttendanceDate BETWEEN @StartDate AND @EndDate
            ORDER BY ar.AttendanceDate ASC, ss.ShiftSegmentId ASC;
        ";

                var attendanceDict = new Dictionary<int, AttendanceRecord>();

                var result = await connection.QueryAsync<AttendanceRecord, ShiftSegment, AttendanceRecord>(
       sql,
       (attendance, segment) =>
       {
           if (!attendanceDict.TryGetValue(attendance.AttendanceRecordId, out var attendanceEntry))
           {
               attendanceEntry = attendance;
               attendanceEntry.ShiftSegments = new List<ShiftSegment>();
               attendanceDict.Add(attendanceEntry.AttendanceRecordId, attendanceEntry);
           }

           if (segment != null)
           {
               attendanceEntry.ShiftSegments.Add(segment);
           }

           return attendanceEntry;
       },
       new { EmployeeId = employeeId, CompanyId = companyId, StartDate = normalizedStart, EndDate = normalizedEnd },
       splitOn: "ShiftSegmentId"
   );

                return attendanceDict.Values.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAttendanceRecordsByEmployeeAndDateRangeWithSegmentsAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<List<AttendanceRecord>> GetAttendanceRecordsForEmployeeMonthWithSegmentsAsync(
    int employeeId, int month, int year, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // calculate start and end of the month for better performance (sargable query)
                var startOfMonth = new DateTime(year, month, 1);
                var startOfNextMonth = startOfMonth.AddMonths(1);

                string sql = @"
            SELECT ar.*, ss.*
            FROM AttendanceRecord ar
            LEFT JOIN ShiftSegment ss ON ar.AttendanceRecordId = ss.AttendanceRecordId
            WHERE ar.EmployeeId = @EmployeeId
              AND ar.CompanyId = @CompanyId
              AND ar.AttendanceDate >= @StartOfMonth
              AND ar.AttendanceDate < @StartOfNextMonth
            ORDER BY ar.AttendanceDate ASC, ss.ShiftSegmentId ASC;
        ";

                var attendanceDict = new Dictionary<int, AttendanceRecord>();

                var result = await connection.QueryAsync<AttendanceRecord, ShiftSegment, AttendanceRecord>(
                    sql,
                    (attendance, segment) =>
                    {
                        if (!attendanceDict.TryGetValue(attendance.AttendanceRecordId, out var attendanceEntry))
                        {
                            attendanceEntry = attendance;
                            attendanceEntry.ShiftSegments = new List<ShiftSegment>();
                            attendanceDict.Add(attendanceEntry.AttendanceRecordId, attendanceEntry);
                        }

                        if (segment != null)
                        {
                            attendanceEntry.ShiftSegments.Add(segment);
                        }

                        return attendanceEntry;
                    },
                    new { EmployeeId = employeeId, CompanyId = companyId, StartOfMonth = startOfMonth, StartOfNextMonth = startOfNextMonth },
                    splitOn: "ShiftSegmentId"
                );

                return attendanceDict.Values.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERROR: GetAttendanceRecordsForEmployeeMonthWithSegmentsAsync failed | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year}", employeeId, month, year);
                throw;
            }
        }
        public async Task<double> GetTotalHoursWorkedForEmployeeMonthAsync(int companyId, int employeeId, int month, int year)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // calculate start and end of the month
                var startOfMonth = new DateTime(year, month, 1);
                var startOfNextMonth = startOfMonth.AddMonths(1);

                string sql = @"
SELECT ISNULL(SUM(TotalHoursWorked), 0) 
FROM AttendanceRecord
WHERE CompanyId = @CompanyId
  AND EmployeeId = @EmployeeId
  AND AttendanceDate >= @StartOfMonth
  AND AttendanceDate < @StartOfNextMonth;
";

                double totalHours = await connection.ExecuteScalarAsync<double>(sql, new
                {
                    CompanyId = companyId,
                    EmployeeId = employeeId,
                    StartOfMonth = startOfMonth,
                    StartOfNextMonth = startOfNextMonth
                });

                _logger.LogInformation(
                    "Total hours worked fetched | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year} | TotalHours:{TotalHours}",
                    companyId, employeeId, month, year, totalHours
                );

                return totalHours;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ ERROR: GetTotalHoursWorkedForEmployeeMonthAsync failed | CompanyId:{CompanyId} | EmployeeId:{EmployeeId} | Month:{Month} | Year:{Year}",
                    companyId, employeeId, month, year);
                throw new Exception("Failed to fetch total hours worked. Check logs.");
            }
        }

    }
}