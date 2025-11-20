using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Compliance
{
    public class OTRateSlabAssignmentRuleService : IOTRateSlabAssignmentRuleService
    {
        private readonly IOTRateSlabAssignmentRuleRepository _repository;

        public OTRateSlabAssignmentRuleService(IOTRateSlabAssignmentRuleRepository repository)
        {
            _repository = repository;
        }

        public async Task<OTRateSlabAssignmentRuleResponseDto> CreateAsync(OTRateSlabAssignmentRuleRequestDto dto)
        {
            var model = new OTRateSlabAssignmentRule
            {
                RuleCode = dto.RuleCode,
                EntityName = dto.EntityName,
                ConditionExpression = dto.ConditionExpression,
                ErrorMessage = dto.ErrorMessage,
                // Convert bool? to int (1 or 0), default to 0 if null
                IsEnabled = dto.IsEnabled,
            };

            var newId = await _repository.CreateAsync(model);

            // Now prepare the response DTO with the new ID and incoming data
            var response = new OTRateSlabAssignmentRuleResponseDto
            {
                OTRateSlabAssignmentRuleId = newId,
                RuleCode = model.RuleCode,
                EntityName = model.EntityName,
                ConditionExpression = model.ConditionExpression,
                ErrorMessage = model.ErrorMessage,
                IsEnabled = dto.IsEnabled
            };

            return response;
        }


        public async Task<bool> UpdateAsync(int id, OTRateSlabAssignmentRuleRequestDto dto)
        {
            var model = new OTRateSlabAssignmentRule
            {
                OTRateSlabAssignmentRuleId = id,
                RuleCode = dto.RuleCode,
                EntityName = dto.EntityName,
                ConditionExpression = dto.ConditionExpression,
                ErrorMessage = dto.ErrorMessage,
                IsEnabled = dto.IsEnabled,
               
            };

            return await _repository.UpdateAsync(model);
        }

        public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);

        public async Task<OTRateSlabAssignmentRuleResponseDto?> GetByIdAsync(int id)
        {
            var model = await _repository.GetByIdAsync(id);
            if (model == null) return null;

            return new OTRateSlabAssignmentRuleResponseDto
            {
                OTRateSlabAssignmentRuleId = model.OTRateSlabAssignmentRuleId,
                RuleCode = model.RuleCode,
                EntityName = model.EntityName,
                ConditionExpression = model.ConditionExpression,
                ErrorMessage = model.ErrorMessage,
                IsEnabled = model.IsEnabled
            };
        }

        public async Task<IEnumerable<OTRateSlabAssignmentRuleResponseDto>> GetAllAsync()
        {
            var models = await _repository.GetAllAsync();

            return models.Select(model => new OTRateSlabAssignmentRuleResponseDto
            {
                OTRateSlabAssignmentRuleId = model.OTRateSlabAssignmentRuleId,
                RuleCode = model.RuleCode,
                EntityName = model.EntityName,
                ConditionExpression = model.ConditionExpression,
                ErrorMessage = model.ErrorMessage,
                IsEnabled = model.IsEnabled
            });
        }
    }
}
