using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.Compliance;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.AttendancePolicy
{
    
  
    public class OTCalculationRepository : BaseRepository, IOTCalculationRepository
    {
        private ILogger<OTCalculationRepository> logger;

        public OTCalculationRepository(ILogger<OTCalculationRepository> logger)
        {
            this.logger = logger;
        }
        public async Task<bool> UpdateOTCalculationAsync(OTCalculation model)
        {
            var _connection = DbContextHelper.GetConnection();
            var sql = @"UPDATE OTCalculation SET
                OTMinutes = @OTMinutes,
                OTAmount = @OTAmount,
                AdjustedOTMinutes = @AdjustedOTMinutes,
                AdjustedOTAmount = @AdjustedOTAmount,
                MaxOTHours = @MaxOTHours,
                MaxOTAmount = @MaxOTAmount,
                OverflowHours = @OverflowHours,
                OverflowAmount = @OverflowAmount,
                OTRateSlabId = @OTRateSlabId,
                OTRatePerHour = @OTRatePerHour,
                OTMultiplier = @OTMultiplier,
                OTRateType = @OTRateType,
                Notes = @Notes,
                UpdatedBy = @UpdatedBy,
                UpdatedOn = @UpdatedOn
                WHERE OTCalculationId = @OTCalculationId AND CompanyId = @CompanyId";

            return await _connection.ExecuteAsync(sql, model) > 0;
        }
        public async Task<OTCalculation?> GetOTByEmployeeAndDateAsync(int employeeId, DateTime date, int attendanceRecordId, int companyId)
        {
            var _connection = DbContextHelper.GetConnection();
            var sql = @"SELECT * FROM OTCalculation
                WHERE EmployeeId = @EmployeeId
                AND CAST(AttendanceDate AS DATE) = CAST(@AttendanceDate AS DATE)
                AND AttendanceRecordId = @AttendanceRecordId
                AND CompanyId = @CompanyId";

            return await _connection.QueryFirstOrDefaultAsync<OTCalculation>(sql,
                new { EmployeeId = employeeId, AttendanceDate = date, AttendanceRecordId = attendanceRecordId, CompanyId = companyId });
        }
        public async Task<OTCalculation?> GetByAttendanceRecordIdAsync(int attendanceRecordId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();

            var sql = @"SELECT * FROM OTCalculation 
                WHERE AttendanceRecordId = @AttendanceRecordId 
                AND CompanyId = @CompanyId";

            return await conn.QueryFirstOrDefaultAsync<OTCalculation>(sql,
                new { AttendanceRecordId = attendanceRecordId, CompanyId = companyId });
        }
        public async Task<int> CreateOTCalculationRepositoryAsync(OTCalculation model)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                // 🎯 Core Linkages
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@AttendanceRecordId", model.AttendanceRecordId);
                parameters.Add("@ShiftId", model.ShiftId);
                parameters.Add("@PolicyId", model.PolicyId);
                parameters.Add("@OTRateSlabId", model.OTRateSlabId);
                parameters.Add("@AttendanceDate", model.AttendanceDate);

                // 🕒 OT Core Data
                parameters.Add("@OTMinutes", model.OTMinutes);
                parameters.Add("@OTAmount", model.OTAmount);
                parameters.Add("@OTRatePerHour", model.OTRatePerHour);
                parameters.Add("@OTMultiplier", model.OTMultiplier);

                // ⚡ Adjusted OT
                parameters.Add("@AdjustedOTMinutes", model.AdjustedOTMinutes);
                parameters.Add("@AdjustedOTAmount", model.AdjustedOTAmount);
                parameters.Add("@AdjustmentApplied", model.AdjustmentApplied);

                // 🧾 OT Slab Info
                parameters.Add("@MaxOTHours", model.MaxOTHours);
                parameters.Add("@MaxOTAmount", model.MaxOTAmount);
                parameters.Add("@OTRateType", model.OTRateType);
                parameters.Add("@Notes", model.Notes);

                // 🧮 Overflow / Extra OT
                parameters.Add("@OverflowHandlingType", model.OverflowHandlingType);
                parameters.Add("@OverflowPolicyId", model.OverflowPolicyId);
                parameters.Add("@OverflowFormula", model.OverflowFormula);
                parameters.Add("@IncludeOverflowInPayroll", model.IncludeOverflowInPayroll);
                parameters.Add("@OverflowHours", model.OverflowHours);
                parameters.Add("@OverflowAmount", model.OverflowAmount);
                parameters.Add("@PaymentAdjustmentId", model.PaymentAdjustmentId);

                // ⚙️ Compliance Flags
                parameters.Add("@IsHolidayOT", model.IsHolidayOT);
                parameters.Add("@IsWeekendOT", model.IsWeekendOT);
                parameters.Add("@IsApproved", model.IsApproved);

                // 📅 Payroll Processing
                parameters.Add("@IsProcessedToSalary", model.IsProcessedToSalary);
                parameters.Add("@SalaryProcessId", model.SalaryProcessId);
                parameters.Add("@SalaryPeriod", model.AdditionalMetadataJson ?? "");
                parameters.Add("@CompanyId", model.CompanyId);

                // 🕵️ Audit Trail
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@CreatedOn", model.CreatedOn);

                const string sql = @"
INSERT INTO OTCalculation
(
    EmployeeId, AttendanceRecordId, ShiftId, PolicyId, OTRateSlabId, AttendanceDate,
    OTMinutes, OTAmount, OTRatePerHour, OTMultiplier,
    AdjustedOTMinutes, AdjustedOTAmount, AdjustmentApplied,
    MaxOTHours, MaxOTAmount, OTRateType, Notes,
    OverflowHandlingType, OverflowPolicyId, OverflowFormula, IncludeOverflowInPayroll,
    OverflowHours, OverflowAmount, PaymentAdjustmentId,
    IsHolidayOT, IsWeekendOT, IsApproved, IsProcessedToSalary, SalaryProcessId, SalaryPeriod,
    CompanyId, CreatedBy, CreatedOn
)
VALUES
(
    @EmployeeId, @AttendanceRecordId, @ShiftId, @PolicyId, @OTRateSlabId, @AttendanceDate,
    @OTMinutes, @OTAmount, @OTRatePerHour, @OTMultiplier,
    @AdjustedOTMinutes, @AdjustedOTAmount, @AdjustmentApplied,
    @MaxOTHours, @MaxOTAmount, @OTRateType, @Notes,
    @OverflowHandlingType, @OverflowPolicyId, @OverflowFormula, @IncludeOverflowInPayroll,
    @OverflowHours, @OverflowAmount, @PaymentAdjustmentId,
    @IsHolidayOT, @IsWeekendOT, @IsApproved, @IsProcessedToSalary, @SalaryProcessId, @SalaryPeriod,
    @CompanyId, @CreatedBy, @CreatedOn
);
SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                return await conn.QuerySingleAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("[CreateOTCalculationRepositoryAsync] Failed to insert OTCalculation record.", ex);
            }
        }



        public async Task<OTCalculation?> GetOTCalculationByIdAsync(int otCalculationId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            const string sql = @"
SELECT *
FROM OTCalculation
WHERE OTCalculationId = @OTCalculationId AND CompanyId = @CompanyId;";
            return await conn.QueryFirstOrDefaultAsync<OTCalculation>(sql, new { OTCalculationId = otCalculationId, CompanyId = companyId });
        }

        public async Task<OTCalculation?> GetOTCalculationByAttendanceIdAsync(int attendanceRecordId, int companyId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();

                const string sql = @"
SELECT ot.*,
       slab.OTRateSlabId,
       slab.ComplianceId,
       slab.FromHours,
       slab.ToHours,
       slab.RatePerHour,
       slab.RateType,
       slab.MultiplierValue,
       slab.GraceMinutesBeforeOT,
       slab.EffectiveFrom,
       slab.EffectiveTo,
       slab.SpecialAllowancePolicyId,
       slab.BonusPolicyId,
       slab.CalculationFormula,
       slab.AdditionalMetadataJson,
       slab.MaxOTHours,
       slab.OverflowHandlingType,
       slab.OverflowPolicyId,
       slab.OverflowFormula,
       slab.IncludeOverflowInPayroll,
       slab.IsEnabled,
       slab.IsDeleted,
       slab.Notes,
       slab.CreatedBy,
       slab.CreatedDate,
       slab.UpdatedBy,
       slab.UpdatedDate
FROM OTCalculation ot
LEFT JOIN OTRateSlabMaster slab ON ot.OTRateSlabId = slab.OTRateSlabId
WHERE ot.AttendanceRecordId = @AttendanceRecordId
  AND ot.CompanyId = @CompanyId;";

                var result = await conn.QueryAsync<OTCalculation, OTRateSlabMaster, OTCalculation>(
                    sql,
                    (ot, slab) =>
                    {
                        if (slab != null)
                        {
                            // --- Map OT slab values into OTCalculation ---
                            ot.OTRatePerHour = slab.RatePerHour;
                            ot.OTMultiplier = slab.MultiplierValue ?? 1;
                            ot.MaxOTHours = slab.MaxOTHours;
                            ot.OTRateType = slab.RateType;
                            ot.OverflowHandlingType = slab.OverflowHandlingType;
                            ot.OverflowPolicyId = slab.OverflowPolicyId;
                            ot.OverflowFormula = slab.OverflowFormula;
                            ot.IncludeOverflowInPayroll = slab.IncludeOverflowInPayroll;
                            ot.Notes = slab.Notes;

                            // --- Map slab metadata separately ---
                            ot.SlabEffectiveFrom = slab.EffectiveFrom;
                            ot.SlabEffectiveTo = slab.EffectiveTo;
                            ot.SlabCalculationFormula = slab.CalculationFormula;
                            ot.SlabGraceMinutesBeforeOT = slab.GraceMinutesBeforeOT;
                            ot.SlabSpecialAllowancePolicyId = slab.SpecialAllowancePolicyId;
                            ot.SlabBonusPolicyId = slab.BonusPolicyId;
                            ot.SlabComplianceId = slab.ComplianceId;
                            ot.SlabIsEnabled = slab.IsEnabled;
                            ot.SlabIsDeleted = slab.IsDeleted;
                            ot.SlabCreatedBy = slab.CreatedBy;
                            ot.SlabCreatedDate = slab.CreatedDate;
                            ot.SlabUpdatedBy = slab.UpdatedBy;
                            ot.SlabUpdatedDate = slab.UpdatedDate;

                            // --- Map slab hours (from/to) ---
                            ot.SlabFromHours = slab.FromHours;
                            ot.SlabToHours = slab.ToHours;

                            // --- Include additional metadata if needed ---
                            ot.AdditionalMetadataJson = slab.AdditionalMetadataJson;
                        }
                        return ot;
                    },
                    new { AttendanceRecordId = attendanceRecordId, CompanyId = companyId },
                    splitOn: "OTRateSlabId"  // ← make sure this matches the first column of the slab object
                );

                return result.FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetOTCalculationByAttendanceIdAsync failed: " + ex);
                throw;
            }
        }



        public async Task<IEnumerable<OTCalculation>> GetAllOTCalculationsByCompanyAsync(int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            const string sql = @"
SELECT *
FROM OTCalculation
WHERE CompanyId = @CompanyId
ORDER BY CreatedOn DESC;";
            return await conn.QueryAsync<OTCalculation>(sql, new { CompanyId = companyId });
        }

        // Already implemented, can reuse for interface
        public async Task<List<OTCalculation>> GetAllOTCalculationsAsync(int companyId)
        {
            var records = await GetAllOTCalculationsByCompanyAsync(companyId);
            return records.ToList();
        }

        public async Task<IEnumerable<OTCalculation>> GetOTCalculationsByEmployeeAndMonthAsync(int employeeId, int month, int year)
        {
            using var conn = DbContextHelper.GetConnection();
            const string sql = @"
SELECT *
FROM OTCalculation
WHERE EmployeeId = @EmployeeId
  AND DATEPART(MONTH, AttendanceDate) = @Month
  AND DATEPART(YEAR, AttendanceDate) = @Year
ORDER BY AttendanceDate ASC;";

            return await conn.QueryAsync<OTCalculation>(sql, new { EmployeeId = employeeId, Month = month, Year = year });
        }

        public async Task<IEnumerable<OTCalculation>> GetOTCalculationsByEmployeeAndMonthAsync(int employeeId, int month, int year, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();
            const string sql = @"
        SELECT *
        FROM OTCalculation
        WHERE EmployeeId = @EmployeeId
          AND DATEPART(MONTH, AttendanceDate) = @Month
          AND DATEPART(YEAR, AttendanceDate) = @Year
          AND CompanyId = @CompanyId
        ORDER BY AttendanceDate ASC;";

            return await conn.QueryAsync<OTCalculation>(sql, new
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year,
                CompanyId = companyId
            });
        }
    }
}
