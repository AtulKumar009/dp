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
using System.Security.Claims;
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
        private readonly IPaymentAdjustmentService _paymentAdjustmentService;


        public OTRateSlabMasterService(
            IOTRateSlabMasterRepository repository,
            IEmployeeAttendancePolicyService employeeAttendancePolicyService,
            IAttendancePolicyRepository attendancePolicyRepository,
             IHttpContextAccessor httpContextAccessor,
             IPaymentAdjustmentService paymentAdjustmentService,
             ITokenHelper tokenHelper
            )
        {
            _repository = repository;
            _employeeAttendancePolicyService = employeeAttendancePolicyService;
            _attendancePolicyRepository = attendancePolicyRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _paymentAdjustmentService = paymentAdjustmentService;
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
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<OTRateSlabLimitDto?> GetOTLimitsForEmployeeAsync(int employeeId, DateTime attendanceDate)
        {
            if (employeeId <= 0)
                throw new ArgumentException("Invalid employee ID.");

            try
            {
                int companyId = GetCurrentCompanyId();

                // 1️⃣ Get active policy for employee
                var policyId = await _employeeAttendancePolicyService
                    .GetActivePolicyIdForEmployeeAsync(new EmployeeActivePolicyRequestDto
                    {
                        EmployeeId = employeeId,
                        OnDate = attendanceDate
                    });

                if (policyId == null)
                    return null;

                // 2️⃣ Fetch policy from repo (SaaS-aware)
                var policy = await _attendancePolicyRepository.GetPolicyByIdAsync(policyId.Value, companyId);
                var otSlabIds = policy?.AttendancePolicyMaster?.OTRateSlabIds;

                if (otSlabIds == null || !otSlabIds.Any())
                    return null;

                // 3️⃣ Take the first OT slab (could be enhanced for multiple slabs)
                var slabId = otSlabIds.First();
                var slab = await _repository.GetOTRateSlabByIdAsync(slabId, companyId);

                if (slab == null || slab.MaxOTHours == null)
                    return null;

                // 4️⃣ Build the OT limit DTO
                return new OTRateSlabLimitDto
                {
                    MaxDailyHours = (double)slab.MaxOTHours.Value,
                    RatePerHour = slab.RatePerHour,
                    MaxDailyAmount = (decimal)(slab.MaxOTHours.Value * slab.RatePerHour)
                };
            }
            catch (UnauthorizedAccessException uaEx)
            {
                throw new Exception("Unauthorized access: " + uaEx.Message, uaEx);
            }
            catch (ArgumentException argEx)
            {
                throw new Exception("Validation error: " + argEx.Message, argEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching OT limits for employee {employeeId}: " + ex.Message, ex);
            }
        }

        public async Task<OTRateSlabMasterResponse> CreateOTRateSlabAsync(OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            try
            {
                int companyId = GetCurrentCompanyId();
                int currentUserId = GetCurrentUserId();

                // Validation
                if (dto.ComplianceId <= 0) throw new ArgumentException("ComplianceId is required.");
                if (dto.FromHours < 0) throw new ArgumentException("FromHours must be non-negative.");
                if (dto.ToHours <= 0 || dto.ToHours < dto.FromHours)
                    throw new ArgumentException("ToHours must be greater than FromHours.");
                if (dto.RatePerHour <= 0) throw new ArgumentException("RatePerHour must be greater than zero.");
                if (string.IsNullOrEmpty(dto.RateType)) throw new ArgumentException("RateType is required.");
                if (dto.PaymentAdjustmentId <= 0) throw new ArgumentException("PaymentAdjustmentId is required.");

                // Fetch PaymentAdjustment
                var paymentAdjustment = await _paymentAdjustmentService.GetPaymentAdjustmentByIdAsync(dto.PaymentAdjustmentId);
                if (paymentAdjustment == null)
                    throw new ArgumentException("Invalid Payment Adjustment Id.");

                // Map DTO → OT Slab Model
                var model = new OTRateSlabMaster
                {
                    CompanyId = companyId,
                    ComplianceId = dto.ComplianceId,
                    FromHours = dto.FromHours,
                    ToHours = dto.ToHours,
                    RatePerHour = dto.RatePerHour,
                    RateType = dto.RateType,
                    MultiplierValue = dto.MultiplierValue,
                    GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = dto.EffectiveTo,
                    PaymentAdjustmentId = dto.PaymentAdjustmentId,
                    CalculationFormula = dto.CalculationFormula,
                    AdditionalMetadataJson = dto.AdditionalMetadataJson,
                    IsEnabled = dto.IsEnabled,
                    MaxOTHours = dto.MaxOTHours,
                    OverflowHandlingType = paymentAdjustment.PaymentType,
                    OverflowPolicyId = paymentAdjustment.PaymentAdjustmentId,
                    OverflowFormula = paymentAdjustment.CalculationFormula,
                    IncludeOverflowInPayroll = dto.IncludeOverflowInPayroll,
                    Notes = dto.Notes,
                    CreatedBy = currentUserId,
                    CreatedDate = DateTime.UtcNow
                };

               

                // Optional: persist PaymentAdjustment update if needed
                // await _paymentAdjustmentService.UpdatePaymentAdjustmentAsync(paymentAdjustment);

                // Insert OT slab
                var newId = await _repository.CreateOTRateSlabAsync(model);

                // Build response
                var response = new OTRateSlabMasterResponse
                {
                    OTRateSlabId = newId,
                    CompanyId = companyId,
                    ComplianceId = model.ComplianceId,
                    FromHours = model.FromHours,
                    ToHours = model.ToHours,
                    RatePerHour = model.RatePerHour,
                    RateType = model.RateType,
                    MultiplierValue = model.MultiplierValue,
                    GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                    EffectiveFrom = model.EffectiveFrom,
                    EffectiveTo = model.EffectiveTo,
                    PaymentAdjustmentId = model.PaymentAdjustmentId,
                    OverflowHandlingType = model.OverflowHandlingType,
                    OverflowPolicyId = model.OverflowPolicyId,
                    OverflowFormula = model.OverflowFormula,
                    IncludeOverflowInPayroll = model.IncludeOverflowInPayroll,
                    CalculationFormula = model.CalculationFormula,
                    AdditionalMetadataJson = model.AdditionalMetadataJson,
                    IsEnabled = model.IsEnabled,
                    MaxOTHours = model.MaxOTHours ?? 0,
                    Notes = model.Notes,
                    CreatedBy = model.CreatedBy,
                    CreatedOn = model.CreatedDate,
                    UpdatedBy = null,
                    UpdatedOn = null
                };

                return response;
            }
            catch (UnauthorizedAccessException uaEx)
            {
                throw new Exception("Unauthorized access: " + uaEx.Message, uaEx);
            }
            catch (ArgumentException argEx)
            {
                throw new Exception("Validation error: " + argEx.Message, argEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating OT Rate Slab: " + ex.Message, ex);
            }
        }



        public async Task<OTRateSlabMasterResponse> UpdateOTRateSlabAsync(int id, OTRateSlabMasterRequest dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            try
            {
                // ✅ Get current context
                int companyId = GetCurrentCompanyId();
                int currentUserId = GetCurrentUserId();

                // 🔹 Full validation
                if (id <= 0) throw new ArgumentException("Invalid OT Rate Slab ID.");
                if (dto.ComplianceId <= 0) throw new ArgumentException("ComplianceId is required.");
                if (dto.FromHours < 0) throw new ArgumentException("FromHours must be non-negative.");
                if (dto.ToHours <= 0 || dto.ToHours < dto.FromHours)
                    throw new ArgumentException("ToHours must be greater than FromHours.");
                if (dto.RatePerHour <= 0) throw new ArgumentException("RatePerHour must be greater than zero.");
                if (string.IsNullOrEmpty(dto.RateType)) throw new ArgumentException("RateType is required.");

                // Fetch PaymentAdjustment
                var paymentAdjustment = await _paymentAdjustmentService.GetPaymentAdjustmentByIdAsync(dto.PaymentAdjustmentId);
                if (paymentAdjustment == null)
                    throw new ArgumentException("Invalid Payment Adjustment Id.");
                // Map DTO → Model
                var model = new OTRateSlabMaster
                {
                    OTRateSlabId = id,
                    CompanyId = companyId,                // SaaS company scoping
                    ComplianceId = dto.ComplianceId,
                    FromHours = dto.FromHours,
                    ToHours = dto.ToHours,
                    RatePerHour = dto.RatePerHour,
                    RateType = dto.RateType,
                    MultiplierValue = dto.MultiplierValue,
                    GraceMinutesBeforeOT = dto.GraceMinutesBeforeOT,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = dto.EffectiveTo,
                   PaymentAdjustmentId=dto.PaymentAdjustmentId,
                    CalculationFormula = dto.CalculationFormula,
                    AdditionalMetadataJson = dto.AdditionalMetadataJson,
                    IsEnabled = dto.IsEnabled,
                    MaxOTHours = dto.MaxOTHours,
                    OverflowHandlingType = paymentAdjustment.PaymentType,
                    OverflowPolicyId = paymentAdjustment.PaymentAdjustmentId,
                    OverflowFormula = paymentAdjustment.CalculationFormula,
                    IncludeOverflowInPayroll = dto.IncludeOverflowInPayroll,
                    Notes = dto.Notes,
                    UpdatedBy = currentUserId,
                    UpdatedDate = DateTime.UtcNow
                };

                // Call repository
                var (dbId, status) = await _repository.UpdateOTRateSlabAsync(model);

                if (status == "NOT_FOUND")
                    return null;

                // Build response manually
                var response = new OTRateSlabMasterResponse
                {
                    OTRateSlabId = dbId,
                    CompanyId = companyId,
                    ComplianceId = model.ComplianceId,
                    FromHours = model.FromHours,
                    ToHours = model.ToHours,
                    RatePerHour = model.RatePerHour,
                    RateType = model.RateType,
                    MultiplierValue = model.MultiplierValue,
                    GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                    EffectiveFrom = model.EffectiveFrom,
                    EffectiveTo = model.EffectiveTo,
                   PaymentAdjustmentId=model.PaymentAdjustmentId,
                    CalculationFormula = model.CalculationFormula,
                    AdditionalMetadataJson = model.AdditionalMetadataJson,
                    IsEnabled = model.IsEnabled,
                    MaxOTHours = model.MaxOTHours ?? 0,
                    OverflowHandlingType = model.OverflowHandlingType,
                    OverflowPolicyId = model.OverflowPolicyId,
                    OverflowFormula = model.OverflowFormula,
                    IncludeOverflowInPayroll = model.IncludeOverflowInPayroll,
                    Notes = model.Notes,
                    UpdatedBy = currentUserId,
                    UpdatedOn = model.UpdatedDate
                };

                return response;
            }
            catch (UnauthorizedAccessException uaEx)
            {
                throw new Exception("Unauthorized access: " + uaEx.Message, uaEx);
            }
            catch (ArgumentException argEx)
            {
                throw new Exception("Validation error: " + argEx.Message, argEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating OT Rate Slab with ID {id}: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<OTRateSlabMasterResponse>> GetAllOTRateSlabsAsync()
        {
            try
            {
                // ✅ Get current company context
                int companyId = GetCurrentCompanyId();

                // Fetch slabs for this company only
                var slabs = await _repository.GetAllOTRateSlabsAsync(companyId);

                // Map to response DTOs
                return slabs.Select(MapToResponse).ToList();
            }
            catch (UnauthorizedAccessException uaEx)
            {
                throw new Exception("Unauthorized access: " + uaEx.Message, uaEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching OT Rate Slabs: " + ex.Message, ex);
            }
        }

        public async Task<OTRateSlabMasterResponse?> GetOTRateSlabByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid OT Rate Slab ID.");

            try
            {
                // ✅ Get current company context
                int companyId = GetCurrentCompanyId();

                // Fetch slab scoped to company
                var slab = await _repository.GetOTRateSlabByIdAsync(id, companyId);

                return slab == null ? null : MapToResponse(slab);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                throw new Exception("Unauthorized access: " + uaEx.Message, uaEx);
            }
            catch (ArgumentException argEx)
            {
                throw new Exception("Validation error: " + argEx.Message, argEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching OT Rate Slab with ID {id}: " + ex.Message, ex);
            }
        }


      
        private OTRateSlabMasterResponse MapToResponse(OTRateSlabMaster model)
        {
            if (model == null) return null;

            return new OTRateSlabMasterResponse
            {
                OTRateSlabId = model.OTRateSlabId,
                CompanyId = model.CompanyId,
                ComplianceId = model.ComplianceId,
                FromHours = model.FromHours,
                ToHours = model.ToHours,
                RatePerHour = model.RatePerHour,
                RateType = model.RateType,
                MultiplierValue = model.MultiplierValue,
                GraceMinutesBeforeOT = model.GraceMinutesBeforeOT,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
              PaymentAdjustmentId=model.PaymentAdjustmentId,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                IsEnabled = model.IsEnabled,
                Notes = model.Notes,

                // Audit fields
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
