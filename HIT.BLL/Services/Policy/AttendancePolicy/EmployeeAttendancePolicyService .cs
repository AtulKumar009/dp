using DocumentFormat.OpenXml.InkML;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.AttendancePolicy
{
    public class EmployeeAttendancePolicyService : IEmployeeAttendancePolicyService
    {
        private readonly IEmployeeAttendancePolicyMappingRepository _repository;
        private readonly IAttendancePolicyRepository _policyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmployeeAttendancePolicyService(
            IEmployeeAttendancePolicyMappingRepository repository,
            ITokenHelper tokenHelper,
            IAttendancePolicyRepository policyRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _policyRepository = policyRepository;
        }

        public async Task<int> AssignPolicyToEmployeeAsync(AssignPolicyRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.EmployeeId <= 0 || dto.PolicyId <= 0)
                throw new ArgumentException("Invalid EmployeeId or PolicyId");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            return await _repository.AssignPolicyToEmployeeAsync(
                dto.EmployeeId,
                dto.PolicyId,
                companyId,
                userId,
                dto.EffectiveFrom,
                dto.EffectiveTo
            );
        }

        public async Task<int?> GetActivePolicyIdForEmployeeAsync(EmployeeActivePolicyRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.EmployeeId <= 0)
                throw new ArgumentException("Invalid EmployeeId");

            int companyId = GetCurrentCompanyId();
            var date = dto.OnDate ?? DateTime.UtcNow;

            return await _repository.GetActivePolicyIdForEmployeeAsync(dto.EmployeeId, companyId, date);
        }

        public async Task<bool> RemovePolicyFromEmployeeAsync(RemovePolicyRequestDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.EmployeeId <= 0 || dto.PolicyId <= 0)
                throw new ArgumentException("Invalid EmployeeId or PolicyId");

            int companyId = GetCurrentCompanyId();
            return await _repository.RemovePolicyFromEmployeeAsync(dto.EmployeeId, dto.PolicyId, companyId);
        }

        public async Task<EmployeePolicyMappingListResponseDto> GetPoliciesByEmployeeAsync(int employeeId)
        {
            if (employeeId <= 0)
                throw new ArgumentException("Invalid EmployeeId");

            int companyId = GetCurrentCompanyId();
            var mappings = await _repository.GetPoliciesByEmployeeAsync(employeeId, companyId);

            var responseList = new List<EmployeePolicyMappingResponseDto>();

            foreach (var m in mappings)
            {
                // Fetch the policy from AttendancePolicy repository
                var policy = await _policyRepository.GetPolicyByIdAsync(m.AttendancePolicyId , companyId);

                responseList.Add(new EmployeePolicyMappingResponseDto
                {
                    MappingId = m.MappingId,
                    EmployeeId = m.EmployeeId,
                    EmployeeName = m.EmployeeName,
                    PolicyId = m.AttendancePolicyId,
                    PolicyName = m.AttendancePolicyMaster?.PolicyName ?? string.Empty,
                    EffectiveFrom = m.EffectiveFrom,
                    EffectiveTo = m.EffectiveTo,
                    IsActive = m.IsActive,
                    CreatedOn = m.CreatedOn,
                    CreatedBy = m.CreatedBy ?? 0,
                    AttendanceInputConfig = policy?.AttendancePolicyMaster?.AttendanceInputConfig != null
         ? new AttendanceInputConfigDto
         {
             AllowMobilePunch = policy.AttendancePolicyMaster.AttendanceInputConfig.AllowMobilePunch
         }
         : new AttendanceInputConfigDto(),
                    SalaryIntegration = policy?.AttendancePolicyMaster?.SalaryIntegration != null
         ? new SalaryIntegrationDto
         {
             AutoCalculateOT = policy.AttendancePolicyMaster.SalaryIntegration.AutoCalculateOT,
             AutoCalculateLateDeduction = policy.AttendancePolicyMaster.SalaryIntegration.AutoCalculateLateDeduction
         }
         : new SalaryIntegrationDto(),
                    ShiftIds = policy?.AttendancePolicyMaster?.ShiftIds ?? new List<int>(),
                    WorkTypeIds = policy?.AttendancePolicyMaster?.WorkTypeIds ?? new List<int>(),
                    DepartmentIds = policy?.AttendancePolicyMaster?.DepartmentIds ?? new List<int>(),
                    LocationIds = policy?.AttendancePolicyMaster?.LocationIds ?? new List<int>(),
                    LatePolicyIds = policy?.AttendancePolicyMaster?.LatePolicyIds ?? new List<int>(),
                    OTPolicyIds = policy?.AttendancePolicyMaster?.OTPolicyIds ?? new List<int>(),
                    OTRateSlabIds = policy?.AttendancePolicyMaster?.OTRateSlabIds ?? new List<int>(),
                    BonusPolicyIds = policy?.AttendancePolicyMaster?.BonusPolicyIds ?? new List<int>(),
                    SpecialAllowancePolicyIds = policy?.AttendancePolicyMaster?.SpecialAllowancePolicyIds ?? new List<int>(),
                    HolidayListIds = policy?.AttendancePolicyMaster?.HolidayListIds ?? new List<int>(),
                    LeaveTypeIds = policy?.AttendancePolicyMaster?.LeaveTypeIds ?? new List<int>(),
                    ComplianceIds = policy?.AttendancePolicyMaster?.ComplianceIds ?? new List<int>(),
                    ComplianceRuleIds = policy?.AttendancePolicyMaster?.ComplianceRuleIds ?? new List<int>(),
                    WeekendPolicyIds = policy?.AttendancePolicyMaster?.WeekendPolicyIds ?? new List<int>()
                });
            }

            return new EmployeePolicyMappingListResponseDto
            {
                Mappings = responseList,
              
            };
        }

        private int GetCurrentCompanyId()
        {
            return _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
                   ?? throw new UnauthorizedAccessException("Company context missing");
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }
    }
}
