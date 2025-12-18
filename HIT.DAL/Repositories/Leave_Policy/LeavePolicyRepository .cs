using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Leave_Policy;
using HIT.DAL.Models.Leave_Policy;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Leave_Policy
{
    public class LeavePolicyRepository : BaseRepository, ILeavePolicyRepository
    {
      

        private async Task<T> WithConnectionAsync<T>(Func<IDbConnection, Task<T>> operation)
        {
            using var connection = DbContextHelper.GetConnection();
            connection.Open();
            try
            {
                return await operation(connection);
            }
            finally
            {
                // auto-dispose
            }
        }

        // -----------------------------------------------------
        // CREATE
        // -----------------------------------------------------
        public async Task<int> CreateAsync(LeavePolicyMaster entity)
        {
            return await WithConnectionAsync(async conn =>
            {
                var sql = @"
                    INSERT INTO LeavePolicyMaster
                    (
                        CompanyId, PolicyName, Description, EffectiveFrom, EffectiveTo, IsActive,
                        ApplicableLeaveTypeIdsJson, ApplicableHolidayListIdsJson,
                        ApplicableWeekendPolicyIdsJson, ApplicableDepartmentIdsJson,
                        ApplicableDesignationIdsJson, ApplicableGradeIdsJson,
                        ApplicableRoleIdsJson, ApplicableWorkLocationIdsJson,
                        ApplicableShiftIdsJson, ApplicableEmploymentTypeIdsJson,
                        AllowBackdatedLeave, BackdatedLimitInDays,
                        AllowFutureDatedLeave, FutureDatedLimitInDays,
                        MinNoticePeriodInDays, MaxDaysPerApplication, MinDaysPerApplication,
                        AllowMixedLeaveTypesInSingleApplication, IncludeHolidaysInLeaveCount,
                        IncludeWeekendsInLeaveCount, AllowLeaveDuringNoticePeriod,
                        BlockLeaveIfAttendanceMissing, MinServiceMonthsRequired,
                        AllowHalfDayLeave, HalfDayCutoffTime,
                        DocumentRequiredAfterDays, RequireDocumentForHalfDay,
                        RequireDocumentForLOP,
                        AutoDeductForUnapprovedAbsence, AutoDeductPriorityJson, 
                        AutoConvertExcessLeaveToLOP,
                        CompOffEnabled, CompOffExpiryInDays, AllowCompOffOnHoliday, 
                        AllowCompOffOnWeekend,
                        RulesJson,
                        CreatedOn, CreatedBy
                    )
                    OUTPUT INSERTED.LeavePolicyId
                    VALUES
                    (
                        @CompanyId, @PolicyName, @Description, @EffectiveFrom, @EffectiveTo, @IsActive,
                        @ApplicableLeaveTypeIdsJson, @ApplicableHolidayListIdsJson,
                        @ApplicableWeekendPolicyIdsJson, @ApplicableDepartmentIdsJson,
                        @ApplicableDesignationIdsJson, @ApplicableGradeIdsJson,
                        @ApplicableRoleIdsJson, @ApplicableWorkLocationIdsJson,
                        @ApplicableShiftIdsJson, @ApplicableEmploymentTypeIdsJson,
                        @AllowBackdatedLeave, @BackdatedLimitInDays,
                        @AllowFutureDatedLeave, @FutureDatedLimitInDays,
                        @MinNoticePeriodInDays, @MaxDaysPerApplication, @MinDaysPerApplication,
                        @AllowMixedLeaveTypesInSingleApplication, @IncludeHolidaysInLeaveCount,
                        @IncludeWeekendsInLeaveCount, @AllowLeaveDuringNoticePeriod,
                        @BlockLeaveIfAttendanceMissing, @MinServiceMonthsRequired,
                        @AllowHalfDayLeave, @HalfDayCutoffTime,
                        @DocumentRequiredAfterDays, @RequireDocumentForHalfDay,
                        @RequireDocumentForLOP,
                        @AutoDeductForUnapprovedAbsence, @AutoDeductPriorityJson, 
                        @AutoConvertExcessLeaveToLOP,
                        @CompOffEnabled, @CompOffExpiryInDays, @AllowCompOffOnHoliday, 
                        @AllowCompOffOnWeekend,
                        @RulesJson,
                        @CreatedOn, @CreatedBy
                    )";

                return await conn.ExecuteScalarAsync<int>(sql, entity);
            });
        }

        // -----------------------------------------------------
        // GET BY ID + Company Validation
        // -----------------------------------------------------
        public async Task<LeavePolicyMaster?> GetByIdAsync(int leavePolicyId, int companyId)
        {
            return await WithConnectionAsync(async conn =>
            {
                var sql = @"SELECT * FROM LeavePolicyMaster
                            WHERE LeavePolicyId = @LeavePolicyId
                              AND CompanyId = @CompanyId";

                return await conn.QueryFirstOrDefaultAsync<LeavePolicyMaster>(sql, new
                {
                    LeavePolicyId = leavePolicyId,
                    CompanyId = companyId
                });
            });
        }

        // -----------------------------------------------------
        // GET ALL BY COMPANY
        // -----------------------------------------------------
        public async Task<IEnumerable<LeavePolicyMaster>> GetAllByCompanyAsync(int companyId)
        {
            return await WithConnectionAsync(async conn =>
            {
                var sql = @"SELECT * FROM LeavePolicyMaster
                            WHERE CompanyId = @CompanyId
                            ORDER BY LeavePolicyId DESC";

                return await conn.QueryAsync<LeavePolicyMaster>(sql, new { CompanyId = companyId });
            });
        }

        // -----------------------------------------------------
        // UPDATE
        // -----------------------------------------------------
        public async Task<bool> UpdateAsync(LeavePolicyMaster entity)
        {
            return await WithConnectionAsync(async conn =>
            {
                var sql = @"
                    UPDATE LeavePolicyMaster SET
                        PolicyName = @PolicyName,
                        Description = @Description,
                        EffectiveFrom = @EffectiveFrom,
                        EffectiveTo = @EffectiveTo,
                        IsActive = @IsActive,

                        ApplicableLeaveTypeIdsJson = @ApplicableLeaveTypeIdsJson,
                        ApplicableHolidayListIdsJson = @ApplicableHolidayListIdsJson,
                        ApplicableWeekendPolicyIdsJson = @ApplicableWeekendPolicyIdsJson,
                        ApplicableDepartmentIdsJson = @ApplicableDepartmentIdsJson,
                        ApplicableDesignationIdsJson = @ApplicableDesignationIdsJson,
                        ApplicableGradeIdsJson = @ApplicableGradeIdsJson,
                        ApplicableRoleIdsJson = @ApplicableRoleIdsJson,
                        ApplicableWorkLocationIdsJson = @ApplicableWorkLocationIdsJson,
                        ApplicableShiftIdsJson = @ApplicableShiftIdsJson,
                        ApplicableEmploymentTypeIdsJson = @ApplicableEmploymentTypeIdsJson,

                       

                        AllowBackdatedLeave = @AllowBackdatedLeave,
                        BackdatedLimitInDays = @BackdatedLimitInDays,
                        AllowFutureDatedLeave = @AllowFutureDatedLeave,
                        FutureDatedLimitInDays = @FutureDatedLimitInDays,
                        MinNoticePeriodInDays = @MinNoticePeriodInDays,
                        MaxDaysPerApplication = @MaxDaysPerApplication,
                        MinDaysPerApplication = @MinDaysPerApplication,
                        AllowMixedLeaveTypesInSingleApplication = @AllowMixedLeaveTypesInSingleApplication,
                        IncludeHolidaysInLeaveCount = @IncludeHolidaysInLeaveCount,
                        IncludeWeekendsInLeaveCount = @IncludeWeekendsInLeaveCount,
                        AllowLeaveDuringNoticePeriod = @AllowLeaveDuringNoticePeriod,
                        BlockLeaveIfAttendanceMissing = @BlockLeaveIfAttendanceMissing,
                        MinServiceMonthsRequired = @MinServiceMonthsRequired,

                        AllowHalfDayLeave = @AllowHalfDayLeave,
                        HalfDayCutoffTime = @HalfDayCutoffTime,

                        DocumentRequiredAfterDays = @DocumentRequiredAfterDays,
                        RequireDocumentForHalfDay = @RequireDocumentForHalfDay,
                        RequireDocumentForLOP = @RequireDocumentForLOP,

                        AutoDeductForUnapprovedAbsence = @AutoDeductForUnapprovedAbsence,
                        AutoDeductPriorityJson = @AutoDeductPriorityJson,
                        AutoConvertExcessLeaveToLOP = @AutoConvertExcessLeaveToLOP,

                        CompOffEnabled = @CompOffEnabled,
                        CompOffExpiryInDays = @CompOffExpiryInDays,
                        AllowCompOffOnHoliday = @AllowCompOffOnHoliday,
                        AllowCompOffOnWeekend = @AllowCompOffOnWeekend,

                        RulesJson = @RulesJson,

                        UpdatedOn = @UpdatedOn,
                        UpdatedBy = @UpdatedBy
                    WHERE LeavePolicyId = @LeavePolicyId
                      AND CompanyId = @CompanyId";

                var rows = await conn.ExecuteAsync(sql, entity);
                return rows > 0;
            });
        }

        // -----------------------------------------------------
        // ACTIVATE / DEACTIVATE
        // -----------------------------------------------------
        public async Task<bool> UpdateStatusAsync(int leavePolicyId, bool isActive, int updatedBy)
        {
            return await WithConnectionAsync(async conn =>
            {
                var sql = @"
                    UPDATE LeavePolicyMaster
                    SET IsActive = @IsActive,
                        UpdatedOn = GETUTCDATE(),
                        UpdatedBy = @UpdatedBy
                    WHERE LeavePolicyId = @LeavePolicyId";

                var rows = await conn.ExecuteAsync(sql, new
                {
                    LeavePolicyId = leavePolicyId,
                    IsActive = isActive,
                    UpdatedBy = updatedBy
                });

                return rows > 0;
            });
        }
    }
}
