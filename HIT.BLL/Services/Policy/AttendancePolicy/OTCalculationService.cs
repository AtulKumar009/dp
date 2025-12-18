
using DocumentFormat.OpenXml.Bibliography;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Services.Policy.Compliance;
using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.OT;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Models;
using HIT.DAL.Models.Policy.Compliance;
using HIT.DAL.Models.SalaryCalculation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Stripe.Tax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.AttendancePolicy
{
    public class OTCalculationService : IOTCalculationService
    {
        private readonly IOTCalculationRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IAttendanceRecordService _attendanceRecordService;
        private readonly IOTRateSlabMasterService _oTRateSlabMasterService; 
        private readonly ISalaryRepository _salaryRepository;
        private readonly ILogger<OTCalculationService> _logger;
        private readonly IEmployeeAttendancePolicyService _employeeAttendancePolicyService;
        private readonly IEmployeeSalaryRepository _employeeSalaryRepository;
        private readonly IAttendancePolicyService _attendancePolicyService1;
        private readonly IAttendancePolicyRepository _attendancePolicyRepository;
        private readonly IPaymentAdjustmentService _paymentAdjustmentService;
        private readonly ICalculatedSalaryRepository _calculatedSalaryRepository;

        public OTCalculationService(
            IOTCalculationRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
           IAttendancePolicyService attendancePolicyService,
            IAttendanceRecordService attendanceRecordService,
            IOTRateSlabMasterService oTRateSlabMasterService,
            ISalaryRepository salaryRepository,
            IEmployeeAttendancePolicyService employeeAttendancePolicyService,
            IEmployeeSalaryRepository employeeSalaryRepository,
            IAttendancePolicyRepository attendancePolicyRepository,
            IPaymentAdjustmentService paymentAdjustmentService,
            ICalculatedSalaryRepository calculatedSalaryRepository,
            ILogger<OTCalculationService> logger)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _attendanceRecordService = attendanceRecordService;
            _oTRateSlabMasterService = oTRateSlabMasterService;
            _salaryRepository = salaryRepository;
            _logger = logger;
            _employeeAttendancePolicyService = employeeAttendancePolicyService;
            _employeeSalaryRepository = employeeSalaryRepository;
            _attendancePolicyService1 = attendancePolicyService;
            _attendancePolicyRepository = attendancePolicyRepository;
            _paymentAdjustmentService = paymentAdjustmentService;
            _calculatedSalaryRepository = calculatedSalaryRepository;
        }
        public async Task<OTCalculationResponse> CreateOTCalculationAsync(OTCalculationRequest dto)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                _logger.LogInformation("[OT] Start CreateOTCalculationAsync for AttendanceRecordId={AttendanceId}, UserId={UserId}", dto.AttendanceRecordId, userId);

                // Fetch attendance
                var attendance = await _attendanceRecordService.GetAttendanceRecordByIdAsync(dto.AttendanceRecordId);
                if (attendance == null)
                {
                    _logger.LogWarning("[OT] Attendance record not found for AttendanceRecordId={AttendanceId}", dto.AttendanceRecordId);
                    return new OTCalculationResponse { Success = false, Message = "Attendance record not found." };
                }

                double attendanceOTHours = (attendance.ShiftSegments?.Sum(s => s.OTMinutes ?? 0) ?? 0) / 60.0;

                // Get active policy
                var policyDto = new EmployeeActivePolicyRequestDto { EmployeeId = attendance.EmployeeId };
                int? activePolicyId = await _employeeAttendancePolicyService.GetActivePolicyIdForEmployeeAsync(policyDto);
                var policy = await _attendancePolicyRepository.GetAttendecPolicyByIdAsync((int)activePolicyId, companyId);

                int bonusPaymentAdjustmentId = policy?.BonusPolicyIds?.FirstOrDefault() ?? 0;
                int? shiftId = attendance.ShiftSegments?.FirstOrDefault()?.ShiftId;

                // Fetch and filter slabs
                var slabs = await _oTRateSlabMasterService.GetAllOTRateSlabsAsync();
                var filteredSlabs = slabs
                    .Where(s => s.IsEnabled && s.EffectiveFrom <= attendance.AttendanceDate && (s.EffectiveTo == null || s.EffectiveTo >= attendance.AttendanceDate))
                    .OrderBy(s => s.FromHours)
                    .ToList();

                if (!filteredSlabs.Any())
                {
                    _logger.LogWarning("[OT] No active OT rate slabs found for AttendanceDate={AttendanceDate}", attendance.AttendanceDate);
                    return new OTCalculationResponse { Success = false, Message = "No active OT rate slabs found for this date." };
                }

                // Select applicable slab
                var applicableSlabs = filteredSlabs
                    .Where(s => (double)attendanceOTHours >= (double)s.FromHours && (double)attendanceOTHours <= (double)s.ToHours)
                    .ToList();

                if (!applicableSlabs.Any())
                {
                    applicableSlabs = filteredSlabs
                        .Where(s => (double)s.FromHours <= attendanceOTHours)
                        .OrderByDescending(s => (double)s.FromHours)
                        .Take(1)
                        .ToList();

                    if (!applicableSlabs.Any())
                    {
                        _logger.LogWarning("[OT] No OT slab matches the attendance hours for AttendanceRecordId={AttendanceId}", dto.AttendanceRecordId);
                        return new OTCalculationResponse { Success = false, Message = "No OT slab matches the attendance hours." };
                    }
                }

                var slabToUse = applicableSlabs.First();
                var slabDto = new OTRateSlabMasterResponse
                {
                    OTRateSlabId = slabToUse.OTRateSlabId,
                    FromHours = (decimal)slabToUse.FromHours,
                    ToHours = (decimal)slabToUse.ToHours,
                    MaxOTHours = slabToUse.MaxOTHours ?? 0,
                    RatePerHour = slabToUse.RatePerHour,
                    RateType = slabToUse.RateType,
                    MultiplierValue = slabToUse.MultiplierValue,
                    OverflowHandlingType = slabToUse.OverflowHandlingType
                };

                double maxOTHours = (double)(slabToUse.MaxOTHours ?? 0);
                decimal otRatePerHour = slabToUse.RatePerHour;

                // Calculate OT with adjustments
                var (allowedOTHours, extraOTHours, allowedOTAmount, extraOTAmount) =
                    CalculateOTWithAdjustment(attendanceOTHours, maxOTHours, otRatePerHour, slabToUse.OverflowHandlingType, slabToUse.MultiplierValue);

                var employee = await _employeeSalaryRepository.GetSalaryByEmployeeId(attendance.EmployeeId, companyId);
                decimal basicSalary = employee?.BasicSalary ?? 0m;

                // Bonus adjustment
                decimal paymentAdjustmentAmount = 0;
                if (extraOTHours > 0 && bonusPaymentAdjustmentId > 0)
                {
                    var bonusAdjustment = await _paymentAdjustmentService.GetPaymentAdjustmentByIdAsync(bonusPaymentAdjustmentId);
                    if (bonusAdjustment != null && !string.IsNullOrWhiteSpace(bonusAdjustment.CalculationFormula))
                    {
                        string formula = bonusAdjustment.CalculationFormula.Replace("BASIC", basicSalary.ToString());
                        decimal formulaPerHour = 0;
                        if (formula.Contains("*"))
                        {
                            var parts = formula.Split('*').Select(s => s.Trim()).ToArray();
                            decimal val1 = decimal.Parse(parts[0]);
                            decimal val2 = decimal.Parse(parts[1]);
                            formulaPerHour = val1 * val2;
                        }
                        paymentAdjustmentAmount = Math.Min(formulaPerHour * (decimal)extraOTHours, bonusAdjustment.MaxAllowedAmount);
                    }
                    else
                    {
                        paymentAdjustmentAmount = otRatePerHour * (decimal)extraOTHours;
                    }
                }

                decimal totalOTAmount = allowedOTAmount + paymentAdjustmentAmount;

                // Adjusted OT based on policy
                OTAdjustedValues adjusted = await GetAdjustedOTFromPolicy(allowedOTHours, totalOTAmount, slabDto, basicSalary);

                // Map to entity
                var entity = new OTCalculation
                {
                    EmployeeId = attendance.EmployeeId,
                    AttendanceRecordId = attendance.AttendanceRecordId,
                    AttendanceDate = attendance.AttendanceDate,
                    CompanyId = companyId,
                    OTMinutes = (int)(allowedOTHours * 60),
                    OTAmount = allowedOTAmount,
                    AdjustedOTMinutes = (int)(adjusted.OTHours * 60),
                    AdjustedOTAmount = adjusted.OTAmount,
                    AdjustmentApplied = adjusted.OTAmount != allowedOTAmount || adjusted.OTHours != allowedOTHours,
                    MaxOTHours = adjusted.MaxOTHours,
                    MaxOTAmount = adjusted.MaxOTAmount,
                    OTRateSlabId = slabToUse.OTRateSlabId,
                    OTRatePerHour = otRatePerHour,
                    OTMultiplier = slabToUse.MultiplierValue ?? 1m,
                    OTRateType = slabToUse.RateType,
                    Notes = adjusted.Notes,
                    OverflowHours = (decimal?)extraOTHours,
                    OverflowAmount = paymentAdjustmentAmount,
                    OverflowHandlingType = slabToUse.OverflowHandlingType,
                    PaymentAdjustmentId = bonusPaymentAdjustmentId,
                    ShiftId = shiftId,
                    PolicyId = activePolicyId,
                    IsHolidayOT = attendance.IsHoliday,
                    IsWeekendOT = attendance.IsWeekend,
                    IsApproved = false,
                    IsProcessedToSalary = false,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now
                };

                // Insert or update OT
                var otCalculationEntity = await InsertOrUpdateOTAsync(entity, adjusted, paymentAdjustmentAmount);

                _logger.LogInformation("[OT] OT calculation processed successfully for AttendanceRecordId={AttendanceId}, OTCalculationId={OTId}", dto.AttendanceRecordId, otCalculationEntity.OTCalculationId);

                return otCalculationEntity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error in CreateOTCalculationAsync for AttendanceRecordId={AttendanceId}", dto.AttendanceRecordId);
                return new OTCalculationResponse
                {
                    Success = false,
                    Message = "An error occurred while calculating OT. Please contact HR/Payroll."
                };
            }
        }




        private double GetTotalMonthlyOTHours(IEnumerable<OTCalculation> monthlyOT)
        {
            return monthlyOT.Sum(x => x.OTMinutes) / 60.0;
        }
        private async Task<OTCalculationResponse> InsertOrUpdateOTAsync(
     OTCalculation entity,
     OTAdjustedValues adjusted,
     decimal specialAllowance)
        {
            // 1️⃣ Fetch existing OT
            var existing = await _repository.GetOTByEmployeeAndDateAsync(
                entity.EmployeeId,
                entity.AttendanceDate,
                entity.AttendanceRecordId,
                entity.CompanyId
            );

            // Compute adjusted & overflow safely
            entity.AdjustedOTMinutes = (int?)(adjusted.OTHours * 60);
            entity.AdjustedOTAmount = adjusted.OTAmount;

            // Explicit cast from double → decimal
            entity.OverflowHours = (decimal?)Math.Max(0, (decimal)(entity.OTMinutes / 60.0) - (decimal)adjusted.OTHours);
            entity.OverflowAmount = adjusted.OverflowAmount ?? 0m;

            if (existing != null)
            {
                // 🔥 Update existing OT
                existing.OTMinutes = entity.OTMinutes;
                existing.OTAmount = entity.OTAmount;

                existing.AdjustedOTMinutes = entity.AdjustedOTMinutes;
                existing.AdjustedOTAmount = entity.AdjustedOTAmount;

                existing.OverflowHours = entity.OverflowHours;
                existing.OverflowAmount = entity.OverflowAmount;

                existing.OTRateSlabId = entity.OTRateSlabId;
                existing.OTRateType = entity.OTRateType;
                existing.Notes = entity.Notes;

                existing.UpdatedBy = GetCurrentUserId();
                existing.UpdatedOn = DateTime.Now;

                await _repository.UpdateOTCalculationAsync(existing);
                entity = existing;
            }
            else
            {
                // ➕ Insert new OT
                entity.CreatedBy = GetCurrentUserId();
                entity.CreatedOn = DateTime.Now;

                var newId = await _repository.CreateOTCalculationRepositoryAsync(entity);
                entity.OTCalculationId = newId;
            }

            // 2️⃣ Calculate overflow & bonus
            double actualOTHours = (double)(entity.OTMinutes / 60.0);
            double policyOTHours = adjusted.OTHours;
            double overflowHours = Math.Max(0, actualOTHours - policyOTHours);

            decimal cappedOTAmount = adjusted.OTAmount;
            decimal overflowAmount = adjusted.OverflowAmount ?? 0m;
            decimal bonus = cappedOTAmount + overflowAmount; // total bonus logic

            // 3️⃣ Update salary table
            await UpdateSalary(
                entity.EmployeeId,
                entity.AttendanceDate,
                actualOTHours,
                entity.OTRatePerHour.GetValueOrDefault(1m),
                entity.OTAmount,
                adjusted,
                specialAllowance
            );

            // 4️⃣ Update calculated/daily salary for reporting
            var calculatedSalary = await _calculatedSalaryRepository.GetByEmployeeMonthYearAsync(
                entity.EmployeeId,
                entity.AttendanceDate.Month,
                entity.AttendanceDate.Year,
                entity.CompanyId
            );

            if (calculatedSalary != null)
            {
                await _calculatedSalaryRepository.UpdateOTSummaryAsync(
                    calculatedSalary.CalculatedSalaryId,
                    (decimal)adjusted.OTHours,
                    adjusted.OTAmount,
                    specialAllowance, // optional: could replace with bonus if user selects
                    bonus,            // ensure bonus is stored separately
                    GetCurrentUserId()
                );
            }

            // 5️⃣ Map to response safely
            var response = MapToResponse(entity, entity.OTCalculationId, adjusted);
            return response;
        }

        private async Task<OTAdjustedValues> GetAdjustedOTFromPolicy(double actualHours, decimal actualAmount, OTRateSlabMasterResponse slab, decimal? basicSalary = null)
        {
            try
            {
                if (slab == null)
                {
                    _logger.LogWarning("[OT] Slab is null. Returning raw values. ActualHours={ActualHours}, ActualAmount={ActualAmount}", actualHours, actualAmount);
                    return new OTAdjustedValues
                    {
                        OTHours = actualHours,
                        OTAmount = actualAmount,
                        Notes = "No slab found",
                        MaxOTHours = (decimal)actualHours,
                        MaxOTAmount = actualAmount
                    };
                }

                _logger.LogInformation("[OT] Slab received: MaxOTHours={MaxOTHours}, RatePerHour={RatePerHour}, RateType={RateType}, OverflowHandlingType={OverflowHandlingType}, Multiplier={Multiplier}",
                    slab.MaxOTHours, slab.RatePerHour, slab.RateType, slab.OverflowHandlingType, slab.MultiplierValue);

                double maxHours = (double)(slab.MaxOTHours ?? (decimal)actualHours);
                double adjHours = Math.Min(actualHours, maxHours);

                decimal adjAmount = 0m;

                if ((slab.RateType ?? "Fixed").ToLower() == "percentage")
                {
                    if (!basicSalary.HasValue)
                        throw new Exception("BasicSalary required for Percentage-based OT slab.");

                    adjAmount = basicSalary.Value * (slab.RatePerHour / 100m) * (slab.MultiplierValue ?? 1m) * (decimal)adjHours;
                }
                else // Fixed or default
                {
                    adjAmount = (decimal)adjHours * slab.RatePerHour * (slab.MultiplierValue ?? 1m);
                }

                _logger.LogInformation("[OT] Adjusted OT Hours={AdjHours}, Adjusted OT Amount={AdjAmount}", adjHours, adjAmount);

                double excessHours = Math.Max(0, actualHours - maxHours);
                decimal excessAmount = 0m;

                if (excessHours > 0 && !string.IsNullOrEmpty(slab.OverflowHandlingType))
                {
                    switch (slab.OverflowHandlingType?.ToLower())
                    {
                        case "bonus":
                            excessAmount = (decimal)excessHours * slab.RatePerHour * (slab.MultiplierValue ?? 1m);
                            break;
                        case "paymentadjustment":
                            excessAmount = (decimal)excessHours * slab.RatePerHour;
                            break;
                    }
                    _logger.LogInformation("[OT] Overflow detected: Hours={ExcessHours}, Amount={ExcessAmount}", excessHours, excessAmount);
                }

                return new OTAdjustedValues
                {
                    OTHours = adjHours,
                    OTAmount = adjAmount,
                    MaxOTHours = (decimal)maxHours,
                    MaxOTAmount = adjAmount,
                    OverflowAmount = excessAmount,
                    OTRateType = slab.RateType ?? "Fixed",
                    OTMultiplier = slab.MultiplierValue ?? 1m,
                    Notes = "Adjusted per OT policy"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error adjusting OT policy logic. ActualHours={ActualHours}, ActualAmount={ActualAmount}, Slab={Slab}", actualHours, actualAmount, slab);
                return new OTAdjustedValues
                {
                    OTHours = actualHours,
                    OTAmount = actualAmount,
                    MaxOTHours = (decimal)actualHours,
                    MaxOTAmount = actualAmount,
                    Notes = "Adjustment failed"
                };
            }
        }

        private (double allowedOTHours, double extraOTHours, decimal allowedOTAmount, decimal extraOTAmount)
      CalculateOTWithAdjustment(double actualOTHours, double maxOTHours, decimal ratePerHour, string? overflowHandlingType, decimal? multiplier)
        {
            // Determine allowed and extra OT hours
            double allowedOTHours = Math.Min(actualOTHours, maxOTHours);
            double extraOTHours = Math.Max(0, actualOTHours - maxOTHours);

            // Base OT amount
            decimal allowedOTAmount = (decimal)allowedOTHours * ratePerHour;
            decimal extraOTAmount = 0m;

            // Handle overflow OT
            if (extraOTHours > 0 && !string.IsNullOrEmpty(overflowHandlingType))
            {
                overflowHandlingType = overflowHandlingType.ToLowerInvariant();
                extraOTAmount = overflowHandlingType switch
                {
                    "bonus" => (decimal)extraOTHours * ratePerHour * (multiplier ?? 1m),
                    "paymentadjustment" => (decimal)extraOTHours * ratePerHour,
                    _ => 0m
                };
            }

            _logger.LogInformation(
                "[OT] Calculated OT: Allowed={AllowedHours}, Extra={ExtraHours}, AllowedAmt={AllowedAmt}, ExtraAmt={ExtraAmt}, OverflowType={HandlingType}",
                allowedOTHours, extraOTHours, allowedOTAmount, extraOTAmount, overflowHandlingType ?? "None"
            );

            return (allowedOTHours, extraOTHours, allowedOTAmount, extraOTAmount);
        }


        public async Task<OTCalculationResponse?> GetRawOTByAttendanceAsync(int attendanceRecordId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                string role = GetCurrentUserRole();

                _logger.LogInformation("[OT] Fetching raw OT for AttendanceRecordId={AttendanceId}, Role={Role}", attendanceRecordId, role);

                // ✅ Only SuperAdmin can access raw OT endpoint
                if (!string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("[OT] Unauthorized raw OT access attempt by Role={Role}", role);
                    return new OTCalculationResponse
                    {
                        Success = false,
                        Message = "Access denied. Only SuperAdmin can view raw OT data."
                    };
                }

                // Fetch OTCalculation + slab
                var entity = await _repository.GetOTCalculationByAttendanceIdAsync(attendanceRecordId, companyId);
                if (entity == null)
                {
                    _logger.LogWarning("[OT] No OTCalculation found for AttendanceRecordId={AttendanceId}", attendanceRecordId);
                    return null;
                }

                _logger.LogInformation("[OT] OTCalculation fetched. EmployeeId={EmployeeId}, OTMinutes={OTMinutes}, OTAmount={OTAmount}",
                    entity.EmployeeId, entity.OTMinutes, entity.OTAmount);

                // Map adjusted OT values safely from DB
                var adjusted = new OTAdjustedValues
                {
                    OTHours = entity.AdjustedOTMinutes.HasValue ? entity.AdjustedOTMinutes.Value / 60.0 : entity.OTMinutes / 60.0,
                    OTAmount = entity.AdjustedOTAmount ?? entity.OTAmount,
                    MaxOTHours = entity.MaxOTHours,
                    MaxOTAmount = entity.MaxOTAmount ?? entity.OTAmount,
                    OTRateType = entity.OTRateType,
                    OTMultiplier = entity.OTMultiplier ?? 1m,
                    OverflowAmount = entity.OverflowAmount,
                    Notes = entity.Notes
                };

                return MapToResponse(entity, entity.OTCalculationId, adjusted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error fetching raw OT for AttendanceRecordId={AttendanceId}", attendanceRecordId);
                return null;
            }
        }

        public async Task<OTCalculationResponse?> GetAdjustedOTByAttendanceAsync(int attendanceRecordId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                string role = GetCurrentUserRole();

                _logger.LogInformation("[OT] Fetching adjusted OT for AttendanceRecordId={AttendanceId}, Role={Role}", attendanceRecordId, role);

                var entity = await _repository.GetOTCalculationByAttendanceIdAsync(attendanceRecordId, companyId);
                if (entity == null)
                {
                    _logger.LogWarning("[OT] Adjusted OT not found for AttendanceRecordId={AttendanceId}", attendanceRecordId);
                    return null;
                }

                // Use adjusted OT if available, else fallback to raw OT
                double actualOTHours = entity.AdjustedOTMinutes.HasValue ? entity.AdjustedOTMinutes.Value / 60.0 : entity.OTMinutes / 60.0;
                decimal actualOTAmount = entity.AdjustedOTAmount ?? entity.OTAmount;

                // Map slab fields
                var slab = new OTRateSlabMasterResponse
                {
                    MaxOTHours = entity.MaxOTHours ?? 0,
                    RatePerHour = (decimal)entity.OTRatePerHour,
                    RateType = entity.OTRateType ?? "Fixed",
                    MultiplierValue = entity.OTMultiplier
                };

                // Get adjusted OT using policy
                var adjusted = await GetAdjustedOTFromPolicy(actualOTHours, actualOTAmount, slab);

                return MapToResponse(entity, entity.OTCalculationId, adjusted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error fetching adjusted OT for AttendanceRecordId={AttendanceId}", attendanceRecordId);
                return null;
            }
        }

        public async Task<IEnumerable<OTCalculationResponse>> GetAllOTCalculationsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var all = await _repository.GetAllOTCalculationsAsync(companyId);

                var results = new List<OTCalculationResponse>();

                foreach (var e in all)
                {
                    double actualOTHours = e.AdjustedOTMinutes.HasValue ? e.AdjustedOTMinutes.Value / 60.0 : e.OTMinutes / 60.0;
                    decimal actualOTAmount = e.AdjustedOTAmount ?? e.OTAmount;

                    var slab = new OTRateSlabMasterResponse
                    {
                        MaxOTHours = e.MaxOTHours ?? 0,
                        RatePerHour = (decimal)e.OTRatePerHour,
                        RateType = e.OTRateType,
                        MultiplierValue = e.OTMultiplier
                    };

                    var adjusted = await GetAdjustedOTFromPolicy(actualOTHours, actualOTAmount, slab);

                    results.Add(MapToResponse(e, e.OTCalculationId, adjusted));
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error fetching all OT calculations");
                return new List<OTCalculationResponse>();
            }
        }

        public async Task<OTCalculationResponse> GetOTCalculationByAttendanceAsync(int attendanceRecordId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var entity = await _repository.GetOTCalculationByAttendanceIdAsync(attendanceRecordId, companyId);
                if (entity == null)
                {
                    _logger.LogWarning("[OT] OT calculation not found for AttendanceRecordId={AttendanceId}", attendanceRecordId);
                    throw new Exception("OT Calculation not found");
                }

                double actualOTHours = entity.AdjustedOTMinutes.HasValue ? entity.AdjustedOTMinutes.Value / 60.0 : entity.OTMinutes / 60.0;
                decimal actualOTAmount = entity.AdjustedOTAmount ?? entity.OTAmount;

                var slab = new OTRateSlabMasterResponse
                {
                    MaxOTHours = entity.MaxOTHours ?? 0,
                    RatePerHour = (decimal)entity.OTRatePerHour,
                    RateType = entity.OTRateType,
                    MultiplierValue = entity.OTMultiplier
                };

                var adjusted = await GetAdjustedOTFromPolicy(actualOTHours, actualOTAmount, slab);

                return MapToResponse(entity, entity.OTCalculationId, adjusted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error fetching OT calculation for AttendanceRecordId={AttendanceId}", attendanceRecordId);
                throw;
            }
        }

        public async Task<IEnumerable<OTCalculationResponse>> GetOTByEmployeeAndMonthAsync(int employeeId, int month, int year)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var entities = await _repository.GetOTCalculationsByEmployeeAndMonthAsync(employeeId, month, year, companyId);

                var results = new List<OTCalculationResponse>();

                foreach (var e in entities)
                {
                    double actualOTHours = e.AdjustedOTMinutes.HasValue ? e.AdjustedOTMinutes.Value / 60.0 : e.OTMinutes / 60.0;
                    decimal actualOTAmount = e.AdjustedOTAmount ?? e.OTAmount;

                    var slab = new OTRateSlabMasterResponse
                    {
                        MaxOTHours = e.MaxOTHours ?? 0,
                        RatePerHour = (decimal)e.OTRatePerHour,
                        RateType = e.OTRateType,
                        MultiplierValue = e.OTMultiplier
                    };

                    var adjusted = await GetAdjustedOTFromPolicy(actualOTHours, actualOTAmount, slab);

                    results.Add(MapToResponse(e, e.OTCalculationId, adjusted));
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error fetching OT for EmployeeId={EmployeeId}, Month={Month}/{Year}", employeeId, month, year);
                return new List<OTCalculationResponse>();
            }
        }

        private async Task UpdateSalary(int empId, DateTime date, double otHours, decimal otRate, decimal otAmount, OTAdjustedValues adjusted, decimal specialAllowance)
        {
            try
            {
                var salaries = await _salaryRepository.GetSalaryByEmployeeAsync(empId, date.Year, date.Month);
                var salaryRecord = salaries.FirstOrDefault();
                if (salaryRecord == null)
                {
                    _logger.LogWarning("[OT] Salary record not found for EmployeeId={EmployeeId}, Month={Month}/{Year}", empId, date.Month, date.Year);
                    return;
                }

                decimal cappedOTAmount = adjusted.OTAmount;
                decimal overflowAmount = adjusted.OverflowAmount ?? 0m;

                double actualOTHours = otHours;
                double policyOTHours = adjusted.OTHours;
                double overflowHours = Math.Max(0, actualOTHours - policyOTHours);

                // Calculate bonus based on adjusted OT + overflow (or your business logic)
                decimal bonus = cappedOTAmount + overflowAmount;

                await _salaryRepository.UpdateOTFieldsAsync(
                    salaryRecord.SalaryId,
                    (decimal)otHours,
                    otRate,
                    otAmount,
                    specialAllowance,
                    (decimal)adjusted.OTHours,
                    cappedOTAmount,
                    (decimal)overflowHours,
                    overflowAmount,
                    bonus // new bonus parameter
                );

                _logger.LogInformation("[DEBUG][UpdateSalary] SalaryId={SalaryId}, otHours={otHours}, otRate={otRate}, otAmount={otAmount}, specialAllowance={specialAllowance}, adjustedOTHours={adjusted.OTHours}, cappedOTAmount={cappedOTAmount}, overflowHours={overflowHours}, overflowAmount={overflowAmount}, bonus={bonus}",
                    salaryRecord.SalaryId, otHours, otRate, otAmount, specialAllowance, adjusted.OTHours, cappedOTAmount, overflowHours, overflowAmount, bonus);

                _logger.LogInformation("[OT] Salary updated with OT for EmployeeId={EmployeeId}, Month={Month}/{Year}. CappedOT={CappedOT}, Overflow={Overflow}, Bonus={Bonus}",
                    empId, date.Month, date.Year, cappedOTAmount, overflowAmount, bonus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Failed to update salary for EmployeeId={EmployeeId}", empId);
                throw;
            }
        }


        private OTCalculationResponse MapToResponse(OTCalculation entity, int newId, OTAdjustedValues adjusted)
        {
            decimal ratePerHour = entity.OTRatePerHour.GetValueOrDefault(1m); // ✅ Safe nullable handling

            decimal? overflowHours = null;
            if (adjusted.OverflowAmount.HasValue && ratePerHour > 0)
            {
                overflowHours = adjusted.OverflowAmount.Value / ratePerHour;
            }

            string currentRole = GetCurrentUserRole();

            // Build base response
            var response = new OTCalculationResponse
            {
                OTCalculationId = newId,
                EmployeeId = entity.EmployeeId,
                AttendanceRecordId = entity.AttendanceRecordId,
                AttendanceDate = entity.AttendanceDate,
                CompanyId = entity.CompanyId,

                OTRateType = adjusted.OTRateType,
                OTRatePerHour = ratePerHour,
                OTMultiplier = adjusted.OTMultiplier,

                OTRateSlabId = entity.OTRateSlabId,
                AdjustmentApplied = entity.AdjustmentApplied,
                ShiftId = entity.ShiftId,
                PolicyId = entity.PolicyId,
                OverflowHandlingType = entity.OverflowHandlingType,

                CreatedBy = entity.CreatedBy,
                CreatedOn = entity.CreatedOn,

                Success = true,
                Message = "OT Calculation successful"
            };

            // 🔒 Role-based visibility
            if (string.Equals(currentRole, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                response.OTMinutes = entity.OTMinutes;
                response.OTAmount = entity.OTAmount;
                response.AdjustedOTMinutes = (int?)(adjusted.OTHours * 60);
                response.AdjustedOTAmount = adjusted.OTAmount;
                response.MaxOTHours = adjusted.MaxOTHours;
                response.MaxOTAmount = adjusted.MaxOTAmount;
                response.OverflowAmount = adjusted.OverflowAmount;
                response.OverflowHours = overflowHours;
                response.Notes = adjusted.Notes;
            }
            else
            {
                response.OTMinutes = (int)Math.Round(adjusted.OTHours * 60);
                response.OTAmount = adjusted.OTAmount;

                response.AdjustedOTMinutes = null;
                response.AdjustedOTAmount = null;
                response.MaxOTHours = null;
                response.MaxOTAmount = null;
                response.OverflowAmount = null;
                response.OverflowHours = null;
                response.Notes = "OT calculated as per company policy";

                response.OTRateSlab = null;
                response.OTRateSlabId = null;
                response.OTRateType = null;
                response.OTRatePerHour = 0;
                response.OTMultiplier = 0;
            }

            return response;
        }



        public int GetCurrentCompanyId()
        {
            try
            {
                var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
                if (!companyId.HasValue)
                    throw new UnauthorizedAccessException("Company context missing");

                return companyId.Value;
            }
            catch (Exception ex)
            {
                // Log if you have a logger
                throw new UnauthorizedAccessException($"Failed to get company context: {ex.Message}", ex);
            }
        }

        public int GetCurrentUserId()
        {
            try
            {
                var idClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(idClaim, out int id))
                    throw new UnauthorizedAccessException("User context missing");

                return id;
            }
            catch (Exception ex)
            {
                throw new UnauthorizedAccessException($"Failed to get user context: {ex.Message}", ex);
            }
        }

        public string GetCurrentUserRole()
        {
            try
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user == null)
                    return "User"; // fallback if HttpContext is missing

                // Try common role claim keys
                var roleClaim = user.FindFirst(ClaimTypes.Role)
                                ?? user.FindFirst("role")
                                ?? user.FindFirst("Role");

                if (roleClaim == null)
                    return "User"; // fallback if no role claim found

                // Normalize casing to handle "superadmin", "SuperAdmin", etc.
                string role = roleClaim.Value.Trim().ToLowerInvariant();

                return role switch
                {
                    "superadmin" => "SuperAdmin",
                    "admin" => "Admin",
                    _ => "User"
                };
            }
            catch
            {
                return "User"; // safest fallback
            }
        }
    }
}
