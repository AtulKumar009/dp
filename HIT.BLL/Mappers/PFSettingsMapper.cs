using HIT.Common.DTOs.PF;
using HIT.Common.Enums.PF;
using HIT.DAL.Models.PF;
using System;

namespace HIT.BLL.Mappers
{
    public static class PFSettingsMapper
    {
        public static CreatePFSettingsResponse ToDto(PFSettings model)
        {
            return new CreatePFSettingsResponse
            {
                PFSettingsId = model.PFSettingsId,
                CompanyId = model.CompanyId,
                IsPfEnabled = model.IsPfEnabled,

                CalculationType = Enum.TryParse<CalculationType>(model.CalculationType, true, out var calcType)
                                    ? calcType : CalculationType.Percentage, // default fallback
                AppliesOn = Enum.TryParse<AppliesOn>(model.AppliesOn, true, out var appliesOn)
                                    ? appliesOn : AppliesOn.Basic,
                RoundingMethod = Enum.TryParse<RoundingMethod>(model.RoundingMethod, true, out var rounding)
                                    ? rounding : RoundingMethod.Nearest,

                Percentage = model.Percentage,
                FixedAmount = model.FixedAmount,
                EmployeeShare = model.EmployeeShare,
                EmployerShare = model.EmployerShare,

                WageLimit = model.WageLimit,
                IsRestrictedToWageLimit = model.IsRestrictedToWageLimit,
                MinServiceMonths = model.MinServiceMonths,

                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                IsActive = model.IsActive,

                CreatedBy = model.CreatedBy,
                CreatedAt = model.CreatedAt,
                CustomFormula = model.CustomFormula
            };
        }

        public static PFSettings ToEntity(CreatePFSettingsResponse dto)
        {
            return new PFSettings
            {
                PFSettingsId = dto.PFSettingsId,
                CompanyId = dto.CompanyId,
                IsPfEnabled = dto.IsPfEnabled,

                CalculationType = dto.CalculationType.ToString(),
                AppliesOn = dto.AppliesOn.ToString(),
                RoundingMethod = dto.RoundingMethod.ToString(),

                Percentage = dto.Percentage,
                FixedAmount = dto.FixedAmount,
                EmployeeShare = dto.EmployeeShare,
                EmployerShare = dto.EmployerShare,

                WageLimit = dto.WageLimit,
                IsRestrictedToWageLimit = dto.IsRestrictedToWageLimit,
                MinServiceMonths = dto.MinServiceMonths,

                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                IsActive = dto.IsActive,

                CreatedBy = dto.CreatedBy,
                CreatedAt = dto.CreatedAt,
               
            };
        }
        public static List<CreatePFSettingsResponse> ToDto(List<PFSettings> models)
        {
            return models.Select(m => ToDto(m)).ToList();
        }

        public static IEnumerable<CreatePFSettingsResponse> ToDto(IEnumerable<PFSettings> models)
        {
            return models.Select(ToDto);
        }
        public static PFSettings ToEntity(createPFSettingsRequest request, string userName, int companyId)
        {
            return new PFSettings
            {
                CompanyId = companyId,
                IsPfEnabled = request.IsPfEnabled,
                CalculationType = request.CalculationType.ToString(),
                Percentage = request.Percentage,
                FixedAmount = request.FixedAmount,
                AppliesOn = request.AppliesOn.ToString(),
                CustomFormula = request.CustomFormula,
                EmployeeShare = request.EmployeeShare,
                EmployerShare = request.EmployerShare,
                WageLimit = request.WageLimit,
                IsRestrictedToWageLimit = request.IsRestrictedToWageLimit,
                MinServiceMonths = request.MinServiceMonths,
                RoundingMethod = request.RoundingMethod.ToString(),
                EffectiveFrom = request.EffectiveFrom,
                EffectiveTo = request.EffectiveTo,
                IsActive = request.IsActive,
                CreatedBy = userName,
                CreatedAt = DateTime.UtcNow,
              
            };
        }
        public static PFSettings ToEntity(UpdatePFSettingsRequest request, PFSettings existing)
        {
            if (request == null) return existing;

            // Booleans
            if (request.IsPfEnabled.HasValue)
                existing.IsPfEnabled = request.IsPfEnabled.Value;
            if (request.IsRestrictedToWageLimit.HasValue)
                existing.IsRestrictedToWageLimit = request.IsRestrictedToWageLimit.Value;
            if (request.IsActive.HasValue)
                existing.IsActive = request.IsActive.Value;

            // Numeric fields
            if (request.Percentage.HasValue)
                existing.Percentage = request.Percentage.Value;
            if (request.FixedAmount.HasValue)
                existing.FixedAmount = request.FixedAmount.Value;
            if (request.EmployeeShare.HasValue)
                existing.EmployeeShare = request.EmployeeShare.Value;
            if (request.EmployerShare.HasValue)
                existing.EmployerShare = request.EmployerShare.Value;
            if (request.WageLimit.HasValue)
                existing.WageLimit = request.WageLimit.Value;
            if (request.MinServiceMonths.HasValue)
                existing.MinServiceMonths = request.MinServiceMonths.Value;

            // String
            if (!string.IsNullOrWhiteSpace(request.CustomFormula))
                existing.CustomFormula = request.CustomFormula;

            // Enums
            if (request.CalculationType.HasValue)
                existing.CalculationType = request.CalculationType.Value.ToString();
            if (request.AppliesOn.HasValue)
                existing.AppliesOn = request.AppliesOn.Value.ToString();
            if (request.RoundingMethod.HasValue)
                existing.RoundingMethod = request.RoundingMethod.Value.ToString();

            // Dates
            if (request.EffectiveFrom.HasValue)
                existing.EffectiveFrom = request.EffectiveFrom.Value;
            if (request.EffectiveTo.HasValue)
                existing.EffectiveTo = request.EffectiveTo.Value;

            // Audit
            existing.UpdatedAt = DateTime.UtcNow;

            return existing;
        }
        public static UpdatePFSettingsResponse ToUpdateDto(PFSettings model)
        {
            // Parse string properties to enums
            Enum.TryParse<CalculationType>(model.CalculationType, true, out var calcType);
            Enum.TryParse<AppliesOn>(model.AppliesOn, true, out var appliesOn);
            Enum.TryParse<RoundingMethod>(model.RoundingMethod, true, out var rounding);

            return new UpdatePFSettingsResponse
            {
                PFSettingsId = model.PFSettingsId,
                CompanyId = model.CompanyId,
                IsPfEnabled = model.IsPfEnabled,

                CalculationType = calcType,      // enum directly
                AppliesOn = appliesOn,           // enum directly
                RoundingMethod = rounding,       // enum directly

                Percentage = model.Percentage,
                FixedAmount = model.FixedAmount,
                EmployeeShare = model.EmployeeShare,
                EmployerShare = model.EmployerShare,
                WageLimit = model.WageLimit,
                IsRestrictedToWageLimit = model.IsRestrictedToWageLimit,
                MinServiceMonths = model.MinServiceMonths,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                IsActive = model.IsActive,

                UpdatedBy = model.UpdatedBy,
                UpdatedAt = model.UpdatedAt,
                CustomFormula = model.CustomFormula
            };
        }
    }
}
