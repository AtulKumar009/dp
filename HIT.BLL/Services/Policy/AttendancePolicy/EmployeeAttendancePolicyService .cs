using DocumentFormat.OpenXml.InkML;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.Helpers;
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
        private readonly IEmployeeService _employeeService;
        
        private readonly IAttendancePolicyRepository _policyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmployeeAttendancePolicyService(
            IEmployeeAttendancePolicyMappingRepository repository,
            IEmployeeService employeeService,
            ITokenHelper tokenHelper,
            IAttendancePolicyRepository policyRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _employeeService = employeeService;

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
        public async Task<byte[]> ExportEmployeePoliciesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Fetch all employees
                var allEmployees = await _employeeService.GetAllAsync();
                var exportList = new List<EmployeeAttendancePolicyExportResponse>();

                // Cache all policies for the company to avoid multiple DB calls
                var allPolicies = (await _policyRepository.GetAllAttendancePoliciesAsync(companyId))
                                  .ToDictionary(p => p.AttendancePolicyId, p => p.PolicyName);

                foreach (var emp in allEmployees)
                {
                    var employeePolicyList = await _repository.GetPoliciesByEmployeeAsync(emp.Id, companyId);

                    foreach (var ep in employeePolicyList)
                    {
                        string policyName = ep.PolicyName;

                        // fallback to cached policy name if not populated in mapping
                        if (string.IsNullOrWhiteSpace(policyName) && allPolicies.TryGetValue(ep.AttendancePolicyId, out var cachedPolicyName))
                            policyName = cachedPolicyName;

                        exportList.Add(new EmployeeAttendancePolicyExportResponse
                        {
                            EmployeeCode = emp.EmployeeCode,
                            EmployeeName = emp.FullName,
                            AttendancePolicyName = policyName ?? "Unknown",
                            EffectiveFrom = ep.EffectiveFrom,
                            EffectiveTo = ep.EffectiveTo ?? DateTime.MinValue
                        });
                    }
                }

                return ExcelHelper.ExportToExcel(exportList, "EmployeePolicies");
            }
            catch (Exception ex)
            {
                // Log the exception or handle as per your logging strategy
                // For example:
                Console.WriteLine($"Error exporting employee policies: {ex.Message}");
                // Optionally, rethrow or return an empty byte array
                return Array.Empty<byte>();
            }
        }




        public async Task<EmployeePolicyImportSummary> ImportEmployeePolicyAsync(Stream fileStream)
        {
            var rows = ExcelHelper.ImportFromExcel<EmployeeAttendancePolicyImportRequest>(fileStream);
            var summary = new EmployeePolicyImportSummary
            {
                TotalRows = rows.Count
            };

            foreach (var row in rows)
            {
                try
                {
                    // Validate basic required fields
                    if (string.IsNullOrWhiteSpace(row.EmployeeCode))
                    {
                        summary.Errors.Add("EmployeeCode is missing.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(row.AttendancePolicyName))
                    {
                        summary.Errors.Add($"AttendancePolicyName missing for employee {row.EmployeeCode}");
                        continue;
                    }

                    // Fetch employee
                    var allEmployees = await _employeeService.GetAllAsync();

                    var employee = allEmployees
                        .FirstOrDefault(e => string.Equals(e.EmployeeCode, row.EmployeeCode, StringComparison.OrdinalIgnoreCase));

                    if (employee == null)
                    {
                        summary.Errors.Add($"Employee not found: {row.EmployeeCode}");
                        continue;
                    }
                    // Fetch policy
                    var allPolicies = await _policyRepository.GetAllAttendancePoliciesAsync(GetCurrentCompanyId());

                    var policy = allPolicies
                        .FirstOrDefault(p => string.Equals(p.PolicyName, row.AttendancePolicyName, StringComparison.OrdinalIgnoreCase));

                    if (policy == null)
                    {
                        summary.Errors.Add($"Policy not found: {row.AttendancePolicyName}");
                        continue;
                    }

                    // Assign policy to employee
                    await _repository.AssignPolicyToEmployeeAsync(
                        employee.Id,
                        policy.AttendancePolicyId,
                        GetCurrentCompanyId(),
                        GetCurrentUserId(),
                        row.EffectiveFrom,
                        row.EffectiveTo
                    );

                    summary.SuccessCount++;
                }
                catch (Exception ex)
                {
                    summary.Errors.Add($"Row failed ({row.EmployeeCode}): {ex.Message}");
                }
            }

            return summary;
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
