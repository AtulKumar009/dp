using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance.HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class ComplianceRuleDetailRepository : IComplianceRuleDetailRepository
    {
        public async Task<int> CreateComplianceAsync(ComplianceRuleDetail model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var sql = @"
                    INSERT INTO ComplianceRuleDetail
                    (ComplianceId, CompanyId, RuleName, RuleCode, RuleType, Description, Operator, Value, Message, IsEnabled,
                     MaxHoursPerDay, MaxHoursPerWeek, MaxHoursPerMonth, ShiftHourCap, BreakHourCap, WeeklyOffCap, MaxOvertimeHours,
                     AllowMultipleShifts, IsOTAllowedOnHoliday, OTMultiplier, RuleApplicableFor, ApplicableStates, EffectiveFrom,
                     EffectiveTo, GracePeriodInMinutes, ToleranceLimit, ParentRuleId, RuleGroupCode, ActionType, AutoTriggerWorkflow,
                     RequiresAudit, ExceptionHandlingMode, NotificationTemplateId, PenaltyType, AdditionalMetadataJson, ExecutionOrder,
                     ValidationType, AppliesToEntity, IsUserEditable, ScopeLevel, Tags, PolicyId, CreatedBy, CreatedDate, Status, IsDeleted)
                    VALUES
                    (@ComplianceId, @CompanyId, @RuleName, @RuleCode, @RuleType, @Description, @Operator, @Value, @Message, @IsEnabled,
                     @MaxHoursPerDay, @MaxHoursPerWeek, @MaxHoursPerMonth, @ShiftHourCap, @BreakHourCap, @WeeklyOffCap, @MaxOvertimeHours,
                     @AllowMultipleShifts, @IsOTAllowedOnHoliday, @OTMultiplier, @RuleApplicableFor, @ApplicableStates, @EffectiveFrom,
                     @EffectiveTo, @GracePeriodInMinutes, @ToleranceLimit, @ParentRuleId, @RuleGroupCode, @ActionType, @AutoTriggerWorkflow,
                     @RequiresAudit, @ExceptionHandlingMode, @NotificationTemplateId, @PenaltyType, @AdditionalMetadataJson, @ExecutionOrder,
                     @ValidationType, @AppliesToEntity, @IsUserEditable, @ScopeLevel, @Tags, @PolicyId, @CreatedBy, @CreatedDate, @Status, 0);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                return await connection.QuerySingleAsync<int>(sql, model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateComplianceRuleDetailAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<ComplianceRuleDetail> UpdateComplianceAsync(ComplianceRuleDetail model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var sql = @"
                    UPDATE ComplianceRuleDetail
                    SET RuleName = @RuleName,
                        RuleCode = @RuleCode,
                        RuleType = @RuleType,
                        Description = @Description,
                        Operator = @Operator,
                        Value = @Value,
                        Message = @Message,
                        IsEnabled = @IsEnabled,
                        MaxHoursPerDay = @MaxHoursPerDay,
                        MaxHoursPerWeek = @MaxHoursPerWeek,
                        MaxHoursPerMonth = @MaxHoursPerMonth,
                        ShiftHourCap = @ShiftHourCap,
                        BreakHourCap = @BreakHourCap,
                        WeeklyOffCap = @WeeklyOffCap,
                        MaxOvertimeHours = @MaxOvertimeHours,
                        AllowMultipleShifts = @AllowMultipleShifts,
                        IsOTAllowedOnHoliday = @IsOTAllowedOnHoliday,
                        OTMultiplier = @OTMultiplier,
                        RuleApplicableFor = @RuleApplicableFor,
                        ApplicableStates = @ApplicableStates,
                        EffectiveFrom = @EffectiveFrom,
                        EffectiveTo = @EffectiveTo,
                        GracePeriodInMinutes = @GracePeriodInMinutes,
                        ToleranceLimit = @ToleranceLimit,
                        ParentRuleId = @ParentRuleId,
                        RuleGroupCode = @RuleGroupCode,
                        ActionType = @ActionType,
                        AutoTriggerWorkflow = @AutoTriggerWorkflow,
                        RequiresAudit = @RequiresAudit,
                        ExceptionHandlingMode = @ExceptionHandlingMode,
                        NotificationTemplateId = @NotificationTemplateId,
                        PenaltyType = @PenaltyType,
                        AdditionalMetadataJson = @AdditionalMetadataJson,
                        ExecutionOrder = @ExecutionOrder,
                        ValidationType = @ValidationType,
                        AppliesToEntity = @AppliesToEntity,
                        IsUserEditable = @IsUserEditable,
                        ScopeLevel = @ScopeLevel,
                        Tags = @Tags,
                        PolicyId = @PolicyId,
                        UpdatedBy = @UpdatedBy,
                        UpdatedDate = @UpdatedDate,
                        Status = @Status
                    WHERE ComplianceRuleDetailId = @ComplianceRuleDetailId
                      AND CompanyId = @CompanyId
                      AND IsDeleted = 0";

                if (model.UpdatedDate == null)
                    model.UpdatedDate = DateTime.UtcNow;

                await connection.ExecuteAsync(sql, model);
                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UpdateComplianceRuleDetailAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<ComplianceRuleDetail>> GetAllComplianceRulesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM ComplianceRuleDetail WHERE CompanyId = @CompanyId AND IsDeleted = 0";
                return await connection.QueryAsync<ComplianceRuleDetail>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllComplianceRulesAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<ComplianceRuleDetail?> GetComplianceRuleByIdAsync(int id, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM ComplianceRuleDetail WHERE ComplianceRuleDetailId = @Id AND CompanyId = @CompanyId AND IsDeleted = 0";
                return await connection.QueryFirstOrDefaultAsync<ComplianceRuleDetail>(sql, new { Id = id, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetComplianceRuleByIdAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteComplianceRuleDetailAsync(int complianceRuleDetailId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE ComplianceRuleDetail
                    SET IsDeleted = 1,
                        UpdatedDate = @UpdatedDate
                    WHERE ComplianceRuleDetailId = @Id AND CompanyId = @CompanyId AND IsDeleted = 0";

                var affectedRows = await connection.ExecuteAsync(sql, new
                {
                    Id = complianceRuleDetailId,
                    CompanyId = companyId,
                    UpdatedDate = DateTime.UtcNow
                });

                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] DeleteComplianceRuleDetailAsync failed: {ex.Message}");
                throw;
            }
        }
    }
}
