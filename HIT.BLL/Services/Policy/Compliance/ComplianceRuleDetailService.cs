using Dapper;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class ComplianceRuleDetailService : IComplianceRuleDetailService
    {
        private readonly IComplianceRuleDetailRepository _repository;

        public ComplianceRuleDetailService(IComplianceRuleDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<ComplianceRuleDetailResponseDto> CreateComplianceRuleAsync(ComplianceRuleDetailRequestDto model)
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

                parameters.Add("@NewComplianceRuleDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync("USP_InsertComplianceRuleDetail", parameters, commandType: CommandType.StoredProcedure);

                var newId = parameters.Get<int>("@NewComplianceRuleDetailId");

                return new ComplianceRuleDetailResponseDto
                {
                    ComplianceRuleDetailId = newId,
                    ComplianceId = model.ComplianceId,
                    RuleName = model.RuleName,
                    RuleCode = model.RuleCode,
                    RuleType = model.RuleType,
                    Description = model.Description,
                    Operator = model.Operator,
                    Value = model.Value,
                    Message = model.Message,
                    IsEnabled = model.IsEnabled,
                    MaxHoursPerDay = model.MaxHoursPerDay,
                    MaxHoursPerWeek = model.MaxHoursPerWeek,
                    MaxHoursPerMonth = model.MaxHoursPerMonth,
                    ShiftHourCap = model.ShiftHourCap,
                    BreakHourCap = model.BreakHourCap,
                    WeeklyOffCap = model.WeeklyOffCap,
                    MaxOvertimeHours = model.MaxOvertimeHours,
                    AllowMultipleShifts = model.AllowMultipleShifts,
                    IsOTAllowedOnHoliday = model.IsOTAllowedOnHoliday,
                    OTMultiplier = model.OTMultiplier,
                    RuleApplicableFor = model.RuleApplicableFor,
                    ApplicableStates = model.ApplicableStates,
                    EffectiveFrom = model.EffectiveFrom,
                    EffectiveTo = model.EffectiveTo,
                    GracePeriodInMinutes = model.GracePeriodInMinutes,
                    ToleranceLimit = model.ToleranceLimit,
                    ParentRuleId = model.ParentRuleId,
                    RuleGroupCode = model.RuleGroupCode,
                    ActionType = model.ActionType,
                    AutoTriggerWorkflow = model.AutoTriggerWorkflow,
                    RequiresAudit = model.RequiresAudit,
                    ExceptionHandlingMode = model.ExceptionHandlingMode,
                    NotificationTemplateId = model.NotificationTemplateId,
                    PenaltyType = model.PenaltyType,
                    AdditionalMetadataJson = model.AdditionalMetadataJson,
                    ExecutionOrder = model.ExecutionOrder,
                    ValidationType = model.ValidationType,
                    AppliesToEntity = model.AppliesToEntity,
                    IsUserEditable = model.IsUserEditable,
                    ScopeLevel = model.ScopeLevel,
                    Tags = model.Tags,
                    PolicyId = model.PolicyId,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = DateTime.UtcNow,
                    Status = model.Status,

                };
            }
            catch (Exception ex)
            {
                throw new Exception("[DAL] Failed to create compliance rule detail: " + ex.Message, ex);
            }
        }

        public async Task<ComplianceRuleDetailResponseDto> UpdateComplianceRuleAsync(int id, ComplianceRuleDetailRequestDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "DTO cannot be null");

            var model = new ComplianceRuleDetail
            {
                ComplianceRuleDetailId = id, // Important for update
                ComplianceId = dto.ComplianceId,
                RuleName = dto.RuleName,
                RuleCode = dto.RuleCode,
                RuleType = dto.RuleType,
                Description = dto.Description,
                Operator = dto.Operator,
                Value = dto.Value,
                Message = dto.Message,
                IsEnabled = dto.IsEnabled,
                MaxHoursPerDay = dto.MaxHoursPerDay,
                MaxHoursPerWeek = dto.MaxHoursPerWeek,
                MaxHoursPerMonth = dto.MaxHoursPerMonth,
                ShiftHourCap = dto.ShiftHourCap,
                BreakHourCap = dto.BreakHourCap,
                WeeklyOffCap = dto.WeeklyOffCap,
                MaxOvertimeHours = dto.MaxOvertimeHours,
                AllowMultipleShifts = dto.AllowMultipleShifts,
                IsOTAllowedOnHoliday = dto.IsOTAllowedOnHoliday,
                OTMultiplier = dto.OTMultiplier,
                RuleApplicableFor = dto.RuleApplicableFor,
                ApplicableStates = dto.ApplicableStates,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                GracePeriodInMinutes = dto.GracePeriodInMinutes,
                ToleranceLimit = dto.ToleranceLimit,
                ParentRuleId = dto.ParentRuleId,
                RuleGroupCode = dto.RuleGroupCode,
                ActionType = dto.ActionType,
                AutoTriggerWorkflow = dto.AutoTriggerWorkflow,
                RequiresAudit = dto.RequiresAudit,
                ExceptionHandlingMode = dto.ExceptionHandlingMode,
                NotificationTemplateId = dto.NotificationTemplateId,
                PenaltyType = dto.PenaltyType,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                ExecutionOrder = dto.ExecutionOrder,
                ValidationType = dto.ValidationType,
                AppliesToEntity = dto.AppliesToEntity,
                IsUserEditable = dto.IsUserEditable,
                ScopeLevel = dto.ScopeLevel,
                Tags = dto.Tags,
                PolicyId = dto.PolicyId,
                Status = dto.Status,
                UpdatedBy = dto.UpdatedBy // 👈 Add this if it's part of your request DTO
            };

            var updatedEntity = await _repository.UpdateComplianceAsync(model);

            if (updatedEntity == null)
                throw new InvalidOperationException("Update failed or entity not found.");

            return new ComplianceRuleDetailResponseDto
            {
                ComplianceRuleDetailId = updatedEntity.ComplianceRuleDetailId,
                ComplianceId = updatedEntity.ComplianceId,
                RuleName = updatedEntity.RuleName,
                RuleCode = updatedEntity.RuleCode,
                RuleType = updatedEntity.RuleType,
                Description = updatedEntity.Description,
                Operator = updatedEntity.Operator,
                Value = updatedEntity.Value,
                Message = updatedEntity.Message,
                IsEnabled = updatedEntity.IsEnabled,
                MaxHoursPerDay = updatedEntity.MaxHoursPerDay,
                MaxHoursPerWeek = updatedEntity.MaxHoursPerWeek,
                MaxHoursPerMonth = updatedEntity.MaxHoursPerMonth,
                ShiftHourCap = updatedEntity.ShiftHourCap,
                BreakHourCap = updatedEntity.BreakHourCap,
                WeeklyOffCap = updatedEntity.WeeklyOffCap,
                MaxOvertimeHours = updatedEntity.MaxOvertimeHours,
                AllowMultipleShifts = updatedEntity.AllowMultipleShifts,
                IsOTAllowedOnHoliday = updatedEntity.IsOTAllowedOnHoliday,
                OTMultiplier = updatedEntity.OTMultiplier,
                RuleApplicableFor = updatedEntity.RuleApplicableFor,
                ApplicableStates = updatedEntity.ApplicableStates,
                EffectiveFrom = updatedEntity.EffectiveFrom,
                EffectiveTo = updatedEntity.EffectiveTo,
                GracePeriodInMinutes = updatedEntity.GracePeriodInMinutes,
                ToleranceLimit = updatedEntity.ToleranceLimit,
                ParentRuleId = updatedEntity.ParentRuleId,
                RuleGroupCode = updatedEntity.RuleGroupCode,
                ActionType = updatedEntity.ActionType,
                AutoTriggerWorkflow = updatedEntity.AutoTriggerWorkflow,
                RequiresAudit = updatedEntity.RequiresAudit,
                ExceptionHandlingMode = updatedEntity.ExceptionHandlingMode,
                NotificationTemplateId = updatedEntity.NotificationTemplateId,
                PenaltyType = updatedEntity.PenaltyType,
                AdditionalMetadataJson = updatedEntity.AdditionalMetadataJson,
                ExecutionOrder = updatedEntity.ExecutionOrder,
                ValidationType = updatedEntity.ValidationType,
                AppliesToEntity = updatedEntity.AppliesToEntity,
                IsUserEditable = updatedEntity.IsUserEditable,
                ScopeLevel = updatedEntity.ScopeLevel,
                Tags = updatedEntity.Tags,
                PolicyId = updatedEntity.PolicyId,
                CreatedBy = updatedEntity.CreatedBy, // Don't lose track of the original creator
                CreatedDate = updatedEntity.CreatedDate,
                Status = updatedEntity.Status
            };
        }
        public async Task<IEnumerable<ComplianceRuleDetailResponseDto>> GetAllComplianceRulesAsync()
        {
            try
            {
                var rules = await _repository.GetAllComplianceRulesAsync();

                if (rules == null || !rules.Any())
                    return Enumerable.Empty<ComplianceRuleDetailResponseDto>();

                return rules.Select(rule => new ComplianceRuleDetailResponseDto
                {
                    ComplianceRuleDetailId = rule.ComplianceRuleDetailId,
                    ComplianceId = rule.ComplianceId,
                    RuleName = rule.RuleName,
                    RuleCode = rule.RuleCode,
                    RuleType = rule.RuleType,
                    Description = rule.Description,
                    Operator = rule.Operator,
                    Value = rule.Value,
                    Message = rule.Message,
                    IsEnabled = rule.IsEnabled,
                    MaxHoursPerDay = rule.MaxHoursPerDay,
                    MaxHoursPerWeek = rule.MaxHoursPerWeek,
                    MaxHoursPerMonth = rule.MaxHoursPerMonth,
                    ShiftHourCap = rule.ShiftHourCap,
                    BreakHourCap = rule.BreakHourCap,
                    WeeklyOffCap = rule.WeeklyOffCap,
                    MaxOvertimeHours = rule.MaxOvertimeHours,
                    AllowMultipleShifts = rule.AllowMultipleShifts,
                    IsOTAllowedOnHoliday = rule.IsOTAllowedOnHoliday,
                    OTMultiplier = rule.OTMultiplier,
                    RuleApplicableFor = rule.RuleApplicableFor,
                    ApplicableStates = rule.ApplicableStates,
                    EffectiveFrom = rule.EffectiveFrom,
                    EffectiveTo = rule.EffectiveTo,
                    GracePeriodInMinutes = rule.GracePeriodInMinutes,
                    ToleranceLimit = rule.ToleranceLimit,
                    ParentRuleId = rule.ParentRuleId,
                    RuleGroupCode = rule.RuleGroupCode,
                    ActionType = rule.ActionType,
                    AutoTriggerWorkflow = rule.AutoTriggerWorkflow,
                    RequiresAudit = rule.RequiresAudit,
                    ExceptionHandlingMode = rule.ExceptionHandlingMode,
                    NotificationTemplateId = rule.NotificationTemplateId,
                    PenaltyType = rule.PenaltyType,
                    AdditionalMetadataJson = rule.AdditionalMetadataJson,
                    ExecutionOrder = rule.ExecutionOrder,
                    ValidationType = rule.ValidationType,
                    AppliesToEntity = rule.AppliesToEntity,
                    IsUserEditable = rule.IsUserEditable,
                    ScopeLevel = rule.ScopeLevel,
                    Tags = rule.Tags,
                    PolicyId = rule.PolicyId,
                    CreatedBy = rule.CreatedBy,
                    UpdatedBy = rule.UpdatedBy,
                    CreatedDate = rule.CreatedDate,
                    UpdatedDate = rule.UpdatedDate,
                    Status = rule.Status
                });
            }
            catch (Exception ex)
            {
                throw new Exception("[BLL] Failed to fetch all compliance rules: " + ex.Message, ex);
            }
        }

        public async Task<ComplianceRuleDetailResponseDto> GetComplianceRuleByIdAsync(int id)
        {
            try
            {
                var rule = await _repository.GetComplianceRuleByIdAsync(id);

                if (rule == null)
                    return null;

                return new ComplianceRuleDetailResponseDto
                {
                    ComplianceRuleDetailId = rule.ComplianceRuleDetailId,
                    ComplianceId = rule.ComplianceId,
                    RuleName = rule.RuleName,
                    RuleCode = rule.RuleCode,
                    RuleType = rule.RuleType,
                    Description = rule.Description,
                    Operator = rule.Operator,
                    Value = rule.Value,
                    Message = rule.Message,
                    IsEnabled = rule.IsEnabled,
                    MaxHoursPerDay = rule.MaxHoursPerDay,
                    MaxHoursPerWeek = rule.MaxHoursPerWeek,
                    MaxHoursPerMonth = rule.MaxHoursPerMonth,
                    ShiftHourCap = rule.ShiftHourCap,
                    BreakHourCap = rule.BreakHourCap,
                    WeeklyOffCap = rule.WeeklyOffCap,
                    MaxOvertimeHours = rule.MaxOvertimeHours,
                    AllowMultipleShifts = rule.AllowMultipleShifts,
                    IsOTAllowedOnHoliday = rule.IsOTAllowedOnHoliday,
                    OTMultiplier = rule.OTMultiplier,
                    RuleApplicableFor = rule.RuleApplicableFor,
                    ApplicableStates = rule.ApplicableStates,
                    EffectiveFrom = rule.EffectiveFrom,
                    EffectiveTo = rule.EffectiveTo,
                    GracePeriodInMinutes = rule.GracePeriodInMinutes,
                    ToleranceLimit = rule.ToleranceLimit,
                    ParentRuleId = rule.ParentRuleId,
                    RuleGroupCode = rule.RuleGroupCode,
                    ActionType = rule.ActionType,
                    AutoTriggerWorkflow = rule.AutoTriggerWorkflow,
                    RequiresAudit = rule.RequiresAudit,
                    ExceptionHandlingMode = rule.ExceptionHandlingMode,
                    NotificationTemplateId = rule.NotificationTemplateId,
                    PenaltyType = rule.PenaltyType,
                    AdditionalMetadataJson = rule.AdditionalMetadataJson,
                    ExecutionOrder = rule.ExecutionOrder,
                    ValidationType = rule.ValidationType,
                    AppliesToEntity = rule.AppliesToEntity,
                    IsUserEditable = rule.IsUserEditable,
                    ScopeLevel = rule.ScopeLevel,
                    Tags = rule.Tags,
                    PolicyId = rule.PolicyId,
                    CreatedBy = rule.CreatedBy,
                    UpdatedBy = rule.UpdatedBy,
                    CreatedDate = rule.CreatedDate,
                    UpdatedDate = rule.UpdatedDate,
                    Status = rule.Status
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"[BLL] Failed to fetch compliance rule with ID {id}: " + ex.Message, ex);
            }
        }

        public async Task<bool> DeleteComplianceRuleDetailAsync(int complianceRuleDetailId)
        {
            return await _repository.DeleteComplianceRuleDetailAsync(complianceRuleDetailId);
        }


    }
}
