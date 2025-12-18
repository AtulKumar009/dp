using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Attendance
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly string _connectionString;

        public AttendanceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<int> GetPunchCountByEmployeeIdAndDateAsync(int employeeId, DateTime date, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = @"
            SELECT COUNT(*) 
            FROM EmployeeAttendance
            WHERE EmployeeId = @EmployeeId 
              AND CAST(AttendanceDate AS DATE) = @Date
              AND CompanyId = @CompanyId";

                var count = await conn.ExecuteScalarAsync<int>(query, new
                {
                    EmployeeId = employeeId,
                    Date = date.Date,
                    CompanyId = companyId
                });
                return count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetPunchCountByEmployeeIdAndDateAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<List<EmployeeAttendance>> GetAllAttendecneByEmployeeId(int employeeId, int companyId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = @"

                SELECT * FROM EmployeeAttendance WHERE  EmployeeId =@EmployeeId AND CompanyId = @CompanyId

                ";
                var result = await connection.QueryAsync<EmployeeAttendance>(sql, new { EmployeeId = employeeId, CompanyId = companyId });
                return (List<EmployeeAttendance>)result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllAttendecneByEmployeeId] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<int> SaveMonthlyAttendanceSummaryAsync(MonthlyAttendanceSummary model, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);

                var query = @"
            INSERT INTO MonthlyAttendanceSummary
            (
                EmployeeId,
                CompanyId,
                TotalMonthDays,
                PresentDays,
                LeaveDays,
                AbsentDays,
                OTHours,
                Month,
                Year,
                CreatedAt,
                CreatedBy,
                UpdatedAt,
                UpdatedBy
            )
            VALUES
            (
                @EmployeeId,
                @CompanyId,
                @TotalMonthDays,
                @PresentDays,
                @LeaveDays,
                @AbsentDays,
                @OTHours,
                @Month,
                @Year,
                @CreatedAt,
                @CreatedBy,
                @UpdatedAt,
                @UpdatedBy
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

                var id = await conn.QuerySingleAsync<int>(query, new
                {
                    model.EmployeeId,
                    CompanyId = companyId,
                    model.TotalMonthDays,
                    model.PresentDays,
                    model.LeaveDays,
                    model.AbsentDays,
                    model.OTHours,
                    model.Month,      // NEW
                    model.Year,       // NEW
                    model.CreatedAt,
                    model.CreatedBy,
                    model.UpdatedAt,
                    model.UpdatedBy
                });

                return id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SaveMonthlyAttendanceSummaryAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<int> UpdateMonthlyAttendanceSummaryAsync(MonthlyAttendanceSummary model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);

                var query = @"
            UPDATE MonthlyAttendanceSummary
            SET 
                TotalMonthDays = @TotalMonthDays,
                PresentDays = @PresentDays,
                LeaveDays = @LeaveDays,
                AbsentDays = @AbsentDays,
                OTHours = @OTHours,
                UpdatedAt = @UpdatedAt,
                UpdatedBy = @UpdatedBy
            WHERE EmployeeId = @EmployeeId
              AND CompanyId = @CompanyId
              AND Month = @Month
              AND Year = @Year;
        ";

                var rowsAffected = await conn.ExecuteAsync(query, new
                {
                    model.EmployeeId,
                    model.CompanyId,
                    model.Month,    // NEW
                    model.Year,     // NEW
                    model.TotalMonthDays,
                    model.PresentDays,
                    model.LeaveDays,
                    model.AbsentDays,
                    model.OTHours,
                    model.UpdatedAt,
                    model.UpdatedBy
                });

                return rowsAffected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateMonthlyAttendanceSummaryAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<List<MonthlyAttendanceSummary>> GetAllMonthlyAttendanceSummariesAsync(int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);

                var query = @"
           SELECT 
    EmployeeId,
    CompanyId,
    TotalMonthDays,
    PresentDays,
    LeaveDays,
    AbsentDays,
    OTHours,
    Month,
    Year,
    CreatedAt,
    CreatedBy,
    UpdatedAt,
    UpdatedBy
FROM MonthlyAttendanceSummary
WHERE CompanyId = @CompanyId
ORDER BY EmployeeId;
        ";

                var list = await conn.QueryAsync<MonthlyAttendanceSummary>(query, new
                {
                    CompanyId = companyId
                });

                return list.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllMonthlyAttendanceSummariesAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreateAttendanceAsync(EmployeeAttendance attendance)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = @"
            INSERT INTO EmployeeAttendance 
            (EmployeeId, AttendanceDate, InTime, OutTime, TotalHours, Status, WorkType, ShiftId, 
             CreatedAt, Latitude, Longitude, CompanyId, PunchType, DeviceId, VerificationMode, IsManual)
            VALUES
            (@EmployeeId, @AttendanceDate, @InTime, @OutTime, @TotalHours, @Status, @WorkType, @ShiftId, 
             @CreatedAt, @Latitude, @Longitude, @CompanyId, @PunchType, @DeviceId, @VerificationMode, @IsManual);
            SELECT CAST(SCOPE_IDENTITY() as int);";

                var attendanceId = await conn.QuerySingleAsync<int>(query, attendance);
                return attendanceId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateAttendanceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmployeeAttendance>> GetAllAttendancesAsync(int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = "SELECT * FROM EmployeeAttendance WHERE CompanyId = @CompanyId ORDER BY AttendanceDate DESC";
                var result = await conn.QueryAsync<EmployeeAttendance>(query, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllAttendancesAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeAttendance?> GetAttendanceByIdAsync(int attendanceId, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = "SELECT * FROM EmployeeAttendance WHERE AttendanceId = @AttendanceId AND CompanyId = @CompanyId";
                return await conn.QueryFirstOrDefaultAsync<EmployeeAttendance>(query, new { AttendanceId = attendanceId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAttendanceAsync(EmployeeAttendance attendance)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = @"
        UPDATE EmployeeAttendance
        SET EmployeeId = @EmployeeId,
            AttendanceDate = @AttendanceDate,
            InTime = @InTime,
            OutTime = @OutTime,
            TotalHours = @TotalHours,
            Status = @Status,
            WorkType = @WorkType,
            ShiftId = @ShiftId,
            Latitude = @Latitude,
            Longitude = @Longitude,
            PunchType = @PunchType,
            UpdatedAt = @UpdatedAt
        WHERE AttendanceId = @AttendanceId AND CompanyId = @CompanyId";

                var rowsAffected = await conn.ExecuteAsync(query, new
                {
                    attendance.AttendanceId,
                    attendance.EmployeeId,
                    attendance.AttendanceDate,
                    attendance.InTime,
                    attendance.OutTime,
                    attendance.TotalHours,
                    attendance.Status,
                    attendance.WorkType,
                    attendance.ShiftId,
                    attendance.Latitude,
                    attendance.Longitude,
                    attendance.PunchType,
                    UpdatedAt = DateTime.UtcNow,
                    attendance.CompanyId
                });

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateAttendanceAsync] ERROR: {ex.Message}");
                throw;
            }
        }
        public async Task<List<EmployeeAttendance>> GetAttendancesByEmployeeIdAndDateAsync(int employeeId, DateTime dateTime, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);

                // Assuming you want all attendance records for that employee on that date
                var query = @"
            SELECT *
            FROM EmployeeAttendance
            WHERE EmployeeId = @EmployeeId
              AND CAST(AttendanceDate AS DATE) = @AttendanceDate
              AND CompanyId = @CompanyId
            ORDER BY InTime
        ";

                var result = await conn.QueryAsync<EmployeeAttendance>(query, new
                {
                    EmployeeId = employeeId,
                    AttendanceDate = dateTime.Date, // ensure date only
                    CompanyId = companyId
                });

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendancesByEmployeeIdAndDateAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAttendanceAsync(int attendanceId, int companyId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                var query = "DELETE FROM EmployeeAttendance WHERE AttendanceId = @AttendanceId AND CompanyId = @CompanyId";
                var rowsAffected = await conn.ExecuteAsync(query, new { AttendanceId = attendanceId, CompanyId = companyId });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteAttendanceAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmployeeAttendance>> GetAllAttendancesByCompanyAsync(int companyId)
        {
            using var conn = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM EmployeeAttendance WHERE CompanyId = @CompanyId ORDER BY AttendanceDate DESC";
            var result = await conn.QueryAsync<EmployeeAttendance>(sql, new { CompanyId = companyId });
            return result.ToList();
        }
    }
}
