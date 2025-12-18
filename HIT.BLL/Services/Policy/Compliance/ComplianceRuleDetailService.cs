using Dapper;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.Common.Interfaces;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance.HIT.DAL.Models.Policy.Compliance;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class ComplianceRuleDetailService : IComplianceRuleDetailService
    {
        private readonly IComplianceRuleDetailRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ComplianceRuleDetailService(IComplianceRuleDetailRepository repository,
             IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper


            )
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(
                _httpContextAccessor.HttpContext);

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<ComplianceRuleDetailResponseDto> CreateComplianceRuleAsync(ComplianceRuleDetailRequestDto model)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // Map DTO to DB model (or repository model)
                var dbModel = new ComplianceRuleDetail
                {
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
                    CreatedBy = userId,
                    CompanyId = companyId
                };

                // Call repository to create record
                int newId = await _repository.CreateComplianceAsync(dbModel);

                // Map back to response DTO
                return new ComplianceRuleDetailResponseDto
                {
                    ComplianceRuleDetailId = newId,
                    ComplianceId = dbModel.ComplianceId,
                    RuleName = dbModel.RuleName,
                    RuleCode = dbModel.RuleCode,
                    RuleType = dbModel.RuleType,
                    Description = dbModel.Description,
                    Operator = dbModel.Operator,
                    Value = dbModel.Value,
                    Message = dbModel.Message,
                    IsEnabled = dbModel.IsEnabled,
                    MaxHoursPerDay = dbModel.MaxHoursPerDay,
                    MaxHoursPerWeek = dbModel.MaxHoursPerWeek,
                    MaxHoursPerMonth = dbModel.MaxHoursPerMonth,
                    ShiftHourCap = dbModel.ShiftHourCap,
                    BreakHourCap = dbModel.BreakHourCap,
                    WeeklyOffCap = dbModel.WeeklyOffCap,
                    MaxOvertimeHours = dbModel.MaxOvertimeHours,
                    AllowMultipleShifts = dbModel.AllowMultipleShifts,
                    IsOTAllowedOnHoliday = dbModel.IsOTAllowedOnHoliday,
                    OTMultiplier = dbModel.OTMultiplier,
                    RuleApplicableFor = dbModel.RuleApplicableFor,
                    ApplicableStates = dbModel.ApplicableStates,
                    EffectiveFrom = dbModel.EffectiveFrom,
                    EffectiveTo = dbModel.EffectiveTo,
                    GracePeriodInMinutes = dbModel.GracePeriodInMinutes,
                    ToleranceLimit = dbModel.ToleranceLimit,
                    ParentRuleId = dbModel.ParentRuleId,
                    RuleGroupCode = dbModel.RuleGroupCode,
                    ActionType = dbModel.ActionType,
                    AutoTriggerWorkflow = dbModel.AutoTriggerWorkflow,
                    RequiresAudit = dbModel.RequiresAudit,
                    ExceptionHandlingMode = dbModel.ExceptionHandlingMode,
                    NotificationTemplateId = dbModel.NotificationTemplateId,
                    PenaltyType = dbModel.PenaltyType,
                    AdditionalMetadataJson = dbModel.AdditionalMetadataJson,
                    ExecutionOrder = dbModel.ExecutionOrder,
                    ValidationType = dbModel.ValidationType,
                    AppliesToEntity = dbModel.AppliesToEntity,
                    IsUserEditable = dbModel.IsUserEditable,
                    ScopeLevel = dbModel.ScopeLevel,
                    Tags = dbModel.Tags,
                    PolicyId = dbModel.PolicyId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.UtcNow,
                    CompanyId = companyId,
                    Status = model.Status
                };
            }
            catch (Exception ex)
            {
                throw new Exception("[BLL] Failed to create compliance rule detail: " + ex.Message, ex);
            }
        }
        public async Task<ComplianceRuleDetailResponseDto> UpdateComplianceRuleAsync(int id, ComplianceRuleDetailRequestDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "DTO cannot be null");

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // Map DTO to DB model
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
                    UpdatedBy = userId, // Current user updating
                    CompanyId = companyId
                };

                // Call repository to update
                var updatedEntity = await _repository.UpdateComplianceAsync(model);

                if (updatedEntity == null)
                    throw new InvalidOperationException("Update failed or entity not found.");

                // Map updated entity to response DTO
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
                    CreatedBy = updatedEntity.CreatedBy,
                    CreatedDate = updatedEntity.CreatedDate,
                    UpdatedBy = updatedEntity.UpdatedBy,
                    UpdatedDate = DateTime.UtcNow,
                    CompanyId = updatedEntity.CompanyId,
                    Status = updatedEntity.Status
                };
            }
            catch (Exception ex)
            {
                throw new Exception("[BLL] Failed to update compliance rule detail: " + ex.Message, ex);
            }
        }
        public async Task<IEnumerable<ComplianceRuleDetailResponseDto>> GetAllComplianceRulesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                var rules = await _repository.GetAllComplianceRulesAsync(companyId);

                if (rules == null || !rules.Any())
                    return Enumerable.Empty<ComplianceRuleDetailResponseDto>();

                // Map entities to DTOs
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
                    CompanyId = rule.CompanyId, // Ensure company context is included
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
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                var rule = await _repository.GetComplianceRuleByIdAsync(id, companyId);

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
            try
            {
                // Get the current company ID from the token/context
                int companyId = GetCurrentCompanyId();

                // Call the repository method with both parameters
                var result = await _repository.DeleteComplianceRuleDetailAsync(complianceRuleDetailId, companyId);

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"[BLL] Failed to delete compliance rule detail with ID {complianceRuleDetailId}: {ex.Message}", ex);
            }
        }


    }
}
