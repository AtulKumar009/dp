using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.DAL.db;
using HIT.DAL.Interfaces.SalaryStruct;
using HIT.DAL.Models.SalaryStruct;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.SalaryStruct
{
    public class AttendanceSalaryRuleRepository : IAttendanceSalaryRuleRepository
    {
        private readonly ILogger<AttendanceSalaryRuleRepository> _logger;
        public AttendanceSalaryRuleRepository(ILogger<AttendanceSalaryRuleRepository> logger)
        {
            _logger = logger;
        }

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var conn = DbContextHelper.GetConnection();
            conn.Open();
            return await operation(conn);
        }

        //Create
        public async Task<int> CreateAsync(AttendanceSalaryRule rule)
        {
            if (rule == null)
                throw new ArgumentNullException(nameof(rule));

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var sql = @"
                        INSERT INTO AttendanceSalaryRule
                        (
                            CompanyId, ProrateEarningsByPresentDays, ProrateDeductionsByPresentDays,
                            MinDaysForFullSalary, RoundingPolicyForPresentDays,
                            IncludeWeekOffAsPresent, IncludeHolidaysAsPresent, IncludeHalfDayAsHalf,
                            FullDayHours, HalfDayHours, MinimumPresentHoursForFullDay, MinimumPresentHoursForHalfDay,
                            AutoConvertAbsentToLeave, AutoConvertLateToLeave, AutoConvertShortHoursToLeave,
                            LeaveConversionPriority, ApplyShortHoursDeduction, AllowedShortHoursPerMonth, ShortHoursDeductionType,
                            CountOTAsPresent, ReducePresentDaysIfNoMinHours,
                            GraceMinutesPerDay, GraceMinutesPerMonth, MaxGraceCount,
                            AllowHalfDayLOP, AllowQuarterDayLOP, AutoLOPIfMinHoursNotMet,
                            MakeCTCEqualNetSalary, AllowNegativeSalary, NetSalaryRoundingPolicy, RoundingNearestValue,
                            ApplyMinimumWageCheck, ApplyPFESIEligibilityRules,
                            TreatWorkFromHomeAsPresent, TreatOnDutyAsPresent, ApplyHolidayMultiplierOnOvertime, AutoApproveAttendanceIfGeoFenceFails,
                            CreatedAt, CreatedBy
                        )
                        VALUES
                        (
                            @CompanyId, @ProrateEarningsByPresentDays, @ProrateDeductionsByPresentDays,
                            @MinDaysForFullSalary, @RoundingPolicyForPresentDays,
                            @IncludeWeekOffAsPresent, @IncludeHolidaysAsPresent, @IncludeHalfDayAsHalf,
                            @FullDayHours, @HalfDayHours, @MinimumPresentHoursForFullDay, @MinimumPresentHoursForHalfDay,
                            @AutoConvertAbsentToLeave, @AutoConvertLateToLeave, @AutoConvertShortHoursToLeave,
                            @LeaveConversionPriority, @ApplyShortHoursDeduction, @AllowedShortHoursPerMonth, @ShortHoursDeductionType,
                            @CountOTAsPresent, @ReducePresentDaysIfNoMinHours,
                            @GraceMinutesPerDay, @GraceMinutesPerMonth, @MaxGraceCount,
                            @AllowHalfDayLOP, @AllowQuarterDayLOP, @AutoLOPIfMinHoursNotMet,
                            @MakeCTCEqualNetSalary, @AllowNegativeSalary, @NetSalaryRoundingPolicy, @RoundingNearestValue,
                            @ApplyMinimumWageCheck, @ApplyPFESIEligibilityRules,
                            @TreatWorkFromHomeAsPresent, @TreatOnDutyAsPresent, @ApplyHolidayMultiplierOnOvertime, @AutoApproveAttendanceIfGeoFenceFails,
                            @CreatedAt, @CreatedBy
                        );
                        SELECT
CAST(SCOPE_IDENTITY() AS INT);";

                    return await conn.QuerySingleAsync<int>(sql, rule);
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating AttendanceSalaryRule");
                throw;
            }
        }

        //updated 

        public async Task<bool> UpdateAsync(AttendanceSalaryRule rule)
        {
            if (rule == null || rule.Id == null)
                throw new ArgumentException("Invalid rule update request.");

            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var sql = @"
                        UPDATE AttendanceSalaryRule SET
                            CompanyId = @CompanyId,
                            ProrateEarningsByPresentDays = @ProrateEarningsByPresentDays,
                            ProrateDeductionsByPresentDays = @ProrateDeductionsByPresentDays,
                            MinDaysForFullSalary = @MinDaysForFullSalary,
                            RoundingPolicyForPresentDays = @RoundingPolicyForPresentDays,
                            IncludeWeekOffAsPresent = @IncludeWeekOffAsPresent,
                            IncludeHolidaysAsPresent = @IncludeHolidaysAsPresent,
                            IncludeHalfDayAsHalf = @IncludeHalfDayAsHalf,
                            FullDayHours = @FullDayHours,
                            HalfDayHours = @HalfDayHours,
                            MinimumPresentHoursForFullDay = @MinimumPresentHoursForFullDay,
                            MinimumPresentHoursForHalfDay = @MinimumPresentHoursForHalfDay,
                            AutoConvertAbsentToLeave = @AutoConvertAbsentToLeave,
                            AutoConvertLateToLeave = @AutoConvertLateToLeave,
                            AutoConvertShortHoursToLeave = @AutoConvertShortHoursToLeave,
                            LeaveConversionPriority = @LeaveConversionPriority,
                            ApplyShortHoursDeduction = @ApplyShortHoursDeduction,
                            AllowedShortHoursPerMonth = @AllowedShortHoursPerMonth,
                            ShortHoursDeductionType = @ShortHoursDeductionType,
                            CountOTAsPresent = @CountOTAsPresent,
                            ReducePresentDaysIfNoMinHours = @ReducePresentDaysIfNoMinHours,
                            GraceMinutesPerDay = @GraceMinutesPerDay,
                            GraceMinutesPerMonth = @GraceMinutesPerMonth,
                            MaxGraceCount = @MaxGraceCount,
                            AllowHalfDayLOP = @AllowHalfDayLOP,
                            AllowQuarterDayLOP = @AllowQuarterDayLOP,
                            AutoLOPIfMinHoursNotMet = @AutoLOPIfMinHoursNotMet,
                            MakeCTCEqualNetSalary = @MakeCTCEqualNetSalary,
                            AllowNegativeSalary = @AllowNegativeSalary,
                            NetSalaryRoundingPolicy = @NetSalaryRoundingPolicy,
                            RoundingNearestValue = @RoundingNearestValue,
                            ApplyMinimumWageCheck = @ApplyMinimumWageCheck,
                            ApplyPFESIEligibilityRules = @ApplyPFESIEligibilityRules,
                            TreatWorkFromHomeAsPresent = @TreatWorkFromHomeAsPresent,
                            TreatOnDutyAsPresent = @TreatOnDutyAsPresent,
                            ApplyHolidayMultiplierOnOvertime = @ApplyHolidayMultiplierOnOvertime,
                            AutoApproveAttendanceIfGeoFenceFails = @AutoApproveAttendanceIfGeoFenceFails,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE Id = @Id";

                    var rows = await conn.ExecuteAsync(sql, rule);
                    return rows > 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating AttendanceSalaryRule {Id}", rule.Id);
                throw;
            }
        }


        //getbyId
        public async Task<AttendanceSalaryRule?> GetByIdAsync(int id, int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    const string sql = @"
                        SELECT * 
                        FROM AttendanceSalaryRule 
                        WHERE Id = @Id AND CompanyId = @CompanyId";

                    // Important: pass both parameters
                    return await conn.QuerySingleOrDefaultAsync<AttendanceSalaryRule>(
                        sql, new { Id = id, CompanyId = companyId }
                    );
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching AttendanceSalaryRule by ID {Id} for Company {CompanyId}", id, companyId);
                throw new Exception("Unable to fetch Attendance Salary Rule. See logs for details.");
            }
        }



        public async Task<List<AttendanceSalaryRule>> GetAllAsync(int companyId)
        {
            try
            {
                return await WithConnectionAsync(async conn =>
                {
                    var sql = "SELECT * FROM AttendanceSalaryRule  WHERE companyId = @companyId  ";
                    var list = await conn.QueryAsync<AttendanceSalaryRule>(sql, new { companyId = companyId });
                    return list.ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all AttendanceSalaryRules");
                throw;
            }
        }


    }
}