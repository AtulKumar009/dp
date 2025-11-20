using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.OT;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using HIT.DAL.Repositories.Policy.Compliance;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Compliance
{
    public class OTRateSlabMasterService : IOTRateSlabMasterService
    {
        private readonly IOTRateSlabMasterRepository _repository;
        private readonly IEmployeeAttendancePolicyService _employeeAttendancePolicyService;
        private readonly IAttendancePolicyRepository _attendancePolicyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;


        public OTRateSlabMasterService(
            IOTRateSlabMasterRepository repository,
            IEmployeeAttendancePolicyService employeeAttendancePolicyService,
            IAttendancePolicyRepository attendancePolicyRepository,
             IHttpContextAccessor httpContextAccessor,
             ITokenHelper tokenHelper
            )
        {
            _repository = repository;
            _employeeAttendancePolicyService = employeeAttendancePolicyService;
            _attendancePolicyRepository = attendancePolicyRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        public async Task<OTRateSlabLimitDto?> GetOTLimitsForEmployeeAsync(int employeeId, DateTime attendanceDate)
        {
            var policyId = await _employeeAttendancePolicyService
                .GetActivePolicyIdForEmployeeAsync(new EmployeeActivePolicyRequestDto
                {
                    EmployeeId = employeeId,
                    OnDate = attendanceDate
                });

            if (policyId == null) return null;

            var policy = await _attendancePolicyRepository.GetPolicyByIdAsync(policyId.Value, GetCurrentCompanyId());
            var otSlabIds = policy?.AttendancePolicyMaster?.OTRateSlabIds;

            if (otSlabIds == null || !otSlabIds.Any())
                return null;

            var slabId = otSlabIds.First();
            var slab = await _repository.GetOTRateSlabByIdAsync(slabId);

            if (slab == null) return null;

            return new OTRateSlabLimitDto
            {
                MaxDailyHours = (double)slab.MaxOTHours,
                MaxDailyAmount = (decimal)(slab.MaxOTHours * slab.RatePerHour),
                RatePerHour = slab.RatePerHour
            };
        }
        public async Task<OTRateSlabMasterResponse> CreateOTRateSlabAsync(OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var model = new OTRateSlabMaster
            {
                ComplianceId = dto.ComplianceId,
                FromHours = dto.FromHours,
                ToHours = dto.ToHours,
                RatePerHour = dto.RatePerHour,
                RateType = dto.RateType,
                MultiplierValue = dto.MultiplierValue,
                GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                SpecialAllowancePolicyId = dto.SpecialAllowancePolicyId,
                BonusPolicyId = dto.BonusPolicyId,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                IsEnabled = dto.IsEnabled,
                MaxOTHours = dto.MaxOTHours,
                OverflowHandlingType = dto.OverflowHandlingType,
                OverflowPolicyId = dto.OverflowPolicyId,
                OverflowFormula = dto.OverflowFormula,
                IncludeOverflowInPayroll = dto.IncludeOverflowInPayroll,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy
            };

            var newId = await _repository.CreateOTRateSlabAsync(model);

            // Since you don’t have GetOTRateSlabByIdAsync in repo,
            // you’ll have to build response manually from the dto + newId and timestamps (if any)

            var response = new OTRateSlabMasterResponse
            {
                OTRateSlabId = newId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                SpecialAllowancePolicyId = model.SpecialAllowancePolicyId,
                BonusPolicyId = model.BonusPolicyId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                MaxOTHours = model.MaxOTHours ?? 0,              // 👈 fix
                OverflowHandlingType = model.OverflowHandlingType,
                OverflowPolicyId = model.OverflowPolicyId,
                OverflowFormula = model.OverflowFormula,
                IncludeOverflowInPayroll = model.IncludeOverflowInPayroll,
                Notes = model.Notes,
                CreatedBy = model.CreatedBy,
                CreatedOn = DateTime.UtcNow,  // You might want to pass this properly from DB if you can
                UpdatedBy = null,
                UpdatedOn = null
            };

            return response;
        }

        public async Task<OTRateSlabMasterResponse> UpdateOTRateSlabAsync(int id, OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var model = new OTRateSlabMaster
            {
                OTRateSlabId = id,
                ComplianceId = dto.ComplianceId,
                FromHours = dto.FromHours,
                ToHours = dto.ToHours,
                RatePerHour = dto.RatePerHour,
                RateType = dto.RateType,
                MultiplierValue = dto.MultiplierValue,
                GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                SpecialAllowancePolicyId = dto.SpecialAllowancePolicyId,
                BonusPolicyId = dto.BonusPolicyId,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                IsEnabled = dto.IsEnabled,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy
            };

            var (dbId, status) = await _repository.UpdateOTRateSlabAsync(model);

            if (status == "NOT_FOUND")
                return null;

            return new OTRateSlabMasterResponse
            {
                OTRateSlabId = dbId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                SpecialAllowancePolicyId = model.SpecialAllowancePolicyId,
                BonusPolicyId = model.BonusPolicyId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                Notes = model.Notes,
                UpdatedBy = model.UpdatedBy,
                UpdatedOn = DateTime.UtcNow
            };
        }

        public async Task<IEnumerable<OTRateSlabMasterResponse>> GetAllOTRateSlabsAsync()
        {
            var slabs = await _repository.GetAllOTRateSlabsAsync();
            return slabs.Select(MapToResponse).ToList();
        }

        public async Task<OTRateSlabMasterResponse?> GetOTRateSlabByIdAsync(int id)
        {
            var slab = await _repository.GetOTRateSlabByIdAsync(id);
            return slab == null ? null : MapToResponse(slab);
        }

      
        private OTRateSlabMaster MapToModel(OTRateSlabMasterRequest dto, int? id = null)
        {
            return new OTRateSlabMaster
            {
                OTRateSlabId = id ?? 0,
                ComplianceId = dto.ComplianceId,
                FromHours = dto.FromHours,
                ToHours = dto.ToHours,
                RatePerHour = dto.RatePerHour,
                RateType = dto.RateType,
                MultiplierValue = dto.MultiplierValue,
                GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                SpecialAllowancePolicyId = dto.SpecialAllowancePolicyId,
                BonusPolicyId = dto.BonusPolicyId,
                CalculationFormula = dto.CalculationFormula,
                AdditionalMetadataJson = dto.AdditionalMetadataJson,
                IsEnabled = dto.IsEnabled,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy,

                // NEW FIELDS
                MaxOTHours = dto.MaxOTHours,
                OverflowHandlingType = dto.OverflowHandlingType,
                OverflowPolicyId = dto.OverflowPolicyId,
                OverflowFormula = dto.OverflowFormula,
                IncludeOverflowInPayroll = dto.IncludeOverflowInPayroll
            };
        }

        private OTRateSlabMasterResponse MapToResponse(OTRateSlabMaster model)
        {
            return new OTRateSlabMasterResponse
            {
                OTRateSlabId = model.OTRateSlabId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                SpecialAllowancePolicyId = model.SpecialAllowancePolicyId,
                BonusPolicyId = model.BonusPolicyId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                Notes = model.Notes,
                CreatedBy = model.CreatedBy,
                UpdatedBy = model.UpdatedBy,
                CreatedOn = model.CreatedDate,
                UpdatedOn = model.UpdatedDate,

                // NEW FIELDS
                MaxOTHours = model.MaxOTHours ?? 0m,
                OverflowHandlingType = model.OverflowHandlingType,
                OverflowPolicyId = model.OverflowPolicyId,
                OverflowFormula = model.OverflowFormula,
                IncludeOverflowInPayroll = model.IncludeOverflowInPayroll
            };
        }


    }
}
