using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.AdvancePay; // ✅ ADD THIS
using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.BLL.Interfaces.Salary;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.BLL.Interfaces.SalaryStruct;
using HIT.BLL.Services.AttendanceCalculation;
using HIT.Common.DTOs.Policy.LatePolicy;
using HIT.Common.DTOs.Salary;
using HIT.Common.DTOs.SalaryCalculation;
using HIT.Common.DTOs.SalaryStruct;
using HIT.Common.Enums.Salary;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Models;
using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using HIT.DAL.Models.SalaryCalculation;
using HIT.DAL.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.SalaryCalculation
{
    public class CalculatedSalaryService : ICalculatedSalaryService
    {
        private readonly ICalculatedSalaryRepository _calculatedSalaryRepository;
        private readonly ISalaryCalculationTypeConfigService _salaryCalculationTypeConfigService;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IAttendanceSalaryRuleService _attendanceSalaryRuleService;
        private readonly IDynamicSalaryRuleService _dynamicSalaryRuleService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IAttendanceRecordService _attendanceRecordService;
        private readonly ISalaryService _salaryService;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeSalaryService _employeeSalaryService;
        private readonly IStatusMasterRespository _statusMasterRepository;
        private readonly IShiftService _shiftService;
        private readonly ILogger<CalculatedSalaryService> _logger;
        private readonly IPayScheduleRepository _payScheduleRepository;
        private readonly IPayScheduleService _payScheduleService;
        private readonly IOTRateSlabMasterService _otRateSlabService;
        private readonly IOTCalculationRepository _Otrepository;
        private readonly IAdvancePaymenService _advancePaymentService; // ✅ ADD THIS
        private readonly ILatePolicyService _latePolicyService;
        private readonly IAttendancePolicyService _attendancePolicyService;

        public CalculatedSalaryService(
            ICalculatedSalaryRepository calculatedSalaryRepository,
            IAttendanceSalaryRuleService attendanceSalaryRuleService,
            IHttpContextAccessor httpContextAccessor,
            IOTCalculationRepository OTrepository,
            IDynamicSalaryRuleService dynamicSalaryRuleService,
            IPayScheduleService payScheduleService,
            IAttendanceRepository attendanceRepository,
            ITokenHelper tokenHelper,
            ISalaryService salaryService,
            IEmployeeService employeeService, 
            IEmployeeSalaryService employeeSalaryService,
            IAttendanceRecordService attendanceRecordService,
            IShiftService shiftService,
            ILatePolicyService latePolicyService,
            IAttendancePolicyService attendancePolicyService,
            IStatusMasterRespository statusMasterRepository,
            ISalaryCalculationTypeConfigService salaryCalculationTypeConfigService,
            ILogger<CalculatedSalaryService> logger,
            IPayScheduleRepository payScheduleRepository,
            IOTRateSlabMasterService otRateSlabService,
            IAdvancePaymenService advancePaymentService) // ✅ ADD THIS
        {
            _calculatedSalaryRepository = calculatedSalaryRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _attendanceSalaryRuleService = attendanceSalaryRuleService;
            _payScheduleService = payScheduleService;
            _dynamicSalaryRuleService= dynamicSalaryRuleService;
            _salaryService = salaryService;
            _employeeService = employeeService;
            _attendanceRepository = attendanceRepository;
            _employeeSalaryService = employeeSalaryService;
            _shiftService=shiftService;
            _statusMasterRepository = statusMasterRepository;
            _latePolicyService = latePolicyService;
            _attendancePolicyService = attendancePolicyService;
            _logger = logger;
            _attendanceRecordService = attendanceRecordService;
            _salaryCalculationTypeConfigService = salaryCalculationTypeConfigService;
              _payScheduleRepository = payScheduleRepository;
            _otRateSlabService = otRateSlabService;
            _Otrepository = OTrepository;
            _advancePaymentService = advancePaymentService; // ✅ ADD THIS
        }

        private async Task<int> GetStatusIdAsync(int companyId, string statusName)
        {
            var statuses = await _statusMasterRepository.GetAllStatusesAsync(companyId);
            var status = statuses.FirstOrDefault(s =>
                s.StatusName.Equals(statusName, StringComparison.OrdinalIgnoreCase));

            if (status == null)
                throw new InvalidOperationException($"Status '{statusName}' not found for company {companyId}.");

            return status.StatusId;
        }





        public async Task<List<CalculatedSalaryStatusResponse>> CalculateSalaryFromAttendanceAsync(int month, int year)
        {
            int companyId = GetCurrentCompanyId();
            Console.WriteLine($"[LOG] Starting salary calculation for CompanyId={companyId}, Month={month}, Year={year}");

            // 1️⃣ Fetch attendance
            var attendanceList = (await _attendanceRepository
                .GetAllMonthlyAttendanceSummariesAsync(companyId))
                .Where(a => a.Month == month && a.Year == year)
                .ToList();

            Console.WriteLine($"[LOG] Attendance fetched: {attendanceList.Count} records");
            foreach (var a in attendanceList)
                Console.WriteLine($"[LOG] EmployeeId={a.EmployeeId}, TotalDays={a.TotalMonthDays}, PresentDays={a.PresentDays}");

            if (!attendanceList.Any())
                throw new Exception("No attendance found for selected period.");

            // 2️⃣ Get enabled calculation types + configs
            var enabledInfos = await GetEnabledSalaryCalculationInfoAsync(companyId);
            Console.WriteLine($"[LOG] Enabled calculation types: {enabledInfos.Count}");
            foreach (var info in enabledInfos)
                Console.WriteLine($"[LOG] CalculationType={info.CalculationType}");

            if (!enabledInfos.Any())
                throw new Exception("No salary calculation types enabled for this company.");

            var results = new List<CalculatedSalaryStatusResponse>();

            foreach (var att in attendanceList)
            {
                var sal = await _employeeSalaryService.GetSalaryByEmployeeId(att.EmployeeId);
                if (sal == null)
                {
                    Console.WriteLine($"[WARN] No salary found for EmployeeId={att.EmployeeId}");
                    continue;
                }
                Console.WriteLine("========== 💼 EMPLOYEE SALARY (SOURCE DATA) ==========");
                Console.WriteLine($"EmployeeId          : {sal.EmployeeId}");
                Console.WriteLine($"EmployeeCode        : {sal.EmployeeCode}");
                Console.WriteLine($"EmployeeName        : {sal.EmployeeName}");
                Console.WriteLine($"CompanyId           : {sal.CompanyId}");
                Console.WriteLine($"EmployeeCategory    : {sal.EmployeeCategory}");
                Console.WriteLine($"CTC                 : {sal.CTC}");

                Console.WriteLine("----- EARNINGS -----");
                Console.WriteLine($"BasicSalary         : {sal.BasicSalary}");
                Console.WriteLine($"HRA                 : {sal.HRA}");
                Console.WriteLine($"ConveyanceAllowance : {sal.ConveyanceAllowance}");
                Console.WriteLine($"FixedAllowance      : {sal.FixedAllowance}");
                Console.WriteLine($"Bonus               : {sal.Bonus}");
                Console.WriteLine($"Arrears             : {sal.Arrears}");
                Console.WriteLine($"SpecialAllowance    : {sal.SpecialAllowance}");
                Console.WriteLine($"LeaveEncashment     : {sal.LeaveEncashment}");
                Console.WriteLine($"OvertimeRate        : {sal.OvertimeRate}");

                Console.WriteLine("----- DEDUCTIONS -----");
                Console.WriteLine($"PF Employee         : {sal.PFEmployee}");
                Console.WriteLine($"ESIC Employee       : {sal.ESICEmployee}");
                Console.WriteLine($"Professional Tax    : {sal.ProfessionalTax}");
                Console.WriteLine($"TDS                 : {sal.TDS}");
                Console.WriteLine($"Loan Repayment      : {sal.LoanRepayment}");
                Console.WriteLine($"Other Deductions    : {sal.OtherDeductions}");

                Console.WriteLine("----- TOTALS (IF ANY PRE-CALCULATED) -----");
                Console.WriteLine($"GrossEarnings       : {sal.GrossEarnings}");
                Console.WriteLine($"TotalDeductions     : {sal.TotalDeductions}");
                Console.WriteLine($"NetSalary           : {sal.NetSalary}");

                Console.WriteLine($"CreatedAt           : {sal.CreatedAt}");
                Console.WriteLine($"CreatedBy           : {sal.CreatedBy}");
                Console.WriteLine($"UpdatedAt           : {sal.UpdatedAt}");
                Console.WriteLine($"UpdatedBy           : {sal.UpdatedBy}");
                Console.WriteLine("======================================================");

                Console.WriteLine($"[LOG] Processing EmployeeId={att.EmployeeId}, CTC={sal.CTC}");

                var model = new EmployeeSalary
                {
                    EmployeeId = sal.EmployeeId,
                    AnnualCTC = sal.CTC,
                    Components = new List<EmployeeSalaryComponent>
            {
                new EmployeeSalaryComponent { ComponentName = "Basic", Value = sal.BasicSalary },
                new EmployeeSalaryComponent { ComponentName = "HRA", Value = sal.HRA },
                new EmployeeSalaryComponent { ComponentName = "ConveyanceAllowance", Value = sal.ConveyanceAllowance },
                new EmployeeSalaryComponent { ComponentName = "FixedAllowance", Value = sal.FixedAllowance },
                new EmployeeSalaryComponent { ComponentName = "Bonus", Value = sal.Bonus },
                new EmployeeSalaryComponent { ComponentName = "Arrears", Value = sal.Arrears },
                new EmployeeSalaryComponent { ComponentName = "OvertimeRate", Value = sal.OvertimeRate },
                new EmployeeSalaryComponent { ComponentName = "LeaveEncashment", Value = sal.LeaveEncashment },
                new EmployeeSalaryComponent { ComponentName = "SpecialAllowance", Value = sal.SpecialAllowance },
                // Deductions
                new EmployeeSalaryComponent { ComponentName = "PFEmployee", Value = sal.PFEmployee },
                new EmployeeSalaryComponent { ComponentName = "ESICEmployee", Value = sal.ESICEmployee },
                new EmployeeSalaryComponent { ComponentName = "ProfessionalTax", Value = sal.ProfessionalTax },
                new EmployeeSalaryComponent { ComponentName = "TDS", Value = sal.TDS },
                new EmployeeSalaryComponent { ComponentName = "LoanRepayment", Value = sal.LoanRepayment },
                new EmployeeSalaryComponent { ComponentName = "OtherDeductions", Value = sal.OtherDeductions }
            }
                };

                var salaryComponents = ExtractSalaryComponents(
                    model,
                    sal.EmployeeCode,
                    sal.EmployeeName
                );
                Console.WriteLine($"[LOG] Salary components extracted components");

                var calculationInfo = enabledInfos.FirstOrDefault();
                if (calculationInfo == null)
                {
                    Console.WriteLine($"[WARN] No calculation info found for EmployeeId={att.EmployeeId}");
                    continue;
                }

                Console.WriteLine($"[LOG] Using calculation type: {calculationInfo.CalculationType}");

                CalculatedSalaryResponse response = null;

                switch (calculationInfo.CalculationType)
                {
                    case SalaryCalculationType.AttendanceBased when calculationInfo.AttendanceConfig != null:
                        response = CalculateAttendanceBased(att, salaryComponents, calculationInfo.AttendanceConfig);
                        break;

                        case SalaryCalculationType.DynamicComponentBased 
                            when calculationInfo.DynamicComponentConfig != null:
{
                            var rule = calculationInfo.DynamicComponentConfig;

                            Console.WriteLine("========== 🧩 DYNAMIC COMPONENT RULE DEBUG ==========");
                            Console.WriteLine($"RuleId            : {rule.Id}");
                            Console.WriteLine($"CompanyId         : {rule.CompanyId}");
                            Console.WriteLine($"ProrateAttendance : {rule.ProrateByAttendance}");
                            Console.WriteLine($"FullMonthDays     : {rule.FullMonthDays}");
                            Console.WriteLine($"MinHoursFullDay   : {rule.MinHoursForFullDay}");
                            Console.WriteLine($"RoundingPolicy    : {rule.NetSalaryRoundingPolicy}");
                            Console.WriteLine($"AllowNegative     : {rule.AllowNegativeSalary}");

                            if (rule.Components == null || !rule.Components.Any())
                            {
                                Console.WriteLine("⚠️ NO COMPONENTS CONFIGURED IN DYNAMIC RULE");
                            }
                            else
                            {
                                Console.WriteLine("---- CONFIGURED COMPONENTS ----");

                                foreach (var c in rule.Components)
                                {
                                    Console.WriteLine(
                                        $"Component : {c.ComponentName ?? "NULL"} | " +
                                        $"AttendanceSensitive : {c.IsAttendanceSensitive} | " +
                                        $"Formula : {(string.IsNullOrWhiteSpace(c.CalculationFormula) ? "❌ NONE" : c.CalculationFormula)}"
                                    );
                                }
                            }

                            Console.WriteLine("==============================================");

                            response = CalculateDynamicComponentBased(
                                att,
                                salaryComponents,
                                rule
                            );
                            break;
                        }
                }

                if (response == null)
                {
                    Console.WriteLine($"[WARN] Salary calculation returned null for EmployeeId={att.EmployeeId}");
                    continue;
                }

                Console.WriteLine($"[LOG] Calculated salary for EmployeeId={att.EmployeeId}: NetSalary={response.NetSalary}");

                // 3️⃣ Upsert into DB
                var existingSalary = await _calculatedSalaryRepository
                    .GetByEmployeeMonthYearAsync(att.EmployeeId, month, year, companyId);

                string status;
                if (existingSalary != null)
                {
                    bool hasChanges = HasSalaryChanges(existingSalary, response);
                    if (hasChanges)
                    {
                        UpdateExistingSalary(existingSalary, response);
                        status = "Updated";
                    }
                    else
                    {
                        status = "Unchanged";
                    }
                }
                else
                {
                    await _calculatedSalaryRepository.CreateCalculatedSalaryAsync(MapToCalculatedSalaryModel(response));
                    await _salaryService.CreateOrUpdateSalaryAsync(MapCalculatedToSalaryRequest(response));
                    status = "Created";
                }

                Console.WriteLine($"[LOG] Salary upsert status for EmployeeId={att.EmployeeId}: {status}");
                Console.WriteLine("========== 💰 SALARY COMPONENT LOG ==========");
                Console.WriteLine($"Status              : {status}");
                Console.WriteLine($"EmployeeId          : {response.EmployeeId}");
                Console.WriteLine($"EmployeeCode        : {response.EmployeeCode}");
                Console.WriteLine($"EmployeeName        : {response.EmployeeName}");
                Console.WriteLine($"CompanyId           : {response.CompanyId}");
                Console.WriteLine($"Month / Year        : {response.Month} / {response.Year}");
                Console.WriteLine($"TotalWorkingDays    : {response.TotalWorkingDays}");
                Console.WriteLine($"AbsentDays          : {response.AbsentDays}");

                Console.WriteLine("----- EARNINGS -----");
                Console.WriteLine($"BasicSalary         : {response.BasicSalary}");
                Console.WriteLine($"HRA                 : {response.HRA}");
                Console.WriteLine($"ConveyanceAllowance : {response.ConveyanceAllowance}");
                Console.WriteLine($"FixedAllowance      : {response.FixedAllowance}");
                Console.WriteLine($"Bonus               : {response.Bonus}");
                Console.WriteLine($"Arrears             : {response.Arrears}");
                Console.WriteLine($"SpecialAllowance    : {response.SpecialAllowance}");
                Console.WriteLine($"LeaveEncashment     : {response.LeaveEncashment}");

                Console.WriteLine("----- OVERTIME -----");
                Console.WriteLine($"OT Hours            : {response.OvertimeHours}");
                Console.WriteLine($"OT Rate             : {response.OvertimeRate}");
                Console.WriteLine($"OT Amount           : {response.OvertimeAmount}");

                Console.WriteLine("----- DEDUCTIONS -----");
                Console.WriteLine($"PF Employee         : {response.PFEmployee}");
                Console.WriteLine($"ESIC Employee       : {response.ESICEmployee}");
                Console.WriteLine($"Professional Tax    : {response.ProfessionalTax}");
                Console.WriteLine($"TDS                 : {response.TDS}");
                Console.WriteLine($"Loan Repayment      : {response.LoanRepayment}");
                Console.WriteLine($"Other Deductions    : {response.OtherDeductions}");

                Console.WriteLine("----- TOTALS -----");
                Console.WriteLine($"Gross Earnings      : {response.GrossEarnings}");
                Console.WriteLine($"Total Deductions    : {response.TotalDeductions}");
                Console.WriteLine($"Net Salary          : {response.NetSalary}");
                Console.WriteLine($"CTC                 : {response.CTC}");

                Console.WriteLine($"CreatedAt           : {response.CreatedAt}");
                Console.WriteLine($"CreatedBy           : {response.CreatedBy}");
                Console.WriteLine("============================================");
                results.Add(new CalculatedSalaryStatusResponse
                {
                    Salary = response,
                    Status = status
                });
            }

            Console.WriteLine($"[LOG] Salary calculation completed. Total processed: {results.Count}");
            return results;
        }
    
        private void UpdateExistingSalary(CalculatedSalary existing, CalculatedSalaryResponse updated)
        {
            existing.BasicSalary = updated.BasicSalary;
            existing.HRA = updated.HRA;
            existing.ConveyanceAllowance = updated.ConveyanceAllowance;
            existing.FixedAllowance = updated.FixedAllowance;
            existing.Bonus = updated.Bonus;
            existing.Arrears = updated.Arrears;
            existing.OvertimeRate = updated.OvertimeRate;
            existing.LeaveEncashment = updated.LeaveEncashment;
            existing.SpecialAllowance = updated.SpecialAllowance;

            existing.PFEmployee = updated.PFEmployee;
            existing.ESICEmployee = updated.ESICEmployee;
            existing.ProfessionalTax = updated.ProfessionalTax;
            existing.TDS = updated.TDS;
            existing.LoanRepayment = updated.LoanRepayment;
            existing.OtherDeductions = updated.OtherDeductions;

            existing.GrossEarnings = updated.GrossEarnings;
            existing.TotalDeductions = updated.TotalDeductions;
            existing.NetSalary = updated.NetSalary;
            existing.CTC = updated.CTC;

            existing.UpdatedAt = DateTime.UtcNow;
        }
        private bool HasSalaryChanges(CalculatedSalary existing, CalculatedSalaryResponse updated)
        {
            return existing.BasicSalary != updated.BasicSalary ||
                   existing.HRA != updated.HRA ||
                   existing.ConveyanceAllowance != updated.ConveyanceAllowance ||
                   existing.FixedAllowance != updated.FixedAllowance ||
                   existing.Bonus != updated.Bonus ||
                   existing.Arrears != updated.Arrears ||
                   existing.OvertimeRate != updated.OvertimeRate ||
                   existing.LeaveEncashment != updated.LeaveEncashment ||
                   existing.SpecialAllowance != updated.SpecialAllowance ||
                   existing.PFEmployee != updated.PFEmployee ||
                   existing.ESICEmployee != updated.ESICEmployee ||
                   existing.ProfessionalTax != updated.ProfessionalTax ||
                   existing.TDS != updated.TDS ||
                   existing.LoanRepayment != updated.LoanRepayment ||
                   existing.OtherDeductions != updated.OtherDeductions ||
                   existing.GrossEarnings != updated.GrossEarnings ||
                   existing.TotalDeductions != updated.TotalDeductions ||
                   existing.NetSalary != updated.NetSalary ||
                   existing.CTC != updated.CTC;
        }

        // 🔥 NEW METHOD: Extract salary components from the list
        private SalaryComponentValues ExtractSalaryComponents(
            EmployeeSalary sal,
            string employeeCode,
            string employeeName)
        {
            var values = new SalaryComponentValues
            {
                EmployeeId = sal.EmployeeId,
                CompanyId = GetCurrentCompanyId(),
                CreatedBy = GetCurrentUserId(),
                AnnualCTC = sal.AnnualCTC,

                // ✅ THIS IS THE FIX
                EmployeeCode = employeeCode,
                EmployeeName = employeeName
            };

            foreach (var comp in sal.Components)
            {
                switch (comp.ComponentName.ToLower())
                {
                    case "basic":
                    case "basicsalary": values.BasicSalary = comp.Value; break;
                    case "hra": values.HRA = comp.Value; break;
                    case "conveyance":
                    case "conveyanceallowance": values.ConveyanceAllowance = comp.Value; break;
                    case "fixed":
                    case "fixedallowance": values.FixedAllowance = comp.Value; break;
                    case "bonus": values.Bonus = comp.Value; break;
                    case "arrears": values.Arrears = comp.Value; break;
                    case "special":
                    case "specialallowance": values.SpecialAllowance = comp.Value; break;
                    case "leaveencashment": values.LeaveEncashment = comp.Value; break;
                    case "pf":
                    case "pfemployee": values.PFEmployee = comp.Value; break;
                    case "esic":
                    case "esicemployee": values.ESICEmployee = comp.Value; break;
                    case "pt":
                    case "professionaltax": values.ProfessionalTax = comp.Value; break;
                    case "tds": values.TDS = comp.Value; break;
                    case "loan":
                    case "loanrepayment": values.LoanRepayment = comp.Value; break;
                    case "otherdeductions": values.OtherDeductions = comp.Value; break;
                    case "overtime":
                    case "overtimerate": values.OvertimeRate = comp.Value; break;
                    case "companyid": values.CompanyId = Convert.ToInt32(comp.Value); break;
                    case "createdby": values.CreatedBy = Convert.ToInt32(comp.Value); break;
                }
            }

            return values;
        }
        private CalculatedSalaryResponse CalculateAttendanceBased(
        MonthlyAttendanceSummary att,
        SalaryComponentValues sal,
        AttendanceSalaryRuleResponse rule)
        {
            try
            {
                Console.WriteLine("========== [ATTENDANCE SALARY CALCULATION START] ==========");
                Console.WriteLine($"EmployeeId        : {att.EmployeeId}");
                Console.WriteLine($"CompanyId         : {sal.CompanyId}");
                Console.WriteLine($"Month / Year      : {att.Month} / {att.Year}");
                Console.WriteLine($"TotalMonthDays    : {att.TotalMonthDays}");
                Console.WriteLine($"PresentDays       : {att.PresentDays}");
                Console.WriteLine($"AbsentDays        : {att.AbsentDays}");
                Console.WriteLine($"OTHours           : {att.OTHours}");
                Console.WriteLine($"BasicSalary(M)    : {sal.BasicSalary}");

                int workingDays = att.TotalMonthDays <= 0 ? 1 : att.TotalMonthDays;

                // ===================== EARNINGS (PRORATED) =====================
                decimal perDayBasic = rule.ProrateEarningsByPresentDays == true
                    ? sal.BasicSalary / workingDays : sal.BasicSalary;
                decimal perDayHRA = rule.ProrateEarningsByPresentDays == true
                    ? sal.HRA / workingDays : sal.HRA;
                decimal perDayConv = rule.ProrateEarningsByPresentDays == true
                    ? sal.ConveyanceAllowance / workingDays : sal.ConveyanceAllowance;
                decimal perDayFixed = rule.ProrateEarningsByPresentDays == true
                    ? sal.FixedAllowance / workingDays : sal.FixedAllowance;
                decimal perDayBonus = rule.ProrateEarningsByPresentDays == true
                    ? sal.Bonus / workingDays : sal.Bonus;
                decimal perDaySpecial = rule.ProrateEarningsByPresentDays == true
                    ? sal.SpecialAllowance / workingDays : sal.SpecialAllowance;

                decimal presentEarnings =
                    (perDayBasic + perDayHRA + perDayConv +
                     perDayFixed + perDayBonus + perDaySpecial)
                    * att.PresentDays;

                Console.WriteLine($"Present Earnings  : {presentEarnings}");

                // ===================== DEDUCTIONS (PRORATED) =====================
                decimal perDayPF = rule.ProrateDeductionsByPresentDays == true
                    ? sal.PFEmployee / workingDays : sal.PFEmployee;
                decimal perDayESIC = rule.ProrateDeductionsByPresentDays == true
                    ? sal.ESICEmployee / workingDays : sal.ESICEmployee;
                decimal perDayPT = rule.ProrateDeductionsByPresentDays == true
                    ? sal.ProfessionalTax / workingDays : sal.ProfessionalTax;

                decimal totalDeductions =
                    (perDayPF + perDayESIC + perDayPT) * att.PresentDays;

                Console.WriteLine($"Total Deductions  : {totalDeductions}");

                // ===================== OVERTIME =====================
                decimal dailyWorkingHours =
                    (decimal)(rule.FullDayHours > 0 ? rule.FullDayHours : 8);

                decimal overtimeRate =
                    workingDays > 0 && dailyWorkingHours > 0
                        ? sal.BasicSalary / (workingDays * dailyWorkingHours)
                        : 0;

                decimal overtimeAmount =
                    (decimal)att.OTHours * overtimeRate;

                Console.WriteLine($"OT Rate (Hourly)  : {overtimeRate}");
                Console.WriteLine($"OT Amount         : {overtimeAmount}");

                // ===================== FINAL TOTALS =====================
                decimal grossEarnings =
                    presentEarnings +
                    sal.LeaveEncashment +
                    overtimeAmount;

                decimal netSalary =
                    grossEarnings - totalDeductions;

                Console.WriteLine($"Gross Earnings    : {grossEarnings}");
                Console.WriteLine($"Net Salary (Raw)  : {netSalary}");

                // ===================== ROUNDING =====================
                if (!string.IsNullOrEmpty(rule.NetSalaryRoundingPolicy))
                {
                    netSalary = ApplyRounding(
                        netSalary,
                        rule.NetSalaryRoundingPolicy,
                        rule.RoundingNearestValue ?? 1
                    );

                    Console.WriteLine($"Net Salary (Rounded): {netSalary}");
                }

                Console.WriteLine("========== [ATTENDANCE SALARY CALCULATION END] ==========");

                // ===================== RESPONSE =====================
                return new CalculatedSalaryResponse
                {
                    EmployeeId = att.EmployeeId,
                    EmployeeCode = sal.EmployeeCode,
                    EmployeeName = sal.EmployeeName,

                    Month = att.Month,
                    Year = att.Year,
                    TotalWorkingDays = workingDays,
                    AbsentDays = att.AbsentDays,

                    BasicSalary = perDayBasic * att.PresentDays,
                    HRA = perDayHRA * att.PresentDays,
                    ConveyanceAllowance = perDayConv * att.PresentDays,
                    FixedAllowance = perDayFixed * att.PresentDays,
                    Bonus = perDayBonus * att.PresentDays,
                    SpecialAllowance = perDaySpecial * att.PresentDays,

                    PFEmployee = perDayPF * att.PresentDays,
                    ESICEmployee = perDayESIC * att.PresentDays,
                    ProfessionalTax = perDayPT * att.PresentDays,

                    OvertimeHours = (decimal)att.OTHours,
                    OvertimeRate = overtimeRate,
                    OvertimeAmount = overtimeAmount,

                    GrossEarnings = grossEarnings,
                    TotalDeductions = totalDeductions,
                    NetSalary = netSalary,

                    CTC = sal.AnnualCTC,
                    CompanyId = sal.CompanyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = sal.CreatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR in CalculateAttendanceBased");
                Console.WriteLine($"EmployeeId : {att.EmployeeId}");
                Console.WriteLine($"Message    : {ex.Message}");
                Console.WriteLine($"StackTrace : {ex.StackTrace}");
                throw;
            }
        }

        private decimal ApplyRounding(decimal amount, string policy, int nearestValue)
        {
            if (nearestValue <= 0)
                nearestValue = 1; // fallback to safe value

            switch (policy.ToLower())
            {
                case "roundup":
                case "up":
                case "ceil":
                    return Math.Ceiling(amount / nearestValue) * nearestValue;

                case "rounddown":
                case "down":
                case "floor":
                    return Math.Floor(amount / nearestValue) * nearestValue;

                case "nearest":
                case "roundnearest":
                    return Math.Round(amount / nearestValue, MidpointRounding.AwayFromZero) * nearestValue;

                case "bankers":
                case "bankersrounding":
                    return Math.Round(amount / nearestValue, MidpointRounding.ToEven) * nearestValue;

                default:
                    // Unknown policy -> return original amount
                    return amount;
            }
        }
        private static string NormalizeComponent(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            return name
                .Trim()
                .ToUpper()
                .Replace("_EMPLOYEE", "")
                .Replace("_SALARY", "")
                .Replace("_", "");
        }
        // 🔥 UPDATED: Use SalaryComponentValues
        private CalculatedSalaryResponse CalculateDynamicComponentBased(
        MonthlyAttendanceSummary att,
        SalaryComponentValues sal,
        DynamicComponentSalaryRuleResponse rule)
        {
            try
            {
                int workingDays = att.TotalMonthDays <= 0 ? 1 : att.TotalMonthDays;

                decimal grossEarnings = 0;
                decimal totalDeductions = 0;
                decimal overtimeRate = 0;
                decimal overtimeAmount = 0;

                var componentValues = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                var ruleComponentKeys = new HashSet<string>(
                    rule.Components?
                        .Where(c => !string.IsNullOrWhiteSpace(c.ComponentName))
                        .Select(c => NormalizeComponent(c.ComponentName!))
                    ?? Enumerable.Empty<string>()
                );

                // ================= RULE COMPONENT PROCESSING =================
                foreach (var comp in rule.Components ?? new())
                {
                    string name = NormalizeComponent(comp.ComponentName ?? "");

                    decimal monthlyValue = GetComponentValue(sal, name);
                    decimal perDay = monthlyValue / workingDays;
                    decimal calculated = perDay * att.PresentDays;

                    if (!string.IsNullOrWhiteSpace(comp.CalculationFormula))
                    {
                        // 🔹 OVERTIME (Sundays excluded – 26 days default)
                        // 🔹 OVERTIME (skip completely if no OT hours)
                        // 🔹 OVERTIME (Double rate for now, configurable later)
                        if (comp.CalculationFormula.Contains("OT", StringComparison.OrdinalIgnoreCase))
                        {
                            if (att.OTHours <= 0)
                            {
                                Console.WriteLine("OT skipped: OTHours = 0");
                                componentValues["OVERTIME"] = 0;
                                continue;
                            }

                            decimal fullDayHours =
                                rule.MinHoursForFullDay > 0 ? rule.MinHoursForFullDay : 8;
                            int otWorkingDays = 26;

                        /*    int otWorkingDays =
                                rule.FullMonthDays > 0 ? rule.FullMonthDays : 26; // Sundays excluded

                            */

                            // 🔧 TEMP: hard-coded multiplier (will be dynamic later)
                            decimal otMultiplier = 2m;

                            overtimeRate =
                                sal.BasicSalary / (otWorkingDays * fullDayHours);

                            overtimeAmount =
                                (decimal)att.OTHours * overtimeRate * otMultiplier;

                            componentValues["OVERTIME"] = overtimeAmount;

                            Console.WriteLine($"OT Working Days : {otWorkingDays}");
                            Console.WriteLine($"OT Hours        : {att.OTHours}");
                            Console.WriteLine($"OT Rate         : {overtimeRate}");
                            Console.WriteLine($"OT Multiplier   : {otMultiplier}x");
                            Console.WriteLine($"OT Amount       : {overtimeAmount}");

                            continue;
                        }

                        // 🔹 PF = BASIC * 12%
                        if (comp.CalculationFormula.Contains("PF", StringComparison.OrdinalIgnoreCase))
                        {
                            calculated = componentValues.GetValueOrDefault("BASIC") * 0.12m;
                        }

                        // 🔹 ESIC → defer till gross
                        if (comp.CalculationFormula.Contains("ESIC", StringComparison.OrdinalIgnoreCase))
                        {
                            componentValues["ESIC"] = 0; // placeholder
                            continue;
                        }
                    }

                    componentValues[name] = calculated;
                }

                // ================= FALLBACK SALARY COMPONENTS =================
                void AddIfMissing(string key, decimal value)
                {
                    string norm = NormalizeComponent(key);
                    if (!ruleComponentKeys.Contains(norm))
                        componentValues[norm] = value;
                }

                // Earnings
                AddIfMissing("BASIC", sal.BasicSalary);
                AddIfMissing("HRA", sal.HRA);
                AddIfMissing("CONVEYANCE", sal.ConveyanceAllowance);
                AddIfMissing("FIXED", sal.FixedAllowance);
                AddIfMissing("BONUS", sal.Bonus);
                AddIfMissing("ARREARS", sal.Arrears);
                AddIfMissing("SPECIAL", sal.SpecialAllowance);
                AddIfMissing("LEAVEENCASHMENT", sal.LeaveEncashment);

                // Deductions
                AddIfMissing("PF", sal.PFEmployee);
                AddIfMissing("PT", sal.ProfessionalTax);
                AddIfMissing("TDS", sal.TDS);
                AddIfMissing("LOAN", sal.LoanRepayment);
                AddIfMissing("OTHERDEDUCTIONS", sal.OtherDeductions);

                // ================= GROSS =================
                foreach (var kv in componentValues)
                    if (!IsDeductionComponent(kv.Key))
                        grossEarnings += kv.Value;

                // ================= ESIC ON GROSS =================
                if (ruleComponentKeys.Contains("ESIC"))
                {
                    if (grossEarnings <= 21000)
                    {
                        decimal esic = grossEarnings * 0.0075m;
                        componentValues["ESIC"] = esic;
                        totalDeductions += esic;
                    }
                }

                // ================= OTHER DEDUCTIONS =================
                foreach (var kv in componentValues)
                    if (IsDeductionComponent(kv.Key))
                        totalDeductions += kv.Value;

                decimal netSalary = grossEarnings - totalDeductions;

                if (!string.IsNullOrEmpty(rule.NetSalaryRoundingPolicy))
                {
                    netSalary = ApplyRounding(
                        netSalary,
                        rule.NetSalaryRoundingPolicy,
                        rule.RoundingNearestValue ?? 1);
                }

                decimal Get(string key) => componentValues.GetValueOrDefault(NormalizeComponent(key));

                return new CalculatedSalaryResponse
                {
                    EmployeeId = att.EmployeeId,
                    EmployeeCode = sal.EmployeeCode,
                    EmployeeName = sal.EmployeeName,
                    Month = att.Month,
                    Year = att.Year,
                    TotalWorkingDays = workingDays,
                    AbsentDays = att.AbsentDays,

                    // Earnings
                    BasicSalary = Get("BASIC"),
                    HRA = Get("HRA"),
                    ConveyanceAllowance = Get("CONVEYANCE"),
                    FixedAllowance = Get("FIXED"),
                    Bonus = Get("BONUS"),
                    Arrears = Get("ARREARS"),
                    SpecialAllowance = Get("SPECIAL"),
                    LeaveEncashment = Get("LEAVEENCASHMENT"),

                    // OT
                    OvertimeHours = (decimal)att.OTHours,
                    OvertimeRate = overtimeRate,
                    OvertimeAmount = Get("OVERTIME"),

                    // Deductions
                    PFEmployee = Get("PF"),
                    ESICEmployee = Get("ESIC"),
                    ProfessionalTax = Get("PT"),
                    TDS = Get("TDS"),
                    LoanRepayment = Get("LOAN"),
                    OtherDeductions = Get("OTHERDEDUCTIONS"),

                    GrossEarnings = grossEarnings,
                    TotalDeductions = totalDeductions,
                    NetSalary = netSalary,

                    CTC = sal.AnnualCTC,
                    CompanyId = sal.CompanyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = sal.CreatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR Dynamic Salary Calculation");
                Console.WriteLine(ex);
                throw;
            }
        }

        // 🆕 DTO Class for extracted salary values
        public class SalaryComponentValues
        {
            public int EmployeeId { get; set; }
            public string EmployeeCode { get; set; }
            public string EmployeeName { get; set; }
            public decimal AnnualCTC { get; set; }
            public decimal BasicSalary { get; set; }
            public decimal HRA { get; set; }
            public decimal ConveyanceAllowance { get; set; }
            public decimal FixedAllowance { get; set; }
            public decimal Bonus { get; set; }
            public decimal Arrears { get; set; }
            public decimal SpecialAllowance { get; set; }
            public decimal LeaveEncashment { get; set; }
            public decimal PFEmployee { get; set; }
            public decimal ESICEmployee { get; set; }
            public decimal ProfessionalTax { get; set; }
            public decimal TDS { get; set; }
            public decimal LoanRepayment { get; set; }
            public decimal OtherDeductions { get; set; }
            public decimal OvertimeRate { get; set; }
            public int CompanyId { get; set; }
            public int CreatedBy { get; set; }
        }
        // Helper method to get component value
        private decimal GetComponentValue(SalaryComponentValues sal, string componentName)
        {
            return componentName.ToLower() switch
            {
                "basic" => sal.BasicSalary,
                "hra" => sal.HRA,
                "conveyance" => sal.ConveyanceAllowance,
                "fixed" => sal.FixedAllowance,
                "bonus" => sal.Bonus,
                "arrears" => sal.Arrears,
                "special" => sal.SpecialAllowance,
                "pf" => sal.PFEmployee,
                "esic" => sal.ESICEmployee,
                "pt" => sal.ProfessionalTax,
                "tds" => sal.TDS,
                "loan" => sal.LoanRepayment,
                "otherdeductions" => sal.OtherDeductions,
                _ => 0
            };
        }

        // Helper method to check if component is a deduction
        private bool IsDeductionComponent(string componentName)
        {
            var deductions = new[] { "pf", "esic", "pt", "tds", "loan", "otherdeductions" };
            return deductions.Contains(componentName.ToLower());
        }

        public async Task<List<SalaryCalculationType>> GetEnabledSalaryCalculationTypesAsync(int companyId)
        {
            // Fetch all enabled types for this company
            var enabledConfigs = await _salaryCalculationTypeConfigService.GetByCompanyIdAsync();

            if (enabledConfigs == null || !enabledConfigs.Any())
                return new List<SalaryCalculationType>(); // No types enabled

            // Return just the CalculationType enum list
            return enabledConfigs
                .Where(c => c.CompanyId == companyId)
                .Select(c => c.CalculationType)
                .ToList();
        }
        public async Task<List<EnabledSalaryCalculationInfo>> GetEnabledSalaryCalculationInfoAsync(int companyId)
        {
            var result = new List<EnabledSalaryCalculationInfo>();

            // 1️⃣ Get enabled calculation types
            var enabledTypes = await _salaryCalculationTypeConfigService.GetByCompanyIdAsync();
            if (enabledTypes == null || !enabledTypes.Any())
                return result; // Nothing enabled

            // Filter for this company
            var companyTypes = enabledTypes.Where(c => c.CompanyId == companyId).ToList();
            if (!companyTypes.Any())
                return result;

            // 2️⃣ Iterate through enabled types and fetch config for each
            foreach (var typeConfig in companyTypes)
            {
                var info = new EnabledSalaryCalculationInfo
                {
                    CalculationType = typeConfig.CalculationType
                };

                switch (typeConfig.CalculationType)
                {
                    case SalaryCalculationType.AttendanceBased:
                        // Get Attendance-based rules
                        info.AttendanceConfig = (await _attendanceSalaryRuleService.GetAllAttendanceSalaryRuleAsync())
                            .FirstOrDefault(r => r.CompanyId == companyId);
                        break;

                    case SalaryCalculationType.DynamicComponentBased:
                        // Get Dynamic Component-based rules
                        info.DynamicComponentConfig = (await _dynamicSalaryRuleService.GetAllAsync())
                            .FirstOrDefault(r => r.CompanyId == companyId);
                        break;

                    case SalaryCalculationType.StandardMonthly:
                        // Standard monthly may not need extra config
                        break;
                }

                result.Add(info);
            }

            return result;
        }

        public class CalculatedSalaryStatusResponse
        {
            public CalculatedSalaryResponse Salary { get; set; }
            public string Status { get; set; } // "Created", "Updated", "Unchanged"
        }


        private CalculatedSalary MapToCalculatedSalaryModel(CalculatedSalaryResponse response)
        {
            return new CalculatedSalary
            {
                EmployeeId = response.EmployeeId,
                EmployeeCode = response.EmployeeCode,
                EmployeeName = response.EmployeeName,

                Month = response.Month,
                Year = response.Year,
                AbsentDays = response.AbsentDays,
                TotalWorkingDays = response.TotalWorkingDays,

                BasicSalary = response.BasicSalary,
                HRA = response.HRA,
                ConveyanceAllowance = response.ConveyanceAllowance,
                FixedAllowance = response.FixedAllowance,
                Bonus = response.Bonus,
                Arrears = response.Arrears,

                OvertimeHours = response.OvertimeHours,
                OvertimeRate = response.OvertimeRate,
                OvertimeAmount = response.OvertimeAmount,

                LeaveEncashment = response.LeaveEncashment,
                SpecialAllowance = response.SpecialAllowance,

                PFEmployee = response.PFEmployee,
                ESICEmployee = response.ESICEmployee,
                ProfessionalTax = response.ProfessionalTax,
                TDS = response.TDS,
                LoanRepayment = response.LoanRepayment,
                OtherDeductions = response.OtherDeductions,

                GrossEarnings = response.GrossEarnings,
                TotalDeductions = response.TotalDeductions,
                NetSalary = response.NetSalary,
                CTC = response.CTC,
                CompanyId = response.CompanyId,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = response.CreatedBy,

                StatusId = 1 // Default to "Generated" or "Active"
            };
        }

        private SalaryDetailsRequestDto MapCalculatedToSalaryRequest(CalculatedSalaryResponse x)
        {
            return new SalaryDetailsRequestDto
            {
                EmployeeId = x.EmployeeId,
                OrgId = x.CompanyId,
                Month = x.Month,
                Year = x.Year,
                EmployeeCategory = 0, // if you want, calculate based on employee type

                // Earnings (already daily × present days calculated)
                BasicSalary = x.BasicSalary,
                HRA = x.HRA,
                ConveyanceAllowance = x.ConveyanceAllowance,
                FixedAllowance = x.FixedAllowance,
                Bonus = x.Bonus,
                Arrears = x.Arrears,
                OvertimeHours = x.OvertimeHours,
                OvertimeRate = x.OvertimeRate,
                LeaveEncashment = x.LeaveEncashment,
                SpecialAllowance = x.SpecialAllowance,

                // Deductions
                PFEmployee = x.PFEmployee,
                ESICEmployee = x.ESICEmployee,
                ProfessionalTax = x.ProfessionalTax,
                TDS = x.TDS,
                LoanRepayment = x.LoanRepayment,
                OtherDeductions = x.OtherDeductions,
                CompanyId = GetCurrentCompanyId(),
                TotalWorkingDays = x.TotalWorkingDays,
                AbsentDays = x.AbsentDays,

                Status = 1, // Pending
                PaymentDate = null
            };
        }

        public async Task<List<CalculatedSalaryResponse>> GetCalculatedSalaryByEmployeeIdAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId();
            var salaries = await _calculatedSalaryRepository.GetCalculatedSalaryByEmployeeIdAsync(employeeId, companyId);
            return salaries.Select(s => new CalculatedSalaryResponse
            {
                CalculatedSalaryId = s.CalculatedSalaryId,
                EmployeeId = s.EmployeeId,
                EmployeeCode = s.EmployeeCode,
                EmployeeName = s.EmployeeName,
                CompanyId = s.CompanyId,
                Month = s.Month,
                Year = s.Year,
                TotalWorkingDays = s.TotalWorkingDays,
                AbsentDays = s.AbsentDays,
                OvertimeHours = s.OvertimeHours,
                OvertimeRate = s.OvertimeRate,
                OvertimeAmount = s.OvertimeAmount,
                BasicSalary = s.BasicSalary,
                HRA = s.HRA,
                ConveyanceAllowance = s.ConveyanceAllowance,
                FixedAllowance = s.FixedAllowance,
                Bonus = s.Bonus,
                Arrears = s.Arrears,
                LeaveEncashment = s.LeaveEncashment,
                SpecialAllowance = s.SpecialAllowance,
                GrossEarnings = s.GrossEarnings,
                PFEmployee = s.PFEmployee,
                ESICEmployee = s.ESICEmployee,
                ProfessionalTax = s.ProfessionalTax,
                TDS = s.TDS,
                LoanRepayment = s.LoanRepayment,
                OtherDeductions = s.OtherDeductions,
                TotalDeductions = s.TotalDeductions,
                NetSalary = s.NetSalary,
                CTC = s.CTC,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                CreatedBy = s.CreatedBy,
                UpdatedBy = s.UpdatedBy
            }).ToList();
        }

        public async Task<CalculatedSalaryResponse> GenereateSalaryEmployee(CalculatedSalaryRequest request)
        {
            using var scope = _logger.BeginScope("SalaryGeneration|EmpId:{EmployeeId}|Month:{Month}|Year:{Year}",
                request.EmployeeId, request.Month, request.Year);

            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                _logger.LogInformation("🔹 Starting salary generation for EmployeeId={EmployeeId}", request.EmployeeId);

                // 1️⃣ Fetch Employee
                var employee = await _employeeService.GetByIdAsync(request.EmployeeId);
                if (employee == null)
                {
                    _logger.LogError("❌ Employee not found for Id={EmployeeId}", request.EmployeeId);
                    throw new InvalidOperationException($"Employee not found (Id: {request.EmployeeId})");
                }

                // 2️⃣ Fetch Salary Details
                var salary = await _employeeSalaryService.GetSalaryByEmployeeId(employee.Id);
                if (salary == null)
                {
                    _logger.LogError("❌ Salary details not found for EmployeeId={EmployeeId}", employee.Id);
                    throw new InvalidOperationException("Salary details not found for employee.");
                }
                int month = request.Month;
                int year = request.Year;


                // 3️⃣ Fetch Attendance (already calculated with deductions, OT, etc.)
                var attendance = await _attendanceRecordService.GetAttendanceRecordsForEmployeeMonthAsync(employee.Id, month, year);

                if (attendance == null || !attendance.Any())
                {
                    _logger.LogError("❌ Attendance records not found for EmployeeId={EmployeeId} | Month={Month} | Year={Year}", employee.Id, month, year);
                    throw new InvalidOperationException("Attendance records not found for employee.");
                }

                // ✅ Attendance is now ready for further processing
                _logger.LogInformation("Fetched {Count} attendance records for EmployeeId={EmployeeId} | Month={Month} | Year={Year}", attendance.Count, employee.Id, month, year);

                // 4️⃣ Fetch PaySchedule
                var paySchedule = await _payScheduleRepository.GetByIdAsync(employee.PayScheduleId);
                if (paySchedule == null)
                {
                    _logger.LogError("❌ PaySchedule not found for EmployeeId={EmployeeId}, PayScheduleId={PayScheduleId}", employee.Id, employee.PayScheduleId);
                    throw new InvalidOperationException("Pay schedule not found for employee.");
                }

                // 5️⃣ Determine working days
                List<string> workDays = null;
                int totalWorkingDays = paySchedule.OrganizationWorkingDays ?? 0;

                if (totalWorkingDays == 0 && paySchedule.WorkWeekDays != null && paySchedule.WorkWeekDays.Any(d => !string.IsNullOrWhiteSpace(d)))
                {
                    workDays = paySchedule.WorkWeekDays
                        .Where(d => !string.IsNullOrWhiteSpace(d))
                        .Select(d => d.ToUpper())
                        .ToList();

                    totalWorkingDays = Enumerable.Range(1, DateTime.DaysInMonth(request.Year, request.Month))
                        .Select(d => new DateTime(request.Year, request.Month, d))
                        .Count(d => workDays.Contains(d.DayOfWeek.ToString().Substring(0, 3).ToUpper()));
                }

                if (totalWorkingDays == 0)
                {
                    workDays = new List<string> { "MON", "TUE", "WED", "THU", "FRI" };
                    totalWorkingDays = Enumerable.Range(1, DateTime.DaysInMonth(request.Year, request.Month))
                        .Select(d => new DateTime(request.Year, request.Month, d))
                        .Count(d => workDays.Contains(d.DayOfWeek.ToString().Substring(0, 3).ToUpper()));
                }

                _logger.LogInformation("📅 TotalWorkingDays={TotalWorkingDays} for EmployeeId={EmployeeId}", totalWorkingDays, employee.Id);
                double daysPresent = 0;

                // 6️⃣ Compute days present and attendance deductions
                foreach (var record in attendance)
                {
                    // Get employee shift for that day
                    var shift = await _shiftService.GetShiftByEmployeeIdAsync(record.EmployeeId);

                    double shiftHours = 8; // default fallback if shift is null

                    if (shift != null)
                    {
                        // ShiftStart and ShiftEnd are non-nullable, subtract directly
                        shiftHours = (shift.ShiftEnd - shift.ShiftStart).TotalHours;

                        // safety fallback in case of weird data
                        if (shiftHours <= 0) shiftHours = 8;
                    }

                    double hoursWorked = record.TotalHoursWorked ?? 0;
                    daysPresent += hoursWorked / shiftHours;
                }
                int absentDays = totalWorkingDays - (int)daysPresent;
                decimal attendanceDeductions = (decimal)attendance.Sum(d => d.DeductionAmount ?? 0);

                _logger.LogInformation(
                    "✅ DaysPresent={DaysPresent}, AbsentDays={AbsentDays}, AttendanceDeductions={AttendanceDeductions}",
                    daysPresent, absentDays, attendanceDeductions
                );
                _logger.LogInformation("✅ DaysPresent={DaysPresent}, AbsentDays={AbsentDays}, AttendanceDeductions={AttendanceDeductions}",
                    daysPresent, absentDays, attendanceDeductions);

                // 7️⃣ Compute earnings
                decimal dailyBasic = totalWorkingDays > 0 ? salary.BasicSalary / totalWorkingDays : 0;
                decimal dailyHRA = totalWorkingDays > 0 ? salary.HRA / totalWorkingDays : 0;
                decimal dailyConveyance = totalWorkingDays > 0 ? salary.ConveyanceAllowance / totalWorkingDays : 0;
                decimal dailyFixed = totalWorkingDays > 0 ? salary.FixedAllowance / totalWorkingDays : 0;
                decimal dailyLeaveEncashment = totalWorkingDays > 0 ? salary.LeaveEncashment / totalWorkingDays : 0;
                decimal dailySpecialAllowance = totalWorkingDays > 0 ? salary.SpecialAllowance / totalWorkingDays : 0;

                decimal earnedBasic = dailyBasic * (decimal)daysPresent;
                decimal earnedHRA = dailyHRA * (decimal)daysPresent;
                decimal earnedConveyance = dailyConveyance * (decimal)daysPresent;
                decimal earnedFixed = dailyFixed * (decimal)daysPresent;
                decimal earnedLeaveEncashment = dailyLeaveEncashment * (decimal)daysPresent;
                decimal earnedSpecialAllowance = dailySpecialAllowance * (decimal)daysPresent;

                // 8️⃣ Overtime
                var otRecords = await _Otrepository.GetOTCalculationsByEmployeeAndMonthAsync(employee.Id, request.Month, request.Year, companyId);
                decimal earnedOT = otRecords?.Sum(o => o.OTAmount) ?? 0;
                decimal otHours = otRecords?.Sum(o => o.OTHours) ?? 0;

                _logger.LogInformation("⏱️ Overtime: Hours={OTHours}, Amount={OTAmount}", otHours, earnedOT);

                decimal grossEarnings = earnedBasic + earnedHRA + earnedConveyance + earnedFixed +
                                        salary.Bonus + salary.Arrears + earnedOT +
                                        earnedLeaveEncashment + earnedSpecialAllowance;

                _logger.LogInformation("📊 GrossEarnings={GrossEarnings}", grossEarnings);

                // 9️⃣ Deductions
                decimal loanRepayment = await _advancePaymentService.GetMonthlyLoanDeductionAsync(employee.Id, companyId, request.Month, request.Year);
                decimal totalDeductions = salary.PFEmployee + salary.ESICEmployee + salary.ProfessionalTax +
                                          salary.TDS + loanRepayment + salary.OtherDeductions +
                                          attendanceDeductions;

                decimal netSalary = grossEarnings - totalDeductions;
                _logger.LogInformation("🧾 TotalDeductions={TotalDeductions}, NetSalary={NetSalary}", totalDeductions, netSalary);

                // 10️⃣ Save / update salary record
                var monthlySalary = await _calculatedSalaryRepository.GetByEmployeeMonthYearAsync(employee.Id, request.Month, request.Year, companyId);
                var newSalary = new HIT.DAL.Models.SalaryCalculation.CalculatedSalary
                {
                    EmployeeId = employee.Id,
                    EmployeeCode=employee.EmployeeCode,
                    EmployeeName=employee.FullName,
                    Month = request.Month,
                    Year = request.Year,
                    TotalWorkingDays = totalWorkingDays,
                    AbsentDays = absentDays,
                    BasicSalary = earnedBasic,
                    HRA = earnedHRA,
                    ConveyanceAllowance = earnedConveyance,
                    FixedAllowance = earnedFixed,
                    LeaveEncashment = earnedLeaveEncashment,
                    SpecialAllowance = earnedSpecialAllowance,
                    Bonus = salary.Bonus,
                    Arrears = salary.Arrears,
                    OvertimeHours = otHours,
                    OvertimeAmount = earnedOT,
                    PFEmployee = salary.PFEmployee,
                    ESICEmployee = salary.ESICEmployee,
                    ProfessionalTax = salary.ProfessionalTax,
                    TDS = salary.TDS,
                    LoanRepayment = loanRepayment,
                    OtherDeductions = salary.OtherDeductions + attendanceDeductions,
                    GrossEarnings = grossEarnings,
                    TotalDeductions = totalDeductions,
                    NetSalary = netSalary,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    CompanyId = companyId,
                    CTC= salary.CTC
                };

                // Save to DB
                await _calculatedSalaryRepository.CreateCalculatedSalaryAsync(newSalary);

                // ---- SAVE INTO SALARY TABLE ----
                var salaryRequest = MapCalculatedToSalaryRequest(newSalary);
                await _salaryService.CreateOrUpdateSalaryAsync(salaryRequest);

                // Now map and return
                return MapToResponse(newSalary, salary.CTC);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Salary generation failed for EmployeeId={EmployeeId}, Month={Month}, Year={Year}",
                    request.EmployeeId, request.Month, request.Year);
                throw;
            }
        }

        private async Task<SalaryCalculationContext> BuildSalaryCalculationContextAsync(
    int employeeId,
    int month,
    int year)
        {
            int companyId = GetCurrentCompanyId();

            var result = new SalaryCalculationContext();

            // ============================
            // 1️⃣ EMPLOYEE + SALARY
            // ============================
            result.Employee = await _employeeService.GetByIdAsync(employeeId)
                ?? throw new InvalidOperationException($"Employee not found (Id: {employeeId})");

            result.Salary = await _employeeSalaryService.GetSalaryByEmployeeId(employeeId)
                ?? throw new InvalidOperationException($"Salary details not found for Employee {employeeId}");

            // ============================
            // 2️⃣ ATTENDANCE
            // ============================
            result.Attendance = await _attendanceRecordService
                .GetAttendanceRecordsForEmployeeMonthAsync(employeeId, month, year);

            if (result.Attendance == null || result.Attendance.Count == 0)
                throw new InvalidOperationException("No attendance found for employee.");

            // ============================
            // 3️⃣ PAY SCHEDULE
            // ============================
            result.PaySchedule = await _payScheduleService.GetByIdAsync(result.Employee.PayScheduleId)
                ?? throw new InvalidOperationException("PaySchedule not found.");

            // ============================
            // 4️⃣ TOTAL WORKING DAYS
            // ============================
            var ps = result.PaySchedule;

            int totalWorkingDays = ps.OrganizationWorkingDays ?? 0;

            if (totalWorkingDays == 0)
            {
                var workDays = ps.WorkWeekDays?
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.ToUpper())
                    .ToList() ?? new List<string> { "MON", "TUE", "WED", "THU", "FRI" };

                totalWorkingDays = Enumerable
                    .Range(1, DateTime.DaysInMonth(year, month))
                    .Count(day =>
                    {
                        var date = new DateTime(year, month, day);
                        var dow = date.DayOfWeek.ToString().Substring(0, 3).ToUpper();
                        return workDays.Contains(dow);
                    });
            }

            result.TotalWorkingDays = totalWorkingDays;

            // ============================
            // 5️⃣ DAYS PRESENT + DEDUCTIONS
            // ============================
            double daysPresent = 0;
            decimal attendanceDed = 0;

            foreach (var a in result.Attendance)
            {
                var shift = await _shiftService.GetShiftByEmployeeIdAsync(employeeId);

                double shiftHours = 8;
                if (shift != null)
                {
                    shiftHours = (shift.ShiftEnd - shift.ShiftStart).TotalHours;
                    if (shiftHours <= 0) shiftHours = 8;
                }

                daysPresent += (a.TotalHoursWorked ?? 0) / shiftHours;
                attendanceDed += (decimal)(a.DeductionAmount ?? 0);  // cast to decimal
            }


            result.DaysPresent = daysPresent;
            result.AbsentDays = totalWorkingDays - (int)daysPresent;
            result.AttendanceDeductions = attendanceDed;

            // ============================
            // 6️⃣ OVERTIME
            // ============================
            var otRecords = await _Otrepository
                .GetOTCalculationsByEmployeeAndMonthAsync(employeeId, month, year, companyId);

            result.OvertimeHours = otRecords?.Sum(o => o.OTHours) ?? 0;
            result.OvertimeAmount = otRecords?.Sum(o => o.OTAmount) ?? 0;

            // ============================
            // 7️⃣ LOAN REPAYMENT
            // ============================
            result.LoanRepayment = await _advancePaymentService
                .GetMonthlyLoanDeductionAsync(employeeId, companyId, month, year);

            return result;
        }
        private SalaryDetailsRequestDto MapCalculatedToSalaryRequest(CalculatedSalary calc)
        {
            return new SalaryDetailsRequestDto
            {
                EmployeeId = calc.EmployeeId,
                OrgId = calc.CompanyId,
                Month = calc.Month,
                Year = calc.Year,

                // Earnings
                BasicSalary = calc.BasicSalary,
                HRA = calc.HRA,
                ConveyanceAllowance = calc.ConveyanceAllowance,
                FixedAllowance = calc.FixedAllowance,
                Bonus = calc.Bonus,
                Arrears = calc.Arrears,
                OvertimeHours = calc.OvertimeHours,
                OvertimeRate = 0,
                LeaveEncashment = calc.LeaveEncashment,
                SpecialAllowance = calc.SpecialAllowance,

                // Deductions
                PFEmployee = calc.PFEmployee,
                ESICEmployee = calc.ESICEmployee,
                ProfessionalTax = calc.ProfessionalTax,
                TDS = calc.TDS,
                LoanRepayment = calc.LoanRepayment,
                OtherDeductions = calc.OtherDeductions,

                // Meta
                AbsentDays = calc.AbsentDays,
                TotalWorkingDays = calc.TotalWorkingDays,
                Status = 1,
                PaymentDate = null
            };
        }


        // Helper to map model to response
        private CalculatedSalaryResponse MapToResponse(HIT.DAL.Models.SalaryCalculation.CalculatedSalary data, decimal ctc)
        {
            return new CalculatedSalaryResponse
            {
                CalculatedSalaryId = data.CalculatedSalaryId,
                EmployeeId = data.EmployeeId,
                EmployeeCode = data.EmployeeCode,
                EmployeeName = data.EmployeeName,
                CompanyId = data.CompanyId,
                Month = data.Month,
                Year = data.Year,
                AbsentDays = data.AbsentDays,
                TotalWorkingDays = data.TotalWorkingDays,
                BasicSalary = data.BasicSalary,
                HRA = data.HRA,
                ConveyanceAllowance = data.ConveyanceAllowance,
                FixedAllowance = data.FixedAllowance,
                Bonus = data.Bonus,
                Arrears = data.Arrears,
                OvertimeHours = data.OvertimeHours,
                OvertimeRate = data.OvertimeRate,
                OvertimeAmount = data.OvertimeAmount,
                LeaveEncashment = data.LeaveEncashment,
                SpecialAllowance = data.SpecialAllowance,
                PFEmployee = data.PFEmployee,
                ESICEmployee = data.ESICEmployee,
                ProfessionalTax = data.ProfessionalTax,
                TDS = data.TDS,
                LoanRepayment = data.LoanRepayment,
                OtherDeductions = data.OtherDeductions,
                GrossEarnings = data.GrossEarnings,
                TotalDeductions = data.TotalDeductions,
                NetSalary = data.NetSalary,
                CTC = ctc,
                CreatedAt = data.CreatedAt,
                UpdatedAt = data.UpdatedAt,
                CreatedBy = data.CreatedBy,
                UpdatedBy = data.UpdatedBy
            };
        }


       

        public async Task<List<CalculatedSalaryResponse>> GetAllCalculatedSalariesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var salaryEntities = await _calculatedSalaryRepository.GetAllCalculatedSalariesAsync(companyId);

                return salaryEntities.Select(s => new CalculatedSalaryResponse
                {
                    CalculatedSalaryId = s.CalculatedSalaryId,
                    EmployeeId = s.EmployeeId,
                    EmployeeCode = s.EmployeeCode,
                    EmployeeName = s.EmployeeName,
                    CompanyId = s.CompanyId,
                    Month = s.Month,
                    Year = s.Year,
                    TotalWorkingDays = s.TotalWorkingDays,
                    AbsentDays = s.AbsentDays,
                    OvertimeHours = s.OvertimeHours,
                    OvertimeRate = s.OvertimeRate,
                    OvertimeAmount = s.OvertimeAmount,
                    BasicSalary = s.BasicSalary,
                    HRA = s.HRA,
                    ConveyanceAllowance = s.ConveyanceAllowance,
                    FixedAllowance = s.FixedAllowance,
                    Bonus = s.Bonus,
                    Arrears = s.Arrears,
                    LeaveEncashment = s.LeaveEncashment,
                    SpecialAllowance = s.SpecialAllowance,
                    GrossEarnings = s.GrossEarnings,
                    PFEmployee = s.PFEmployee,
                    ESICEmployee = s.ESICEmployee,
                    ProfessionalTax = s.ProfessionalTax,
                    TDS = s.TDS,
                    LoanRepayment = s.LoanRepayment,
                    OtherDeductions = s.OtherDeductions,
                    TotalDeductions = s.TotalDeductions,
                    NetSalary = s.NetSalary,
                    CTC = s.CTC,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    CreatedBy = s.CreatedBy,
                    UpdatedBy = s.UpdatedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllCalculatedSalariesAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<CalculatedSalaryResponse?> GetCalculatedSalaryByIdAsync(int calculatedSalaryId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var salaryEntity = await _calculatedSalaryRepository.GetCalculatedSalaryByIdAsync(calculatedSalaryId, companyId);

                if (salaryEntity == null)
                    return null;

                return new CalculatedSalaryResponse
                {
                    CalculatedSalaryId = salaryEntity.CalculatedSalaryId,
                    EmployeeId = salaryEntity.EmployeeId,
                    EmployeeCode = salaryEntity.EmployeeCode,
                    EmployeeName = salaryEntity.EmployeeName,
                    CompanyId = salaryEntity.CompanyId,
                    Month = salaryEntity.Month,
                    Year = salaryEntity.Year,
                    TotalWorkingDays = salaryEntity.TotalWorkingDays,
                    AbsentDays = salaryEntity.AbsentDays,
                    OvertimeHours = salaryEntity.OvertimeHours,
                    OvertimeRate = salaryEntity.OvertimeRate,
                    OvertimeAmount = salaryEntity.OvertimeAmount,
                    BasicSalary = salaryEntity.BasicSalary,
                    HRA = salaryEntity.HRA,
                    ConveyanceAllowance = salaryEntity.ConveyanceAllowance,
                    FixedAllowance = salaryEntity.FixedAllowance,
                    Bonus = salaryEntity.Bonus,
                    Arrears = salaryEntity.Arrears,
                    LeaveEncashment = salaryEntity.LeaveEncashment,
                    SpecialAllowance = salaryEntity.SpecialAllowance,
                    GrossEarnings = salaryEntity.GrossEarnings,
                    PFEmployee = salaryEntity.PFEmployee,
                    ESICEmployee = salaryEntity.ESICEmployee,
                    ProfessionalTax = salaryEntity.ProfessionalTax,
                    TDS = salaryEntity.TDS,
                    LoanRepayment = salaryEntity.LoanRepayment,
                    OtherDeductions = salaryEntity.OtherDeductions,
                    TotalDeductions = salaryEntity.TotalDeductions,
                    NetSalary = salaryEntity.NetSalary,
                    CTC = salaryEntity.CTC,
                    CreatedAt = salaryEntity.CreatedAt,
                    UpdatedAt = salaryEntity.UpdatedAt,
                    CreatedBy = salaryEntity.CreatedBy,
                    UpdatedBy = salaryEntity.UpdatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetCalculatedSalaryByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<CalculatedSalaryResponse>> GenerateOrUpdateSalaryForAllEmployees(int month, int year)
        {
            using var scope = _logger.BeginScope("BulkSalaryGeneration|Month:{Month}|Year:{Year}", month, year);

            try
            {
                int companyId = GetCurrentCompanyId();
                int statusId = await GetStatusIdAsync(companyId, "Processed");
                int userId = GetCurrentUserId();

                _logger.LogInformation("🚀 Starting bulk salary generation/update for CompanyId={CompanyId}, Month={Month}, Year={Year}", companyId, month, year);

                var employees = await _employeeService.GetAllAsync();
                if (employees == null || !employees.Any())
                {
                    _logger.LogWarning("No employees found for company {CompanyId}", companyId);
                    return new List<CalculatedSalaryResponse>();
                }

                var calculatedSalaries = new List<CalculatedSalary>();
                var responses = new List<CalculatedSalaryResponse>();

                var existingSalaries = (await _calculatedSalaryRepository.GetAllCalculatedSalariesAsync(companyId))
                    .Where(s => s.Month == month && s.Year == year)
                    .ToDictionary(s => s.EmployeeId, s => s);

                foreach (var employee in employees)
                {
                    try
                    {
                        var salary = await _employeeSalaryService.GetSalaryByEmployeeId(employee.Id);
                        if (salary == null) continue;

                        var attendance = await _attendanceRecordService.GetAttendanceRecordsForEmployeeMonthAsync(employee.Id, month, year);

                        var paySchedule = await _payScheduleRepository.GetByNameAsync("PaySchedule", companyId);
                        int totalWorkingDays = (paySchedule?.WorkWeekDays?.Any(d => !string.IsNullOrWhiteSpace(d)) ?? false)
                            ? Enumerable.Range(1, DateTime.DaysInMonth(year, month))
                                .Select(day => new DateTime(year, month, day))
                                .Count(d => paySchedule.WorkWeekDays.Contains(d.DayOfWeek.ToString().Substring(0, 3).ToUpper()))
                            : (int)(paySchedule?.OrganizationWorkingDays > 0 ? paySchedule.OrganizationWorkingDays : DateTime.DaysInMonth(year, month));

                        double totalDaysPresent = 0;

                        foreach (var record in attendance)
                        {
                            try
                            {
                                var shift = await _shiftService.GetShiftByEmployeeIdAsync(record.EmployeeId);
                                double shiftHours = (shift != null && (shift.ShiftEnd - shift.ShiftStart).TotalHours > 0)
                                    ? (shift.ShiftEnd - shift.ShiftStart).TotalHours
                                    : 8;

                                double hoursWorked = record.TotalHoursWorked ?? 0;
                                totalDaysPresent += hoursWorked / shiftHours;
                            }
                            catch (Exception exShift)
                            {
                                _logger.LogError(exShift, "Failed to process shift for EmployeeId={EmployeeId} on a day", employee.Id);
                            }
                        }

                        int absentDays = totalWorkingDays - (int)Math.Round(totalDaysPresent, MidpointRounding.AwayFromZero);
                        decimal attendanceDeductions = (decimal)attendance.Sum(d => d.DeductionAmount);

                        decimal dailyBasic = salary.BasicSalary / totalWorkingDays;
                        decimal dailyHRA = salary.HRA / totalWorkingDays;
                        decimal dailyConveyance = salary.ConveyanceAllowance / totalWorkingDays;
                        decimal dailyFixed = salary.FixedAllowance / totalWorkingDays;
                        decimal dailyLeaveEncashment = salary.LeaveEncashment / totalWorkingDays;
                        decimal dailySpecialAllowance = salary.SpecialAllowance / totalWorkingDays;

                        decimal earnedBasic = dailyBasic * (decimal)totalDaysPresent;
                        decimal earnedHRA = dailyHRA * (decimal)totalDaysPresent;
                        decimal earnedConveyance = dailyConveyance * (decimal)totalDaysPresent;
                        decimal earnedFixed = dailyFixed * (decimal)totalDaysPresent;
                        decimal earnedLeaveEncashment = dailyLeaveEncashment * (decimal)totalDaysPresent;
                        decimal earnedSpecialAllowance = dailySpecialAllowance * (decimal)totalDaysPresent;

                        var otRecords = await _Otrepository.GetOTCalculationsByEmployeeAndMonthAsync(employee.Id, month, year, companyId);
                        decimal earnedOT = otRecords?.Sum(o => o.OTAmount) ?? 0m;
                        decimal otHours = otRecords?.Sum(o => o.OTHours) ?? 0m;

                        decimal grossEarnings = earnedBasic + earnedHRA + earnedConveyance + earnedFixed +
                                                salary.Bonus + salary.Arrears + earnedOT +
                                                earnedLeaveEncashment + earnedSpecialAllowance;

                        decimal loanRepayment = await _advancePaymentService.GetMonthlyLoanDeductionAsync(employee.Id, companyId, month, year);
                        decimal totalDeductions = salary.PFEmployee + salary.ESICEmployee + salary.ProfessionalTax +
                                                  salary.TDS + loanRepayment + salary.OtherDeductions + attendanceDeductions;

                        decimal netSalary = grossEarnings - totalDeductions;

                        var calculatedSalary = new CalculatedSalary
                        {
                            EmployeeId = employee.Id,
                            EmployeeCode = employee.EmployeeCode,
                            EmployeeName = employee.FullName,
                            CompanyId = companyId,
                            Month = month,
                            Year = year,
                            BasicSalary = earnedBasic,
                            HRA = earnedHRA,
                            ConveyanceAllowance = earnedConveyance,
                            FixedAllowance = earnedFixed,
                            Bonus = salary.Bonus,
                            Arrears = salary.Arrears,
                            OvertimeHours = otHours,
                            OvertimeRate = salary.OvertimeRate,
                            OvertimeAmount = earnedOT,
                            LeaveEncashment = earnedLeaveEncashment,
                            SpecialAllowance = earnedSpecialAllowance,
                            PFEmployee = salary.PFEmployee,
                            ESICEmployee = salary.ESICEmployee,
                            ProfessionalTax = salary.ProfessionalTax,
                            TDS = salary.TDS,
                            LoanRepayment = loanRepayment,
                            OtherDeductions = salary.OtherDeductions + attendanceDeductions,
                            AbsentDays = absentDays,
                            TotalWorkingDays = totalWorkingDays,
                            GrossEarnings = grossEarnings,
                            TotalDeductions = totalDeductions,
                            NetSalary = netSalary,
                            StatusId = statusId,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = userId
                        };

                        if (existingSalaries.TryGetValue(employee.Id, out var existing))
                        {
                            calculatedSalary.CalculatedSalaryId = existing.CalculatedSalaryId;
                            calculatedSalary.UpdatedAt = DateTime.UtcNow;
                            calculatedSalary.UpdatedBy = userId;
                        }

                        calculatedSalaries.Add(calculatedSalary);

                        responses.Add(new CalculatedSalaryResponse
                        {
                            EmployeeId = employee.Id,
                            EmployeeCode = employee.EmployeeCode,
                            EmployeeName = employee.FullName,
                            CompanyId = companyId,
                            Month = month,
                            Year = year,
                            AbsentDays = absentDays,
                            TotalWorkingDays = totalWorkingDays,
                            BasicSalary = earnedBasic,
                            HRA = earnedHRA,
                            ConveyanceAllowance = earnedConveyance,
                            FixedAllowance = earnedFixed,
                            Bonus = salary.Bonus,
                            Arrears = salary.Arrears,
                            OvertimeHours = otHours,
                            OvertimeRate = salary.OvertimeRate,
                            OvertimeAmount = earnedOT,
                            LeaveEncashment = earnedLeaveEncashment,
                            SpecialAllowance = earnedSpecialAllowance,
                            PFEmployee = salary.PFEmployee,
                            ESICEmployee = salary.ESICEmployee,
                            ProfessionalTax = salary.ProfessionalTax,
                            TDS = salary.TDS,
                            LoanRepayment = loanRepayment,
                            OtherDeductions = salary.OtherDeductions + attendanceDeductions,
                            GrossEarnings = grossEarnings,
                            TotalDeductions = totalDeductions,
                            NetSalary = netSalary
                        });
                    }
                    catch (Exception exEmp)
                    {
                        _logger.LogError(exEmp, "Failed to generate/update salary for EmployeeId={EmployeeId}", employee.Id);
                    }
                }

                await _calculatedSalaryRepository.BulkInsertOrUpdateAsync(calculatedSalaries);

                _logger.LogInformation("🎯 Bulk salary generation/update completed for {Count} employees", calculatedSalaries.Count);
                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during bulk salary generation/update.");
                return new List<CalculatedSalaryResponse>();
            }
        }



        public async Task<bool> UpdateEmployeeESIC(int calculatedSalaryId, decimal esicAmount)
        {
            int userId = GetCurrentUserId();
            int affected = await _calculatedSalaryRepository.UpdateESICEmployeeAsync(calculatedSalaryId, esicAmount, userId);
            return affected > 0;
        }

        public async Task<bool> UpdateEmployeePF(int calculatedSalaryId, decimal pfAmount)
        {
            try
            {
                int userId = GetCurrentUserId();
                var companyId = GetCurrentCompanyId();

                var salary = await _calculatedSalaryRepository.GetCalculatedSalaryByIdAsync(calculatedSalaryId, companyId);
                if (salary == null)
                {
                    Console.WriteLine($"[UpdateEmployeePF] No CalculatedSalary record found for id={calculatedSalaryId} and companyId={companyId}.");
                    return false;
                }

                salary.PFEmployee = pfAmount;
                salary.TotalDeductions += pfAmount;
                salary.NetSalary = salary.GrossEarnings - salary.TotalDeductions;

                int affected = await _calculatedSalaryRepository.UpdatePFEmployeeAsync(
                    salary.CalculatedSalaryId, pfAmount, salary.TotalDeductions, salary.NetSalary, userId);

                if (affected == 0)
                    Console.WriteLine($"[UpdateEmployeePF] Update query affected 0 rows for CalculatedSalaryId={calculatedSalaryId}.");

                return affected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateEmployeePF] ERROR for CalculatedSalaryId={calculatedSalaryId}: {ex.Message}");
                throw new Exception($"Failed to update PF for CalculatedSalaryId={calculatedSalaryId}: {ex.Message}", ex);
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing.");
            return companyId.Value;
        }
    }
}
