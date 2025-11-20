using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HIT.DAL.Repositories.Policy.Compliance.ComplianceRuleDetailRepository;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class ComplianceRuleDetailRepository : IComplianceRuleDetailRepository
    {
        public async Task<int> CreateComplianceAsync(ComplianceRuleDetail model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@ComplianceId", model.ComplianceId);
                parameters.Add("@RuleName", model.RuleName);
                parameters.Add("@RuleCode", model.RuleCode);
                parameters.Add("@RuleType", model.RuleType);
                parameters.Add("@Description", model.Description);
                parameters.Add("@Operator", model.Operator);
                parameters.Add("@Value", model.Value);
                parameters.Add("@Message", model.Message);
                parameters.Add("@IsEnabled", model.IsEnabled);
                parameters.Add("@MaxHoursPerDay", model.MaxHoursPerDay);
                parameters.Add("@MaxHoursPerWeek", model.MaxHoursPerWeek);
                parameters.Add("@MaxHoursPerMonth", model.MaxHoursPerMonth);
                parameters.Add("@ShiftHourCap", model.ShiftHourCap);
                parameters.Add("@BreakHourCap", model.BreakHourCap);
                parameters.Add("@WeeklyOffCap", model.WeeklyOffCap);
                parameters.Add("@MaxOvertimeHours", model.MaxOvertimeHours);
                parameters.Add("@AllowMultipleShifts", model.AllowMultipleShifts);
                parameters.Add("@IsOTAllowedOnHoliday", model.IsOTAllowedOnHoliday);
                parameters.Add("@OTMultiplier", model.OTMultiplier);
                parameters.Add("@RuleApplicableFor", model.RuleApplicableFor);
                parameters.Add("@ApplicableStates", model.ApplicableStates);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@GracePeriodInMinutes", model.GracePeriodInMinutes);
                parameters.Add("@ToleranceLimit", model.ToleranceLimit);
                parameters.Add("@ParentRuleId", model.ParentRuleId);
                parameters.Add("@RuleGroupCode", model.RuleGroupCode);
                parameters.Add("@ActionType", model.ActionType);
                parameters.Add("@AutoTriggerWorkflow", model.AutoTriggerWorkflow);
                parameters.Add("@RequiresAudit", model.RequiresAudit);
                parameters.Add("@ExceptionHandlingMode", model.ExceptionHandlingMode);
                parameters.Add("@NotificationTemplateId", model.NotificationTemplateId);
                parameters.Add("@PenaltyType", model.PenaltyType);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@ExecutionOrder", model.ExecutionOrder);
                parameters.Add("@ValidationType", model.ValidationType);
                parameters.Add("@AppliesToEntity", model.AppliesToEntity);
                parameters.Add("@IsUserEditable", model.IsUserEditable);
                parameters.Add("@ScopeLevel", model.ScopeLevel);
                parameters.Add("@Tags", model.Tags);
                parameters.Add("@PolicyId", model.PolicyId);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@Status", model.Status);

                // Grab the new ID returned from the SP
                var result = await connection.QueryFirstOrDefaultAsync<int>(
                    "USP_InsertComplianceRuleDetail",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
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
                var parameters = new DynamicParameters();

                parameters.Add("@ComplianceRuleDetailId", model.ComplianceRuleDetailId);
                parameters.Add("@RuleName", model.RuleName);
                parameters.Add("@RuleCode", model.RuleCode);
                parameters.Add("@RuleType", model.RuleType);
                parameters.Add("@Description", model.Description);
                parameters.Add("@Operator", model.Operator);
                parameters.Add("@Value", model.Value);
                parameters.Add("@Message", model.Message);
                parameters.Add("@IsEnabled", model.IsEnabled);
                parameters.Add("@MaxHoursPerDay", model.MaxHoursPerDay);
                parameters.Add("@MaxHoursPerWeek", model.MaxHoursPerWeek);
                parameters.Add("@MaxHoursPerMonth", model.MaxHoursPerMonth);
                parameters.Add("@ShiftHourCap", model.ShiftHourCap);
                parameters.Add("@BreakHourCap", model.BreakHourCap);
                parameters.Add("@WeeklyOffCap", model.WeeklyOffCap);
                parameters.Add("@MaxOvertimeHours", model.MaxOvertimeHours);
                parameters.Add("@AllowMultipleShifts", model.AllowMultipleShifts);
                parameters.Add("@IsOTAllowedOnHoliday", model.IsOTAllowedOnHoliday);
                parameters.Add("@OTMultiplier", model.OTMultiplier);
                parameters.Add("@RuleApplicableFor", model.RuleApplicableFor);
                parameters.Add("@ApplicableStates", model.ApplicableStates);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@GracePeriodInMinutes", model.GracePeriodInMinutes);
                parameters.Add("@ToleranceLimit", model.ToleranceLimit);
                parameters.Add("@ParentRuleId", model.ParentRuleId);
                parameters.Add("@RuleGroupCode", model.RuleGroupCode);
                parameters.Add("@ActionType", model.ActionType);
                parameters.Add("@AutoTriggerWorkflow", model.AutoTriggerWorkflow);
                parameters.Add("@RequiresAudit", model.RequiresAudit);
                parameters.Add("@ExceptionHandlingMode", model.ExceptionHandlingMode);
                parameters.Add("@NotificationTemplateId", model.NotificationTemplateId);
                parameters.Add("@PenaltyType", model.PenaltyType);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@ExecutionOrder", model.ExecutionOrder);
                parameters.Add("@ValidationType", model.ValidationType);
                parameters.Add("@AppliesToEntity", model.AppliesToEntity);
                parameters.Add("@IsUserEditable", model.IsUserEditable);
                parameters.Add("@ScopeLevel", model.ScopeLevel);
                parameters.Add("@Tags", model.Tags);
                parameters.Add("@PolicyId", model.PolicyId);
                parameters.Add("@Status", model.Status);
                parameters.Add("@UpdatedBy", model.UpdatedBy ?? 0); // fallback to 0 if null

                await connection.ExecuteAsync(
                    "USP_UpdateComplianceRuleDetailPartial",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 30
                );

                // Optional: Fetch updated record if needed.
                // var updatedRecord = await GetComplianceRuleDetailByIdAsync(model.ComplianceRuleDetailId);
                // return updatedRecord;

                return model;
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"SQL Error during UpdateComplianceAsync: {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"General Error in UpdateComplianceAsync: {ex.Message}", ex);
            }
        }
        public async Task<IEnumerable<ComplianceRuleDetail>> GetAllComplianceRulesAsync()
        {
            using var connection = DbContextHelper.GetConnection();
            string query = "SELECT * FROM ComplianceRuleDetail"; // update this if using SP
            var result = await connection.QueryAsync<ComplianceRuleDetail>(query);
            return result;
        }

        public async Task<ComplianceRuleDetail?> GetComplianceRuleByIdAsync(int id)
        {
            using var connection = DbContextHelper.GetConnection();
            string query = "SELECT * FROM ComplianceRuleDetail WHERE ComplianceRuleDetailId = @Id";
            var result = await connection.QueryFirstOrDefaultAsync<ComplianceRuleDetail>(query, new { Id = id });
            return result;
        }
        public async Task<bool> DeleteComplianceRuleDetailAsync(int complianceRuleDetailId)
        {
            using var connection = DbContextHelper.GetConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@ComplianceRuleDetailId", complianceRuleDetailId);

            var resultCode = await connection.ExecuteScalarAsync<int>(
                "USP_DeleteComplianceRuleDetail",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (resultCode == -1)
                return false; // Not found

            return true; // Deleted or already deleted
        }


    }


    
}
