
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
                string role = GetCurrentUserRole();

                var attendance = await _attendanceRecordService.GetAttendanceRecordByIdAsync(dto.AttendanceRecordId);
                if (attendance == null)
                    throw new Exception("Attendance record not found.");

                double attendanceOTHours = (attendance.ShiftSegments?.Sum(s => s.OTMinutes ?? 0) ?? 0) / 60.0;

                var policyDto = new EmployeeActivePolicyRequestDto { EmployeeId = attendance.EmployeeId };
                int? activePolicyId = await _employeeAttendancePolicyService.GetActivePolicyIdForEmployeeAsync(policyDto);
                var policy = await _attendancePolicyRepository.GetAttendecPolicyByIdAsync((int)activePolicyId, companyId);

                int bonusPaymentAdjustmentId = policy?.BonusPolicyIds?.FirstOrDefault() ?? 0;
                int? shiftId = attendance.ShiftSegments?.FirstOrDefault()?.ShiftId;

                var slabs = await _oTRateSlabMasterService.GetAllOTRateSlabsAsync();
                var filteredSlabs = slabs
                    .Where(s => s.IsEnabled
                                && s.EffectiveFrom <= attendance.AttendanceDate
                                && (s.EffectiveTo == null || s.EffectiveTo >= attendance.AttendanceDate))
                    .OrderBy(s => s.FromHours)
                    .ToList();

                if (!filteredSlabs.Any())
                    throw new Exception("No active OT rate slabs found.");

                var applicableSlabs = filteredSlabs
                    .Where(s => (double)attendanceOTHours >= (double)s.FromHours
                                && (double)attendanceOTHours <= (double)s.ToHours)
                    .ToList();

                if (!applicableSlabs.Any())
                {
                    applicableSlabs = filteredSlabs
                        .Where(s => (double)s.FromHours <= attendanceOTHours)
                        .OrderByDescending(s => (double)s.FromHours)
                        .Take(1)
                        .ToList();

                    if (!applicableSlabs.Any())
                        throw new Exception("No OT slab matches the attendance hours.");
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

                var (allowedOTHours, extraOTHours, allowedOTAmount, extraOTAmount) =
                    CalculateOTWithAdjustment(
                        attendanceOTHours,
                        maxOTHours,
                        otRatePerHour,
                        slabToUse.OverflowHandlingType,
                        slabToUse.MultiplierValue
                    );

                var employee = await _employeeSalaryRepository.GetSalaryByEmployeeId(attendance.EmployeeId, companyId);
                decimal basicSalary = employee?.BasicSalary ?? 0m;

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

                OTAdjustedValues adjusted = await GetAdjustedOTFromPolicy(allowedOTHours, totalOTAmount, slabDto, basicSalary);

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
                    SalaryProcessId = null,
                    SalaryPeriod = null,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now
                };

                // Use helper to insert or update OT
                var otCalculationEntity = await InsertOrUpdateOTAsync(entity);

                await UpdateSalary(
                    attendance.EmployeeId,
                    attendance.AttendanceDate,
                    allowedOTHours,
                    otRatePerHour,
                    allowedOTAmount,
                    adjusted,
                    specialAllowance: paymentAdjustmentAmount
                );

                // 🔴 Updated CalculatedSalary logic for monthly OT
                int month = attendance.AttendanceDate.Month;
                int year = attendance.AttendanceDate.Year;

                // Get all OT for employee/month
                var monthlyOTs = await _repository.GetOTCalculationsByEmployeeAndMonthAsync(attendance.EmployeeId, month, year, companyId);
                decimal totalMonthlyOTAmount = monthlyOTs.Sum(x => x.OTAmount);
                decimal totalMonthlyOTHours = monthlyOTs.Sum(x => x.OTMinutes) / 60.0M;
                decimal totalPaymentAdjustmentAmount = monthlyOTs.Sum(x => x.OverflowAmount ?? 0);

                var calcSal = await _calculatedSalaryRepository.GetByEmployeeMonthYearAsync(attendance.EmployeeId, month, year, companyId);
                if (calcSal != null)
                {
                    // Update existing record with monthly OT
                    calcSal.OvertimeAmount = totalMonthlyOTAmount;
                    calcSal.OvertimeHours = totalMonthlyOTHours;
                    calcSal.OvertimeRate = otRatePerHour;
                    calcSal.SpecialAllowance = totalPaymentAdjustmentAmount;

                    calcSal.GrossEarnings =
                        calcSal.BasicSalary +
                        calcSal.HRA +
                        calcSal.ConveyanceAllowance +
                        calcSal.FixedAllowance +
                        calcSal.Bonus +
                        calcSal.Arrears +
                        calcSal.OvertimeAmount +
                        calcSal.LeaveEncashment +
                        calcSal.SpecialAllowance;

                    calcSal.TotalDeductions =
                        calcSal.PFEmployee +
                        calcSal.ESICEmployee +
                        calcSal.ProfessionalTax +
                        calcSal.TDS +
                        calcSal.LoanRepayment +
                        calcSal.OtherDeductions;

                    calcSal.NetSalary = calcSal.GrossEarnings - calcSal.TotalDeductions;
                    calcSal.UpdatedAt = DateTime.UtcNow;
                    calcSal.UpdatedBy = userId;

                    await _calculatedSalaryRepository.UpdateOTSummaryAsync(
                        calcSal.CalculatedSalaryId,
                        totalMonthlyOTHours,
                        totalMonthlyOTAmount,
                        totalPaymentAdjustmentAmount,
                        userId
                    );
                }
                else
                {
                    // Insert new record with monthly OT
                    var newCalcSal = new CalculatedSalary
                    {
                        EmployeeId = attendance.EmployeeId,
                        EmployeeCode = employee?.EmployeeCode ?? "",
                        EmployeeName = employee?.EmployeeName ?? "",
                        Month = month,
                        Year = year,
                        BasicSalary = basicSalary,
                        HRA = employee?.HRA ?? 0,
                        ConveyanceAllowance = employee?.ConveyanceAllowance ?? 0,
                        FixedAllowance = employee?.FixedAllowance ?? 0,
                        Bonus = 0,
                        Arrears = 0,
                        OvertimeHours = totalMonthlyOTHours,
                        OvertimeRate = otRatePerHour,
                        OvertimeAmount = totalMonthlyOTAmount,
                        LeaveEncashment = 0,
                        SpecialAllowance = totalPaymentAdjustmentAmount,
                        PFEmployee = 0,
                        ESICEmployee = 0,
                        ProfessionalTax = 0,
                        TDS = 0,
                        LoanRepayment = 0,
                        OtherDeductions = 0,
                        GrossEarnings = 0, // will set below
                        TotalDeductions = 0, // will set below
                        CompanyId = companyId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId,
                        StatusId = 1
                    };
                    newCalcSal.GrossEarnings =
                        newCalcSal.BasicSalary +
                        newCalcSal.HRA +
                        newCalcSal.ConveyanceAllowance +
                        newCalcSal.FixedAllowance +
                        newCalcSal.Bonus +
                        newCalcSal.Arrears +
                        newCalcSal.OvertimeAmount +
                        newCalcSal.LeaveEncashment +
                        newCalcSal.SpecialAllowance;
                    newCalcSal.TotalDeductions =
                        newCalcSal.PFEmployee +
                        newCalcSal.ESICEmployee +
                        newCalcSal.ProfessionalTax +
                        newCalcSal.TDS +
                        newCalcSal.LoanRepayment +
                        newCalcSal.OtherDeductions;
                    newCalcSal.NetSalary = newCalcSal.GrossEarnings - newCalcSal.TotalDeductions;

                    await _calculatedSalaryRepository.CreateCalculatedSalaryAsync(newCalcSal);
                }

                _logger.LogInformation("[DEBUG] Finished CreateOTCalculationAsync. OTCalculationId={OTId}", otCalculationEntity?.OTCalculationId ?? 0);

                // Map response based on updated or inserted entity
                return MapToResponse(otCalculationEntity, otCalculationEntity?.OTCalculationId ?? 0, adjusted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Error in CreateOTCalculationAsync for AttendanceRecordId={AttendanceId}", dto.AttendanceRecordId);
                return new OTCalculationResponse { Success = false, Message = $"Error calculating OT: {ex.Message}" };
            }
        }


        private double GetTotalMonthlyOTHours(IEnumerable<OTCalculation> monthlyOT)
        {
            return monthlyOT.Sum(x => x.OTMinutes) / 60.0;
        }
        private async Task<OTCalculation?> InsertOrUpdateOTAsync(OTCalculation entity)
        {
            var existing = await _repository.GetOTByEmployeeAndDateAsync(
                entity.EmployeeId,
                entity.AttendanceDate,
                entity.AttendanceRecordId,
                entity.CompanyId
            );

            if (existing != null)
            {
                // ✅ ADD new values to old!
                existing.OTMinutes += entity.OTMinutes;
                existing.OTAmount += entity.OTAmount;
                existing.AdjustedOTMinutes += entity.AdjustedOTMinutes;
                existing.AdjustedOTAmount += entity.AdjustedOTAmount;
                existing.OverflowHours = (existing.OverflowHours ?? 0) + (entity.OverflowHours ?? 0);
                existing.OverflowAmount = (existing.OverflowAmount ?? 0) + (entity.OverflowAmount ?? 0);

                // Other updates as needed
                existing.Notes = entity.Notes;
                existing.UpdatedBy = entity.CreatedBy;
                existing.UpdatedOn = DateTime.Now;

                await _repository.UpdateOTCalculationAsync(existing);
                return existing;
            }

            // If not exists, insert new
            var newId = await _repository.CreateOTCalculationRepositoryAsync(entity);
            entity.OTCalculationId = newId;
            return entity;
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
            double allowedOTHours = Math.Min(actualOTHours, maxOTHours);
            double extraOTHours = Math.Max(0, actualOTHours - maxOTHours);

            decimal allowedOTAmount = (decimal)allowedOTHours * ratePerHour;
            decimal extraOTAmount = 0m;

            if (extraOTHours > 0 && !string.IsNullOrEmpty(overflowHandlingType))
            {
                switch (overflowHandlingType.ToLower())
                {
                    case "bonus":
                        extraOTAmount = (decimal)extraOTHours * ratePerHour * (multiplier ?? 1m);
                        break;
                    case "paymentadjustment":
                        extraOTAmount = (decimal)extraOTHours * ratePerHour;
                        break;
                }
            }

            _logger.LogInformation("[OT] Calculated OT: Allowed={AllowedHours}, Extra={ExtraHours}, AllowedAmt={AllowedAmt}, ExtraAmt={ExtraAmt}, OverflowType={HandlingType}",
                allowedOTHours, extraOTHours, allowedOTAmount, extraOTAmount, overflowHandlingType ?? "None");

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

                await _salaryRepository.UpdateOTFieldsAsync(
                    salaryRecord.SalaryId,
                    (decimal)otHours,
                    otRate,
                    otAmount,
                    specialAllowance,
                    (decimal)adjusted.OTHours,
                    cappedOTAmount,
                    (decimal)overflowHours,
                    overflowAmount
                );
                _logger.LogInformation("[DEBUG][UpdateSalary] SalaryId={SalaryId}, otHours={otHours}, otRate={otRate}, otAmount={otAmount}, specialAllowance={specialAllowance}, adjustedOTHours={adjusted.OTHours}, cappedOTAmount={cappedOTAmount}, overflowHours={overflowHours}, overflowAmount={overflowAmount}",
    salaryRecord.SalaryId, otHours, otRate, otAmount, specialAllowance, adjusted.OTHours, cappedOTAmount, overflowHours, overflowAmount);

                _logger.LogInformation("[OT] Salary updated with OT for EmployeeId={EmployeeId}, Month={Month}/{Year}. CappedOT={CappedOT}, Overflow={Overflow}",
                    empId, date.Month, date.Year, cappedOTAmount, overflowAmount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[OT] Failed to update salary for EmployeeId={EmployeeId}", empId);
                throw;
            }
        }

        private OTCalculationResponse MapToResponse(OTCalculation entity, int newId, OTAdjustedValues adjusted)
        {
            decimal ratePerHour = (decimal)(entity.OTRatePerHour > 0 ? entity.OTRatePerHour : 1m);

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
                OTMultiplier = (decimal)entity.OTMultiplier,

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
                // ✅ SuperAdmin sees everything (raw + overflow)
                response.OTMinutes = entity.OTMinutes;
                response.OTAmount = entity.OTAmount;
                response.AdjustedOTMinutes = (int?)(adjusted.OTHours * 60);
                response.AdjustedOTAmount = adjusted.OTAmount;
                response.MaxOTHours = adjusted.MaxOTHours;
                response.MaxOTAmount = adjusted.MaxOTAmount;
                response.OverflowAmount = adjusted.OverflowAmount;
                response.OverflowHours = overflowHours;
                response.Notes = adjusted.Notes;

                _logger.LogInformation("[OT] SuperAdmin view: Full visibility for User={UserId}", GetCurrentUserId());
            }
            else
            {
                // ✅ Admin/Other roles see clean adjusted OT only
                response.OTMinutes = (int)(int?)(adjusted.OTHours * 60);
                response.OTAmount = adjusted.OTAmount;
                response.AdjustedOTMinutes = null;
                response.AdjustedOTAmount = null;
                response.MaxOTHours = null;
                response.MaxOTAmount = null;
                response.OverflowAmount = null;
                response.OverflowHours = null;
                response.Notes = "OT calculated as per company policy";

                _logger.LogInformation("[OT] Admin/User view: Clean adjusted OT for User={UserId}, Role={Role}", GetCurrentUserId(), currentRole);
            }

            return response;
        }
      

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
            ?? throw new UnauthorizedAccessException("Company context missing");

        private int GetCurrentUserId()
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idClaim, out int id)
                ? id
                : throw new UnauthorizedAccessException("User context missing");
        }

        private string GetCurrentUserRole() =>
            _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value ?? "User";
    }
}
