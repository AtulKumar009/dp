using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.DAL.db;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.AttendanceCalculation
{
    public class AttendanceCalculationResultRepository : BaseRepository, IAttendanceCalculationResultRepository
    {
        public async Task<int> CreateAttendanceCalculationResultAsync(AttendanceCalculationResult result)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                // Required fields
                parameters.Add("@EmployeeId", result.EmployeeId);
                parameters.Add("@CompanyId", result.CompanyId);
                parameters.Add("@StartDate", result.StartDate);
                parameters.Add("@EndDate", result.EndDate);
                parameters.Add("@TotalHoursWorked", result.TotalHoursWorked);
                parameters.Add("@TotalWorkedHoursAdjusted", result.TotalWorkedHoursAdjusted);
                parameters.Add("@TotalDeductionAmount", result.TotalDeductionAmount);
                parameters.Add("@TotalLateMinutes", result.TotalLateMinutes);
                parameters.Add("@TotalEarlyLeaveMinutes", result.TotalEarlyLeaveMinutes);
                parameters.Add("@TotalOTMinutes", result.TotalOTMinutes);
                parameters.Add("@IsHalfDay", result.IsHalfDay);
                parameters.Add("@IsAbsent", result.IsAbsent);
                parameters.Add("@ProcessedBy", result.ProcessedBy);
                parameters.Add("@ProcessedOn", result.ProcessedOn);

                // JSON fields
                parameters.Add("@Record", result.PerDayDetails != null ? JsonSerializer.Serialize(result.PerDayDetails) : null);
                parameters.Add("@PaymentAdjustments", result.PaymentAdjustments != null ? JsonSerializer.Serialize(result.PaymentAdjustments) : null);
                parameters.Add("@LeaveAdjustments", result.LeaveAdjustments != null ? JsonSerializer.Serialize(result.LeaveAdjustments) : null);

                string sql = @"
                    INSERT INTO AttendanceCalculationResults
                    (
                        EmployeeId,
                        CompanyId,
                        StartDate,
                        EndDate,
                        TotalHoursWorked,
                        TotalWorkedHoursAdjusted,
                        TotalDeductionAmount,
                        TotalLateMinutes,
                        TotalEarlyLeaveMinutes,
                        TotalOTMinutes,
                        IsHalfDay,
                        IsAbsent,
                        ProcessedBy,
                        ProcessedOn,
                        Record,
                        PaymentAdjustments,
                        LeaveAdjustments
                    )
                    VALUES
                    (
                        @EmployeeId,
                        @CompanyId,
                        @StartDate,
                        @EndDate,
                        @TotalHoursWorked,
                        @TotalWorkedHoursAdjusted,
                        @TotalDeductionAmount,
                        @TotalLateMinutes,
                        @TotalEarlyLeaveMinutes,
                        @TotalOTMinutes,
                        @IsHalfDay,
                        @IsAbsent,
                        @ProcessedBy,
                        @ProcessedOn,
                        @Record,
                        @PaymentAdjustments,
                        @LeaveAdjustments
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";

                return await conn.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateAttendanceCalculationResultAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<AttendanceCalculationResult?> GetAttendanceCalculationResultById(int id, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT *
                    FROM AttendanceCalculationResults
                    WHERE AttendanceCalculationResultID = @Id
                      AND CompanyId = @CompanyId
                ";

                var row = await conn.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = id, CompanyId = companyId });

                if (row == null) return null;

                return MapFromDynamic(row);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceCalculationResultById] ERROR: {ex.Message}");
                throw new Exception("Failed to fetch attendance calculation result", ex);
            }
        }

        public async Task<IEnumerable<AttendanceCalculationResult>> GetAllAttendanceCalculationResult(int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT *
                    FROM AttendanceCalculationResults
                    WHERE CompanyId = @CompanyId
                ";

                var rows = await conn.QueryAsync<dynamic>(sql, new { CompanyId = companyId });

                var results = new List<AttendanceCalculationResult>();

                foreach (var row in rows)
                {
                    results.Add(MapFromDynamic(row));
                }

                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllAttendanceCalculationResult] ERROR: {ex.Message}");
                throw new Exception("Failed to fetch all attendance calculation results", ex);
            }
        }

        // Helper: map Dapper dynamic row to AttendanceCalculationResult
        private AttendanceCalculationResult MapFromDynamic(dynamic row)
        {
            List<AttendanceCalculationPerDay> perDayDetails = new List<AttendanceCalculationPerDay>();
            if (row.Record != null)
            {
                try
                {
                    perDayDetails = JsonSerializer.Deserialize<List<AttendanceCalculationPerDay>>(row.Record) ?? new List<AttendanceCalculationPerDay>();
                }
                catch
                {
                    perDayDetails = new List<AttendanceCalculationPerDay>();
                }
            }

            return new AttendanceCalculationResult
            {
                AttendanceCalculationResultID = row.AttendanceCalculationResultID,
                EmployeeId = row.EmployeeId,
                CompanyId = row.CompanyId,
                StartDate = row.StartDate,
                EndDate = row.EndDate,
                TotalHoursWorked = row.TotalHoursWorked,
                TotalWorkedHoursAdjusted = row.TotalWorkedHoursAdjusted,
                TotalDeductionAmount = row.TotalDeductionAmount,
                TotalLateMinutes = row.TotalLateMinutes,
                TotalEarlyLeaveMinutes = row.TotalEarlyLeaveMinutes,
                TotalOTMinutes = row.TotalOTMinutes,
                IsHalfDay = row.IsHalfDay,
                IsAbsent = row.IsAbsent,
                ProcessedBy = row.ProcessedBy,
                ProcessedOn = row.ProcessedOn,
                PerDayDetails = perDayDetails,
                PaymentAdjustments = row.PaymentAdjustments != null ? JsonSerializer.Deserialize<List<PaymentAdjustment>>(row.PaymentAdjustments) ?? new List<PaymentAdjustment>() : new List<PaymentAdjustment>(),
                LeaveAdjustments = row.LeaveAdjustments != null ? JsonSerializer.Deserialize<List<LeaveAdjustment>>(row.LeaveAdjustments) ?? new List<LeaveAdjustment>() : new List<LeaveAdjustment>()
            };
        
    }

        public async Task<AttendanceCalculationResult> GetAttendanceCalculationResultByEmployeeIdId(int employeeId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                string sql = @"
                    SELECT *
                    FROM AttendanceCalculationResults
                    WHERE EmployeeId = @Id
                      AND CompanyId = @CompanyId
                ";

                var row = await conn.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = employeeId, CompanyId = companyId });

                if (row == null) return null;

                return MapFromDynamic(row);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAttendanceCalculationResultById] ERROR: {ex.Message}");
                throw new Exception("Failed to fetch attendance calculation result", ex);
            }
        }
    }
}
