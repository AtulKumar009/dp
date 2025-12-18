using Dapper;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using HIT.API.Middleware;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.AdvancePay;
using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.BLL.Interfaces.ApproverAllocation;
using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.BLL.Interfaces.BankDetailss;
using HIT.BLL.Interfaces.Biometric;
using HIT.BLL.Interfaces.Company;
using HIT.BLL.Interfaces.Document;
using HIT.BLL.Interfaces.Employee;
using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.BLL.Interfaces.EmployeeSalarySlip;
using HIT.BLL.Interfaces.EmployeeTravelLocation;
using HIT.BLL.Interfaces.ESI;
using HIT.BLL.Interfaces.Expenses;
using HIT.BLL.Interfaces.Forms;
using HIT.BLL.Interfaces.Leave_Policy;
using HIT.BLL.Interfaces.Location;
using HIT.BLL.Interfaces.ModuleMaster;
using HIT.BLL.Interfaces.OD;
using HIT.BLL.Interfaces.PF;
using HIT.BLL.Interfaces.Policy;
using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.BLL.Interfaces.Policy.Work_Type;
using HIT.BLL.Interfaces.PunchType;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.BLL.Interfaces.Salary;
using HIT.BLL.Interfaces.SalaryCalculation;
using HIT.BLL.Interfaces.SalaryStruct;
using HIT.BLL.Interfaces.ShiftMapping;
using HIT.BLL.Interfaces.StatusMaster;
using HIT.BLL.Interfaces.Subscription.ModuleInterface;
using HIT.BLL.Interfaces.Subscription.PaymentServie;
using HIT.BLL.Interfaces.Subscription.PlanModelInterface;
using HIT.BLL.Interfaces.SubscriptionService;
using HIT.BLL.Services;
using HIT.BLL.Services.AdvancePay;
using HIT.BLL.Services.ApprovalEngine;
using HIT.BLL.Services.ApprovalMaster;
using HIT.BLL.Services.ApproverAllocation;
using HIT.BLL.Services.Attendance;
using HIT.BLL.Services.AttendanceCalculation;
using HIT.BLL.Services.BankDetailss;
using HIT.BLL.Services.Biometric;
using HIT.BLL.Services.Company;
using HIT.BLL.Services.Document;
using HIT.BLL.Services.EmployeeLeave;
using HIT.BLL.Services.EmployeeSalarySlip;
using HIT.BLL.Services.EmployeeTravelLocation;
using HIT.BLL.Services.ESI;
using HIT.BLL.Services.Expenses;
using HIT.BLL.Services.Forms;
using HIT.BLL.Services.Leave_Policy;
using HIT.BLL.Services.Location;
using HIT.BLL.Services.ModuleMaster;
using HIT.BLL.Services.OD;
using HIT.BLL.Services.PF;
using HIT.BLL.Services.Policy;
using HIT.BLL.Services.Policy.AttendancePolicy;
using HIT.BLL.Services.Policy.Compliance;
using HIT.BLL.Services.Policy.LatePolicy;
using HIT.BLL.Services.Policy.Work_Type;
using HIT.BLL.Services.PunchType;
using HIT.BLL.Services.RoleListMaster;
using HIT.BLL.Services.Salary;
using HIT.BLL.Services.SalaryCalculation;
using HIT.BLL.Services.SalaryStruct;
using HIT.BLL.Services.ShiftMapping;
using HIT.BLL.Services.StatusMaster;
using HIT.BLL.Services.Subscription.ModuleService;
using HIT.BLL.Services.Subscription.PaymentServie;
using HIT.BLL.Services.Subscription.PlanService;
using HIT.BLL.Services.Subscription.SubscriptionService;
using HIT.Common.Exceptions;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.Common.Models;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.AdvancePay;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Interfaces.ApproverAllocation;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Interfaces.BankDetailss;
using HIT.DAL.Interfaces.Biometric;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Interfaces.Document;
using HIT.DAL.Interfaces.EmployeeAdditional;
using HIT.DAL.Interfaces.EmployeeSalarySlip;
using HIT.DAL.Interfaces.EmployeeTravelLocation;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Interfaces.Expenses;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Interfaces.Leave_Policy;
using HIT.DAL.Interfaces.Location;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Interfaces.OD;
using HIT.DAL.Interfaces.PF;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Interfaces.Policy.LatePolicy;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Interfaces.PunchType;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Interfaces.SalaryCalculation;
using HIT.DAL.Interfaces.SalaryStruct;
using HIT.DAL.Interfaces.ShiftMapping;
using HIT.DAL.Interfaces.StatusMaster;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using HIT.DAL.Repositories;
using HIT.DAL.Repositories.AdvancePay;
using HIT.DAL.Repositories.ApplyLeave;
using HIT.DAL.Repositories.ApprovalEngine;
using HIT.DAL.Repositories.ApproverAllocation;
using HIT.DAL.Repositories.Attendance;
using HIT.DAL.Repositories.AttendanceCalculation;
using HIT.DAL.Repositories.BankDetailss;
using HIT.DAL.Repositories.Biometric;
using HIT.DAL.Repositories.Company;
using HIT.DAL.Repositories.Document;
using HIT.DAL.Repositories.EmployeeAdditional;
using HIT.DAL.Repositories.EmployeeSalarySlip;
using HIT.DAL.Repositories.EmployeeTravelLocation;
using HIT.DAL.Repositories.ESI;
using HIT.DAL.Repositories.Expenses;
using HIT.DAL.Repositories.Forms;
using HIT.DAL.Repositories.Leave_Policy;
using HIT.DAL.Repositories.Location;
using HIT.DAL.Repositories.ModuleMaster;
using HIT.DAL.Repositories.OD;
using HIT.DAL.Repositories.PF;
using HIT.DAL.Repositories.Policy;
using HIT.DAL.Repositories.Policy.AttendancePolicy;
using HIT.DAL.Repositories.Policy.Compliance;
using HIT.DAL.Repositories.Policy.LatePolicy;
using HIT.DAL.Repositories.Policy.Work_Type;
using HIT.DAL.Repositories.PunchType;
using HIT.DAL.Repositories.RoleListMaster;
using HIT.DAL.Repositories.Salary;
using HIT.DAL.Repositories.SalaryCalculation;
using HIT.DAL.Repositories.SalaryStruct;
using HIT.DAL.Repositories.ShiftMapping;
using HIT.DAL.Repositories.StatusMaster;
using HIT.DAL.Repositories.Subscription.Module;
using HIT.DAL.Repositories.Subscription.Payment;
using HIT.DAL.Repositories.Subscription.PlanRepo;
using HIT.DAL.Repositories.Subscription.SubscriptionRepo;
using HIT.DAL.TypeHandlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Prometheus;
using Stripe;
using System.Data;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// ✅ Debug: Print connection string to verify database name
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine("🧠 Using DB Connection: " + connStr);

// ✅ 1. EF Core DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connStr));
// Initialize the connection helper
DbContextHelper.Initialize(builder.Configuration);

// ✅ 2. Config Bindings
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// ✅ 3. Repositories & Services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOTPRepository, OTPRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenHelper, TokenHelper>();
builder.Services.AddScoped<IEmailService, EmailHelper>();
builder.Services.AddScoped<ISmsService, TwilioSmsService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();



builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IPermissionService, PermissionService>();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
SqlMapper.AddTypeHandler(new JsonTypeHandler<AttendanceInputConfig>());
SqlMapper.AddTypeHandler(new JsonTypeHandler<EscalationConfig>());
SqlMapper.AddTypeHandler(new JsonTypeHandler<SalaryIntegrationConfig>());
SqlMapper.AddTypeHandler(new JsonTypeHandler<ExceptionHandlingConfig>());

builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

builder.Services.AddScoped<IPayScheduleRepository, PayScheduleRepository>();
builder.Services.AddScoped<IPayScheduleService, PayScheduleService>();
builder.Services.AddScoped<IRepository<PaySchedule>, PayScheduleRepository>();
builder.Services.AddScoped<IPayScheduleImportExportService, PayScheduleImportExportService>();
builder.Services.AddScoped<IImportExportService<PaySchedule>, ImportExportService<PaySchedule>>();
builder.Services.AddScoped<IDesignationRepository, DesignationRepository>();
builder.Services.AddScoped<IDesignationService, DesignationService>();
builder.Services.AddScoped<IWorkLocationRepository, WorkLocationRepository>();
builder.Services.AddScoped<IWorkLocationService, WorkLocationService>();

builder.Services.AddScoped<IShiftRepository, ShiftRepository>();
builder.Services.AddScoped<IShiftService, ShiftService>();
builder.Services.AddScoped<ITokenManager, TokenManager>();

builder.Services.AddScoped<IOrgComponentConfigService, OrgComponentConfigService>();
builder.Services.AddScoped<IOrgComponentConfigRepository, OrgComponentConfigRepository>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

builder.Services.AddScoped<ISalaryService, SalaryService>();
builder.Services.AddScoped<ISalaryRepository, SalaryRepository>();


builder.Services.AddScoped<IPersonalDetailsService, PersonalDetailsService>();
builder.Services.AddScoped<IPersonalDetailsRepository, PersonalDetailsRepository>();

// Weekend Policy Master
builder.Services.AddScoped<IWeekendPolicyMasterRepository, WeekendPolicyMasterRepository>();
builder.Services.AddScoped<IWeekendPolicyService, WeekendPolicyService>();

// Weekend Policy Mapping
builder.Services.AddScoped<IWeekendPolicyMappingRepository, WeekendPolicyMappingRepository>();
builder.Services.AddScoped<IWeekendPolicyMappingService, WeekendPolicyMappingService>();

builder.Services.AddScoped<IHolidayListService, HolidayListService>();
builder.Services.AddScoped<IHolidayListRepository, HolidayListRepository>();


builder.Services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
builder.Services.AddScoped<ILeaveTypeService, LeaveTypeService>();

builder.Services.AddScoped<IComplianceService, ComplianceService>();
builder.Services.AddScoped<IComplianceRepository, ComplianceRepository>();

builder.Services.AddScoped<IComplianceRuleDetailService, ComplianceRuleDetailService>();
builder.Services.AddScoped<IComplianceRuleDetailRepository, ComplianceRuleDetailRepository>();


builder.Services.AddScoped<IOTRateSlabMasterService, OTRateSlabMasterService>();
builder.Services.AddScoped<IOTRateSlabMasterRepository, OTRateSlabMasterRepository>();

builder.Services.AddScoped<IOTRateSlabAssignmentRuleRepository , OTRateSlabAssignmentRuleRepository>();
builder.Services.AddScoped<IOTRateSlabAssignmentRuleService, OTRateSlabAssignmentRuleService>();

builder.Services.AddScoped<IPaymentAdjustmentService, PaymentAdjustmentService>();
builder.Services.AddScoped<IPaymentAdjustmentRepository, PaymentAdjustmentRepository>();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryMasterRepository, CategoryRepository>();

builder.Services.AddScoped<IEmploymentTypeMasterService, EmploymentTypeMasterService>();
builder.Services.AddScoped<IEmploymentTypeMasterRepository, EmploymentTypeMasterRepository>();

builder.Services.AddScoped<IWorkNatureMasterService, WorkNatureMasterService>();
builder.Services.AddScoped<IWorkNatureMasterRepository, WorkNatureMasterRepository>();

builder.Services.AddScoped<IWorkTypeMasterService, WorkTypeMasterService>();
builder.Services.AddScoped<IWorkTypeMasterRepository, WorkTypeMasterRepository>();

builder.Services.AddScoped<ILatePolicyRepository, LatePolicyRepository>();
builder.Services.AddScoped<ILatePolicyService, LatePolicyService>();

builder.Services.AddScoped<IAttendancePolicyRepository, AttendancePolicyRepository>();
builder.Services.AddScoped<IAttendancePolicyService, AttendancePolicyService>();


builder.Services.AddScoped<IEmployeeSalarySlipRepository, EmployeeSalarySlipRepository>();
builder.Services.AddScoped<IEmployeeSalarySlipservice,EmployeeSalarySlipservice>();


builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyRepository,CompanyRepository>();

builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();

builder.Services.AddScoped<IEmployeeRoleMappingService, EmployeeRoleMappingService>();
builder.Services.AddScoped<IEmployeeRoleMappingRepository, EmployeeRoleMappingRepository>();
builder.Services.AddScoped<IEmployeeLeaveRepository, EmployeeLeaveRepository>();
builder.Services.AddScoped<IEmployeeLeaveService, EmployeeLeaveService>();


builder.Services.AddScoped<IUserRoleMappingRepository, UserRoleMappingRepository>();
builder.Services.AddScoped<IUserRoleMappingService, UserRoleMappingService>();

builder.Services.AddScoped<IStatusMasterService, StatusMasterService>();
builder.Services.AddScoped<IStatusMasterRespository, StatusMasterRespository>();

builder.Services.AddScoped<IRequestTypeMasterRepository, RequestTypeMasterRepository>();
builder.Services.AddScoped<IRequestTypeMasterService, RequestTypeMasterService>();

builder.Services.AddScoped<IGenericRequestRepository, GenericRequestRepository>();
builder.Services.AddScoped<IGenericRequestService, GenericRequestService>();

builder.Services.AddScoped<IApprovalMasterRepository, ApprovalMasterRepository>();
builder.Services.AddScoped<IApprovalMasterService, ApprovalMasterService>();

builder.Services.AddScoped<IApprovalRuleRoleRespository, ApprovalRuleRoleRepository>();
builder.Services.AddScoped<IApprovalRuleRoleService, ApprovalRuleRoleService>();

builder.Services.AddScoped<IApprovalRuleService, ApprovalRuleService>();
builder.Services.AddScoped<IApprovalRuleRepository, ApprovalRuleRepository>();


builder.Services.AddScoped< IBankDetailService, BankDetailService > ();
builder.Services.AddScoped<IBankDetailsRepository, BankDetailsRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<IModuleService, ModuleService>();

builder.Services.AddScoped<IAdvancePaymenService, AdvancePaymentService>();
builder.Services.AddScoped<IAdvancePaymentRepository, AdvancePaymentRepository>();

builder.Services.AddScoped<IOnDutyRepository, OnDutyRepository>();
builder.Services.AddScoped<IOnDutyService, OnDutyService>();


builder.Services.AddScoped<IPFSettingsRepository, PFSettingsRepository>();
builder.Services.AddScoped<IPFSettingsService, PFSettingsService>();

builder.Services.AddScoped<IPFEmployeeMappingRepository, PFEmployeeMappingRepository>();
builder.Services.AddScoped<IPFEmployeeMappingService, PFEmployeeMappingService>();

builder.Services.AddScoped<IPFTransactionRepository, PFTransactionRepository>();
builder.Services.AddScoped<IPFTransactionService, PFTransactionService>();


builder.Services.AddScoped<IContributionRuleService, ContributionRuleService>();
builder.Services.AddScoped<IContributionRuleRepository, ContributionRuleRepository>();

builder.Services.AddScoped<IOTCalculationRepository, OTCalculationRepository>();
builder.Services.AddScoped<IOTCalculationService, OTCalculationService>();
builder.Services.AddScoped<IOTSalaryRepository, OTSalaryRepository>();

builder.Services.AddScoped<IESIRuleRepository , ESIRuleRepository>();
builder.Services.AddScoped<IESIRuleService, ESIRuleService>();

builder.Services.AddScoped<IEmployeeESIDetailsRepository, EmployeeESIDetailsRepository>();
builder.Services.AddScoped<IEmployeeESIDetailsService, EmployeeESIDetailsService>();


builder.Services.AddScoped<IFieldMasterRepository, FieldMasterRepository>();
builder.Services.AddScoped<IFieldMasterService, FieldMasterService>();
builder.Services.AddScoped<IEmployeeOTPermissionRepository, EmployeeOTPermissionRepository>();
builder.Services.AddScoped<IEmployeeOTPermissionService, EmployeeOTPermissionService>();

builder.Services.AddScoped<IJobPostingRepository, JobPostingRepository>();
builder.Services.AddScoped<IJobPostingService, JobPostingService>();


builder.Services.AddScoped<IExperienceLetterRepository, ExperienceLetterRepository>();
builder.Services.AddScoped<IExperienceLetterService, ExperienceLetterService>();

builder.Services.AddScoped<IESIContributionTransactionRepository, ESIContributionTransactionRepository>();
builder.Services.AddScoped<IESIContributionTransactionService , ESIContributionTransactionService>();


builder.Services.AddScoped<IAttendanceRecordRepository, AttendanceRecordRepository>();
builder.Services.AddScoped<IAttendanceRecordService, AttendanceRecordService>();


builder.Services.AddScoped<IShiftSegmentRepository, ShiftSegmentRepository>();
builder.Services.AddScoped<IAttendanceRecordService, AttendanceRecordService>();

builder.Services.AddScoped<IEmployeeLatePolicyRepository, EmployeeLatePolicyRepository>();

builder.Services.AddScoped<IEmployeeAttendancePolicyMappingRepository, EmployeeAttendancePolicyMappingRepository>();
builder.Services.AddScoped<IEmployeeAttendancePolicyService, EmployeeAttendancePolicyService>();

builder.Services.AddScoped<IFieldMasterRepository, FieldMasterRepository>();
builder.Services.AddScoped<IFieldMasterService, FieldMasterService>();


builder.Services.AddScoped<IJobPostingRepository, JobPostingRepository>();
builder.Services.AddScoped<IJobPostingService, JobPostingService>();



builder.Services.AddScoped<IPunchTypeService, PunchTypeService>();
builder.Services.AddScoped<IPunchTypeRepository, PunchTypeRepository>();

builder.Services.AddScoped<IOTCalculationRepository, OTCalculationRepository>();
builder.Services.AddScoped<IOTCalculationService, OTCalculationService>();


builder.Services.AddScoped<IHeadersRepository, HeadersRepository>();
builder.Services.AddScoped<IHeaderService, HeaderService>();

builder.Services.AddScoped<IExpenseDetailsRepository, ExpenseDetailsRepository>();
builder.Services.AddScoped<IExpenseDetailsService, ExpenseDetailsService>();

builder.Services.AddScoped<IAttendanceCalculationResultRepository, AttendanceCalculationResultRepository>();
builder.Services.AddScoped<IAttendanceCalculationResultService, AttendanceCalculationResultService>();

builder.Services.AddScoped<IEmployeeShiftMappingRepository, EmployeeShiftMappingRepository>();
builder.Services.AddScoped<IEmployeeShiftMappingService, EmployeeShiftMappingService>();


builder.Services.AddScoped<IEmployeeSalaryRepository, EmployeeSalaryRepository>();
builder.Services.AddScoped<IEmployeeSalaryService, EmployeeSalaryService>();

builder.Services.AddScoped<ICalculatedSalaryRepository, CalculatedSalaryRepository>();
builder.Services.AddScoped<ICalculatedSalaryService, CalculatedSalaryService>();

builder.Services.AddScoped<IModuleSoftwareRepository, ModuleSoftwareRepository>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IModuleSoftwareService, ModuleSoftwareService>();
builder.Services.AddScoped<IPlanService, PlanServicePlan>();
builder.Services.AddScoped<IOwnerSubscriptionService, OwnerSubscriptionService>();
builder.Services.AddScoped<IUserSubscriptionService, UserSubscriptionService>();
builder.Services.AddScoped<IPaymentService,PaymentService>();

builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IDocumnetRepository, DocumnetRepository>();

builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationService, LocationService>();

builder.Services.AddScoped<IEmployeeTravelLocationRepository, EmployeeTravelLocationRepository>();
builder.Services.AddScoped<IEmployeeTravelLocationService, EmployeeTravelLocationService>();

builder.Services.AddScoped<IBiometricAttendanceService, BiometricAttendanceService>();
builder.Services.AddScoped<IBiometricRepository, BiometricRepository>();

builder.Services.AddScoped<IGenericRequestStatusSyncService, GenericRequestStatusSyncService>();
builder.Services.AddScoped<IRequestTypeRepository, RequestTypeRepository>();

builder.Services.AddScoped<IEmployeeLeaveAllocationRepository, EmployeeLeaveAllocationRepository>();
builder.Services.AddScoped<IEmployeeLeaveAllocationService, EmployeeLeaveAllocationService>();
builder.Services.AddScoped<IEmployeeApproverAllocationRepository, EmployeeApproverAllocationRepository>();
builder.Services.AddScoped<IEmployeeApproverAllocationService, EmployeeApproverAllocationService>();


builder.Services.AddScoped<IEmployeeWorkTypeRepository, EmployeeWorkTypeRepository>();
builder.Services.AddScoped<IEmployeeWorkTypeService, EmployeeWorkTypeService>();


builder.Services.AddScoped<IAttendanceServiceMachine, AttendanceServiceMachine>();
builder.Services.AddScoped<IAttendanceRepositoryMachine, AttendanceRepositoryMachine>();

builder.Services.AddScoped<IEmployeeDeviceMapRepository, EmployeeDeviceMapRepository>();
builder.Services.AddScoped<IEmployeeDeviceMapService, EmployeeDeviceMapService>();


builder.Services.AddScoped<ILeavePolicyRepository, LeavePolicyRepository>();
builder.Services.AddScoped<ILeavePolicyService, LeavePolicyService>();

builder.Services.AddScoped<IEmployeeLeavePolicyAllocationService, EmployeeLeavePolicyAllocationService>();
builder.Services.AddScoped<IEmployeeLeavePolicyAllocationRepository, EmployeeLeavePolicyAllocationRepository>();


builder.Services.AddScoped<ISalaryCalculationTypeConfigRepository, SalaryCalculationTypeConfigRepository>();
builder.Services.AddScoped<ISalaryCalculationTypeConfigService, SalaryCalculationTypeConfigService>();


builder.Services.AddScoped<IAttendanceSalaryRuleRepository, AttendanceSalaryRuleRepository>();
builder.Services.AddScoped<IAttendanceSalaryRuleService, AttendanceSalaryRuleService>();

builder.Services.AddScoped<IDynamicSalaryRuleRepository, DynamicSalaryRuleRepository>();
builder.Services.AddScoped<IDynamicSalaryRuleService, DynamicSalaryRuleService>();



// Letter Type Master
builder.Services.AddScoped<ILetterTypeRepository, LetterTypeRepository>();
builder.Services.AddScoped<ILetterTypeService, LetterTypeService>();
// LETTER MASTER DI
builder.Services.AddScoped<ILetterMasterRepository, LetterMasterRepository>();
builder.Services.AddScoped<ILetterMasterService, LetterMasterService>();
//Offer Letter 
builder.Services.AddScoped<IOfferLetterService, OfferLetterService>();
builder.Services.AddScoped<IOfferLetterRepository, OfferLetterRepository>();
//Letter of Intent 
builder.Services.AddScoped<ILetterOfIntentService, LetterOfIntentService>();
builder.Services.AddScoped<ILetterOfIntentRepository, LetterOfIntentRepository>();
//Appointment Letter
builder.Services.AddScoped<IAppointmentLetterRepository, AppointmentLetterRepository>();
builder.Services.AddScoped<IAppointmentLetterService, AppointmentLetterService>();
//Confirmation Letter
builder.Services.AddScoped<IConfirmationLetterRepository, ConfirmationLetterRepository>();
builder.Services.AddScoped<IConfirmationLetterService, ConfirmationLetterService>();
// Increment Letter 
builder.Services.AddScoped<IIncrementLetterRepository, IncrementLetterRepository>();
builder.Services.AddScoped<IIncrementLetterService, IncrementLetterService>();
// Promotion Letter
builder.Services.AddScoped<IPromotionLetterRepository, PromotionLetterRepository>();
builder.Services.AddScoped<IPromotionLetterService, PromotionLetterService>();
// Relieving Letter
builder.Services.AddScoped<IRelievingLetterRepository, RelievingLetterRepository>();
builder.Services.AddScoped<IRelievingLetterService, RelievingLetterService>();
// Experience Letter
builder.Services.AddScoped<IExperienceLetterRepository, ExperienceLetterRepository>();
builder.Services.AddScoped<IExperienceLetterService, ExperienceLetterService>();
// Full & Final
builder.Services.AddScoped<IFullFinalLetterRepository, FullFinalLetterRepository>();
builder.Services.AddScoped<IFullFinalLetterService, FullFinalLetterService>();
// Payslip Template 
builder.Services.AddScoped<IPayslipTemplateRepository, PayslipTemplateRepository>();
builder.Services.AddScoped<IPayslipTemplateService, PayslipTemplateService>();

builder.Services.AddScoped<IOrganizationProfileRepository, OrganizationProfileRepository>();
builder.Services.AddScoped<IOrganizationProfileService, OrganizationProfileService>();



builder.Services.AddHttpClient<GeoLocationService>();
builder.Services.AddHttpContextAccessor();

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;


// ✅ 4. Dapper connection
builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(connStr));

// ✅ 5. JWT Config
var jwtKey = builder.Configuration["Jwt:Key"];
var key = Encoding.UTF8.GetBytes(jwtKey!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = ctx =>
            {
                var companyIdClaim = ctx.Principal?.Claims.FirstOrDefault(
                    c => c.Type == "CompanyId" || c.Type.EndsWith("/CompanyId")
                );
                if (companyIdClaim != null)
                {
                    var claimsIdentity = (ClaimsIdentity)ctx.Principal.Identity!;
                    if (!claimsIdentity.HasClaim(c => c.Type == "CompanyId"))
                        claimsIdentity.AddClaim(new Claim("CompanyId", companyIdClaim.Value));
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// ✅ 6. Middleware: CORS, JSON, Cache
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddMemoryCache();
var encryptionKey = builder.Configuration["Encryption:AesKey"];
AesEncryptionHelper.Initialize(encryptionKey);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ✅ Add SignalR for live logging
builder.Services.AddSignalR();

// ✅ 7. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HIT API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer' followed by your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];
builder.Services.AddHttpContextAccessor();
// ✅ Before Build
builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PayloadSerializerOptions.WriteIndented = false;
    });

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// ✅ 8. DB Ensure
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    app.UseSwagger();
    app.UseSwaggerUI();
}



// ✅ Swagger for all environments
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HIT API v1");
    c.RoutePrefix = "docs";
});
app.UseCors("AllowAll");
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseHttpMetrics();
app.UseStaticFiles(); // ✅ allow logs.html
app.UseRouting();
app.UseAuthentication();
//app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RateLimitMiddleware>();
app.UseAuthorization();
app.UseMiddleware<SubscriptionMiddleware>();

app.MapControllers();
app.MapHub<HIT.API.Hubs.LogHub>("/logHub").AllowAnonymous(); // ✅ key fix
app.MapMetrics();

// ✅ SignalR Hub for live logs
// ✅ Run app
app.Run();
