using HIT.Common.DTOs.PF;
using HIT.Common.Enums.PF;
using HIT.DAL.Models.PF;

namespace HIT.BLL.Mappers
{
    public static class PFEmployeeMappingMapper
    {
        public static PFEmployeeMappingResponse ToResponse(PFEmployeeMapping entity)
        {
            if (entity == null) return null;

            return new PFEmployeeMappingResponse
            {
                PFEmployeeMappingId = entity.PFEmployeeMappingId,
                EmployeeId = entity.EmployeeId,
                PfNumber = entity.PfNumber,
                IsOptedOut = entity.IsOptedOut,
                PFSettingsId = entity.PFSettingsId,

                // Enum conversion: from string to enum (default if null/invalid)
                OverrideCalculationType = Enum.TryParse<OverrideCalculationType>(entity.OverrideCalculationType, true, out var overrideType)
                                            ? overrideType
                                            : OverrideCalculationType.Percentage, // fallback default
                OverridePercentage = entity.OverridePercentage,
                OverrideFixedAmount = entity.OverrideFixedAmount,

                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo,
                CompanyId = entity.CompanyId,
                CreatedBy = entity.CreatedBy,
                UpdatedBy = entity.UpdatedBy,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }


        public static List<PFEmployeeMappingResponse> ToResponseList(IEnumerable<PFEmployeeMapping> entities)
        {
            return entities?.Select(ToResponse).ToList() ?? new List<PFEmployeeMappingResponse>();
        }

        public static PFEmployeeMapping ToEntity(createPFEmployeeMappingRequest request, int companyId, string createdBy)
        {
            if (request.IsOptedOut)
            {
                // Opted-out: skip all PF-specific fields
                return new PFEmployeeMapping
                {
                    EmployeeId = request.EmployeeId,
                    IsOptedOut = true,
                    PFSettingsId = null,
                    PfNumber = null,
                    OverrideCalculationType = null,
                    OverridePercentage = null,
                    OverrideFixedAmount = null,
                    EffectiveFrom = null,
                    EffectiveTo = null,
                    CompanyId = companyId,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow,
                };
            }

            // Opted-in: include all PF fields
            return new PFEmployeeMapping
            {
                EmployeeId = request.EmployeeId,
                PfNumber = request.PfNumber,
                IsOptedOut = false,
                PFSettingsId = request.PFSettingsId,
                OverrideCalculationType = request.OverrideCalculationType.ToString(),
                OverridePercentage = request.OverridePercentage,
                OverrideFixedAmount = request.OverrideFixedAmount,
                EffectiveFrom = request.EffectiveFrom,
                EffectiveTo = request.EffectiveTo,
                CompanyId = companyId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
            };
        }

        public static PFEmployeeMapping ToDto(createPFEmployeeMappingRequest request, int companyId, string userName)
        {
            return new PFEmployeeMapping
            {
                EmployeeId = request.EmployeeId,
                PfNumber = request.PfNumber,
                IsOptedOut = request.IsOptedOut,
                PFSettingsId = request.PFSettingsId,

                // ✅ Store enum as string
                OverrideCalculationType = request.OverrideCalculationType.ToString(),

                // ✅ Only set the applicable field based on calculation type
                OverrideFixedAmount = request.OverrideCalculationType == OverrideCalculationType.Fixed
                    ? request.OverrideFixedAmount
                    : null,

                OverridePercentage = request.OverrideCalculationType == OverrideCalculationType.Percentage
                    ? request.OverridePercentage
                    : null,

                EffectiveFrom = request.EffectiveFrom,
                EffectiveTo = request.EffectiveTo,
                CompanyId = companyId,
                CreatedBy = userName,
                CreatedAt = DateTime.Now
            };
        }

        public static PFEmployeeMapping ToEntity(updatePFEmployeeMappingRequest request, PFEmployeeMapping existing)
        {
            if (request == null) return existing;

            // only update if value provided
            if (!string.IsNullOrWhiteSpace(request.PfNumber))
                existing.PfNumber = request.PfNumber;

            if (request.IsOptedOut.HasValue)
                existing.IsOptedOut = request.IsOptedOut.Value;

            if (request.PFSettingsId.HasValue)
                existing.PFSettingsId = request.PFSettingsId.Value;

            if (request.OverrideCalculationType.HasValue)
                existing.OverrideCalculationType = request.OverrideCalculationType.Value.ToString();

            if (request.OverridePercentage.HasValue)
                existing.OverridePercentage = request.OverridePercentage;

            if (request.OverrideFixedAmount.HasValue)
                existing.OverrideFixedAmount = request.OverrideFixedAmount;

            if (request.EffectiveFrom.HasValue)
                existing.EffectiveFrom = request.EffectiveFrom.Value;

            if (request.EffectiveTo.HasValue)
                existing.EffectiveTo = request.EffectiveTo.Value;

            return existing;
        }
        public static createPFEmployeeMappingResponse ToCreateResponse(PFEmployeeMapping entity)
        {
            if (entity == null) return null;
            return new createPFEmployeeMappingResponse
            {
                PFEmployeeMappingId = entity.PFEmployeeMappingId,
                EmployeeId = entity.EmployeeId,
                PfNumber = entity.PfNumber,
                IsOptedOut = entity.IsOptedOut,
                PFSettingsId = entity.PFSettingsId,
                // FIXED: Proper enum conversion
                OverrideCalculationType = Enum.TryParse<OverrideCalculationType>(
                    entity.OverrideCalculationType, true, out var overrideType)
                    ? overrideType
                    : OverrideCalculationType.Percentage, // default/fallback if null or invalid
                OverridePercentage = entity.OverridePercentage,
                OverrideFixedAmount = entity.OverrideFixedAmount,
                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo,
                CompanyId = entity.CompanyId,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt
            };
        }
        public static updatePFEmployeeMappingResponse ToUpdateDto(PFEmployeeMapping entity)
        {
            if (entity == null) return null;

            return new updatePFEmployeeMappingResponse
            {
                PFEmployeeMappingId = entity.PFEmployeeMappingId,
                EmployeeId = entity.EmployeeId,
                PfNumber = entity.PfNumber,
                IsOptedOut = entity.IsOptedOut,
                PFSettingsId = entity.PFSettingsId,

                OverrideCalculationType = Enum.TryParse<OverrideCalculationType>(
                                                entity.OverrideCalculationType, true,
                                                out var overrideType)
                                            ? overrideType
                                            : OverrideCalculationType.Percentage,
                OverridePercentage = entity.OverridePercentage,
                OverrideFixedAmount = entity.OverrideFixedAmount,

                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo,
                CompanyId = entity.CompanyId,
               
                UpdatedBy = entity.UpdatedBy,
               
                UpdatedAt = entity.UpdatedAt
            };
        }

    }
}
