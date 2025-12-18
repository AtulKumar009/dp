using ClosedXML.Excel;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Department;
using HIT.Common.DTOs.Employee;
using HIT.Common.DTOs.ESI;
using HIT.Common.DTOs.PF;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.Company;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.Json;

namespace HIT.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IEmailService _emailService;
        private readonly IDepartmentRepository _deptRepo;
        private readonly IPayScheduleRepository _payScheduleRepo;
        private readonly IDesignationRepository _designationRepo;
        private readonly IWorkLocationRepository _locationRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly ILogger<EmployeeService> _logger;
        private readonly Interfaces.PF.IPFEmployeeMappingService _pfEmployeeService;
        private readonly Interfaces.ESI.IEmployeeESIDetailsService _esiEmployeeService;

        public EmployeeService(
            IEmployeeRepository repo,
            IEmailService emailService,
            ICloudinaryService cloudinaryService,
            IDepartmentRepository deptRepo,
            IDesignationRepository designationRepo,
            IWorkLocationRepository locationRepo,
            IPayScheduleRepository payScheduleRepository,
            ICompanyRepository companyRepo,
            ILogger<EmployeeService> logger,
            Interfaces.PF.IPFEmployeeMappingService pfEmployeeService,
            Interfaces.ESI.IEmployeeESIDetailsService esiEmployeeService,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repo = repo;
            _emailService = emailService;
            _cloudinaryService = cloudinaryService;
            _deptRepo = deptRepo;
            _designationRepo = designationRepo;
            _locationRepo = locationRepo;
           _payScheduleRepo = payScheduleRepository;
            _companyRepo = companyRepo;
            _httpContextAccessor = httpContextAccessor;
            _pfEmployeeService = pfEmployeeService;
            _esiEmployeeService = esiEmployeeService;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }

        public async Task<string> UpdateProfileImageAsync(
    int employeeId,
    Stream imageStream,
    string fileName,
    string contentType)
        {
            try
            {
                _logger.LogInformation(
                    "Updating profile image for EmployeeId={EmployeeId}",
                    employeeId);

                // 1️⃣ Validate employee exists
                var employee = await _repo.GetByIdAsync(employeeId);
                if (employee == null)
                    throw new KeyNotFoundException($"Employee {employeeId} not found.");

                // 2️⃣ Upload image to Cloudinary
                var imageUrl = await _cloudinaryService.UploadImageAsync(
                    imageStream,
                    fileName);

                if (string.IsNullOrWhiteSpace(imageUrl))
                    throw new Exception("Cloudinary image upload failed.");

                // 3️⃣ Persist image metadata (old image auto-deactivated in repo)
                var employeeImage = new EmployeeImage
                {
                    EmployeeId = employeeId,
                    ImageUrl = imageUrl,
                    ImageCategory = "Profile",
                    CreatedBy = GetCurrentUserId(),
                    CompanyId = GetCurrentCompanyId()
                };

                await _repo.CreateProfileImageforEmployee(employeeImage);

                _logger.LogInformation(
                    "Profile image updated successfully for EmployeeId={EmployeeId}",
                    employeeId);

                return imageUrl;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to update profile image for EmployeeId={EmployeeId}",
                    employeeId);

                throw new Exception(
                    "Unable to update profile image. Please try again later.");
            }
        }
        public async Task<byte[]> ExportComplianceTemplateAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("Starting ExportComplianceTemplateAsync");

                // 1️⃣ Fetch all employees of the company
                var employees = await _repo.GetAllByCompanyIdAsync(companyId);

                if (employees == null || !employees.Any())
                    throw new Exception("No employees found.");

                // 2️⃣ Fetch PF + ESI data
                var pfList = await _pfEmployeeService.GetAllPFEmployeeMappingAsync();
                var esiList = await _esiEmployeeService.GetAllEmployeeESIDetails();

                // 3️⃣ Build export list
                var exportList = employees.Select(emp =>
                {
                    var pf = pfList.FirstOrDefault(x => x.EmployeeId == emp.Id);
                    var esi = esiList.FirstOrDefault(x => x.EmployeeId == emp.Id);

                    return new ComplianceTemplateExportModel
                    {
                        EmployeeCode = emp.EmployeeCode,
                        EmployeeName = emp.FullName,

                        // ⭐ PF Details
                        PFNumber = pf?.PfNumber ?? "",
                        IsPFOptOut = pf?.IsOptedOut == true ? "True" : "False",
                        PFSettingsId = pf?.PFSettingsId?.ToString() ?? "",

                        // ⭐ ESI Details
                        ESINumber = esi?.ESINumber ?? "",
                        ESIApplicable = esi?.IsApplicable == true ? "True" : "False",
                        ESICoverageStart = esi?.CoverageStartDate.ToString("yyyy-MM-dd") ?? ""
                    };
                }).ToList();

                // 4️⃣ Export to excel
                var fileBytes = ExcelHelper.ExportToExcel(exportList, "Compliance Template");

                _logger.LogInformation("Compliance template exported successfully.");
                return fileBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to export compliance template.");
                throw new Exception("Could not generate compliance template Excel. " + ex.Message);
            }
        }

        public async Task<EmployeeComplianceImportSummary> ImportComplianceAsync(Stream fileStream)
        {
            var summary = new EmployeeComplianceImportSummary();

            try
            {
                int companyId = GetCurrentCompanyId();

                // 1️⃣ Import Excel
                List<EmployeeComplianceImportRow> rows;
                try
                {
                    rows = ExcelHelper.ImportFromExcel<EmployeeComplianceImportRow>(fileStream);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to parse Excel file");
                    summary.Errors.Add("Invalid Excel format: " + ex.Message);
                    return summary;
                }

                // 2️⃣ Load all employees at once
                var allEmployees = await _repo.GetAllByCompanyIdAsync(companyId);

                // 3️⃣ Process rows
                foreach (var item in rows)
                {
                    try
                    {
                        summary.Total++;

                        if (string.IsNullOrWhiteSpace(item.EmployeeCode))
                        {
                            summary.Errors.Add("Missing EmployeeCode in Excel row.");
                            continue;
                        }

                        var employee = allEmployees.FirstOrDefault(e =>
                            e.EmployeeCode.Equals(item.EmployeeCode, StringComparison.OrdinalIgnoreCase));

                        if (employee == null)
                        {
                            summary.Errors.Add($"Employee not found: {item.EmployeeCode}");
                            continue;
                        }

                        // ================================
                        // 🔵 PF SECTION (Create or Update)
                        // ================================
                        if (!string.IsNullOrWhiteSpace(item.PFNumber))
                        {
                            var existingPF = await _pfEmployeeService.GetPFEmployeeMappingByIdAsync(employee.Id);

                            if (existingPF == null)
                            {
                                // 👶 Create new PF record
                                await _pfEmployeeService.CreatePFEmployeeMappingAsync(
                                    new createPFEmployeeMappingRequest
                                    {
                                        EmployeeId = employee.Id,
                                        PfNumber = item.PFNumber,
                                        IsOptedOut = item.IsPFOpOut ?? false,
                                        PFSettingsId = (int)item.PFSettingsId,
                                        EffectiveFrom = DateTime.UtcNow
                                    });

                                summary.UpdatedPF++;
                            }
                            else
                            {
                                // 🔄 Update existing PF record
                                await _pfEmployeeService.UpdatePFEmployeeMappingAsync(
                                    existingPF.PFEmployeeMappingId,
                                    new updatePFEmployeeMappingRequest
                                    {
                                        EmployeeId = employee.Id,
                                        PfNumber = item.PFNumber,
                                        IsOptedOut = item.IsPFOpOut ?? false,
                                        PFSettingsId = item.PFSettingsId,
                                        EffectiveFrom = DateTime.UtcNow
                                    });

                                summary.UpdatedPF++;
                            }
                        }

                        // ------------------ ESI SECTION ------------------
                        if (!string.IsNullOrWhiteSpace(item.ESINumber))
                        {
                            var existingESI = await _esiEmployeeService.GetEmployeeESIDetailsByEmployeeIdAsync(employee.Id);

                            // Get raw value from Excel row
                            bool esiApplicableBool = true; // default
                            if (!string.IsNullOrWhiteSpace(item.ESIApplicableRaw))
                            {
                                esiApplicableBool = item.ESIApplicableRaw.Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase);
                            }

                           

                            // Use this in your request
                            var esiRequest = new EmployeeESIDetailsRequest
                            {
                                EmployeeId = employee.Id,
                                ESINumber = item.ESINumber,
                                IsApplicable = esiApplicableBool,
                                CoverageStartDate = item.ESICoverageStart ?? DateTime.UtcNow
                            };

                            if (existingESI == null)
                            {
                                await _esiEmployeeService.CreateEmployeeESIDetails(esiRequest);
                            }
                            else
                            {
                                await _esiEmployeeService.UpdateEmployeeESIDetailsAsync(existingESI.EmployeeESIId, esiRequest);
                            }

                            summary.UpdatedESI++;
                        }
                    
                    }
                    catch (Exception ex)
                    {
                        summary.Errors.Add($"{item.EmployeeCode} - {ex.Message}");
                        _logger.LogError(ex, "Import error for Employee {code}", item.EmployeeCode);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Critical import failure");
                summary.Errors.Add("Critical Error: " + ex.Message);
            }

            return summary;
        }
   
        public async Task<int> CreateAsync(EmployeeRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("Starting CreateAsync for CompanyId={CompanyId}", companyId);

                // Check duplicates
                var existingEmployees = await _repo.GetAllByCompanyIdAsync(companyId);

                if (existingEmployees.Any(e =>
                        e.WorkEmail.Equals(request.WorkEmail, StringComparison.OrdinalIgnoreCase) ||
                        e.EmployeeCode.Equals(request.EmployeeCode, StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.LogWarning(
                        "Duplicate employee detected for CompanyId={CompanyId}. Email={Email}, Code={Code}",
                        companyId, request.WorkEmail, request.EmployeeCode);

                    throw new EmployeeAlreadyExistsException(
                        "An employee with the same Email or Employee Code already exists.");
                }

                // Map + Create
                var model = MapToModel(request, companyId);
                int employeeId = await _repo.CreateAsync(model);

                _logger.LogInformation(
                    "Employee created successfully. EmployeeId={EmployeeId}, CompanyId={CompanyId}",
                    employeeId, companyId);

                // Send setup email (if enabled)
                if (request.PortalAccessEnabled)
                {
                    _logger.LogInformation(
                        "Portal access enabled. Sending setup email to {Email} for EmployeeId={EmployeeId}",
                        request.WorkEmail, employeeId);

                    await SendSetupEmailAsync(request.WorkEmail, request.FullName, employeeId);
                }

                return employeeId;
            }
            catch (EmployeeAlreadyExistsException ex)
            {
                // specific exception logging — cleaner than wrapping in a generic one
                _logger.LogWarning(ex,
                    "CreateAsync failed due to duplicate employee. Email={Email}, Code={Code}",
                    request.WorkEmail, request.EmployeeCode);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error in CreateAsync for CompanyId={CompanyId}. Message={Message}",
                    GetCurrentCompanyId(), ex.Message);

                throw;
            }
        }


        // Custom exception class (add inside the same namespace at the bottom)
        public class EmployeeAlreadyExistsException : Exception
        {
            public EmployeeAlreadyExistsException(string message) : base(message) { }
        }

        public async Task<bool> UpdateAsync(int id, EmployeeRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Update request cannot be null.");

            try
            {
                int companyId = GetCurrentCompanyId();

                // Map request to model
                var model = MapToModel(request, companyId);
                model.Id = id;
                model.CompanyId = companyId; // Ensure company consistency

                // Attempt update
                bool updated = await _repo.UpdateAsync(model);

                if (!updated)
                    throw new KeyNotFoundException($"Employee with ID {id} does not exist or cannot be updated.");

                return true;
            }
            catch (ArgumentNullException)
            {
                // Already user-friendly, just rethrow
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Catch any unexpected error and wrap in a friendly message
                throw new InvalidOperationException("An error occurred while updating the employee. Please try again.", ex);
            }
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching employee by ID={Id}", id);

                var employee = await _repo.GetByIdAsync(id);
                if (employee == null)
                {
                    _logger.LogWarning("Employee not found with ID={Id}", id);
                    throw new KeyNotFoundException($"Employee with ID {id} was not found.");
                }

                // 👇 fetch image separately
                var profileImage = await _repo
                    .GetActiveEmployeeImageAsync(employee.Id, "Profile");

                return MapToResponse(employee, profileImage);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetByIdAsync for ID={Id}", id);
                throw new Exception("Failed to fetch employee details. Please try again later.");
            }
        }


        public async Task<List<EmployeeResponse>> GetAllAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("Fetching all employees for CompanyId={CompanyId}", companyId);

                var employees = await _repo.GetAllByCompanyIdAsync(companyId);

                if (employees == null || !employees.Any())
                    return new List<EmployeeResponse>();

                // 👇 fetch all profile images in ONE call
                var images = await _repo.GetActiveEmployeeImagesByEmployeeIdsAsync(
                    employees.Select(e => e.Id),
                    "Profile");

                var imageLookup = images
                    .GroupBy(i => i.EmployeeId)
                    .ToDictionary(g => g.Key, g => g.First());

                return employees.Select(emp =>
                {
                    imageLookup.TryGetValue(emp.Id, out var profileImage);
                    return MapToResponse(emp, profileImage);
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error in GetAllAsync for CompanyId={CompanyId}",
                    GetCurrentCompanyId());

                throw new Exception("Unable to load employees right now. Please try again later.");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<EmployeeImportSummary> ImportAsync(List<EmployeeImportRequest> list)
        {
            var summary = new EmployeeImportSummary { TotalProcessed = list.Count };
            int companyId = GetCurrentCompanyId();

            _logger.LogInformation("🚀 Starting employee import | Total={Count}", list.Count);

            // Cache version
            var existingEmployees = await _repo.GetAllByCompanyIdAsync(companyId);

            foreach (var item in list)
            {
                try
                {
                    _logger.LogInformation("🔍 Processing employee | Code={Code}, Email={Email}",
                        item.EmployeeCode, item.WorkEmail);

                    // Aadhaar cleanup
                    // Force Aadhaar to string and remove scientific notation issues
                    if (!string.IsNullOrWhiteSpace(item.AadhaarCardNumber))
                    {
                        // Remove whitespace
                        item.AadhaarCardNumber = item.AadhaarCardNumber.Trim();

                        // If Excel parsed as number, convert safely
                        if (double.TryParse(item.AadhaarCardNumber, out double numeric))
                        {
                            item.AadhaarCardNumber = numeric.ToString("0"); // ensures full digits
                        }
                    }

                    // Check if employee exists
                    var existing = existingEmployees.FirstOrDefault(e =>
                        e.WorkEmail.Equals(item.WorkEmail, StringComparison.OrdinalIgnoreCase) ||
                        e.EmployeeCode.Equals(item.EmployeeCode, StringComparison.OrdinalIgnoreCase));

                    // ------------------------------
                    // Department
                    // ------------------------------
                    var dept = await _deptRepo.GetByNameAsync(item.DepartmentName, companyId);
                    if (dept == null)
                    {
                        _logger.LogInformation("📁 Creating new Department: {Dept}", item.DepartmentName);

                        int id = await _deptRepo.CreateAsync(new Department { Name = item.DepartmentName }, companyId);
                        dept = await _deptRepo.GetByIdAsync(id, companyId);
                        summary.CreatedDepartments.Add(item.DepartmentName);

                        _logger.LogInformation("✔ Department created | Name={Name}, Id={Id}", item.DepartmentName, id);
                    }

                    // ------------------------------
                    // Designation
                    // ------------------------------
                    var desig = await _designationRepo.GetByTitleAsync(item.DesignationTitle, companyId);
                    if (desig == null)
                    {
                        _logger.LogInformation("📌 Creating new Designation: {Desig}", item.DesignationTitle);

                        int id = await _designationRepo.CreateAsync(new Designation
                        {
                            Title = item.DesignationTitle,
                            CompanyId = companyId
                        });

                        desig = await _designationRepo.GetByIdAsync(id);
                        summary.CreatedDesignations.Add(item.DesignationTitle);

                        _logger.LogInformation("✔ Designation created | Title={Title}, Id={Id}",
                            item.DesignationTitle, id);
                    }

                    // ------------------------------
                    // Work Location
                    // ------------------------------
                    var location = await _locationRepo.GetByNameAsync(item.WorkLocationName, companyId);
                    if (location == null)
                    {
                        _logger.LogInformation("📍 Creating new Work Location: {Loc}", item.WorkLocationName);

                        int id = await _locationRepo.CreateAsync(new WorkLocation
                        {
                            Name = item.WorkLocationName,
                            AddressLine1 = "NA",
                            City = "NA",
                            State = "NA",
                            PinCode = "000000",
                            CompanyId = companyId
                        });

                        location = await _locationRepo.GetByIdAsync(id);
                        summary.CreatedWorkLocations.Add(item.WorkLocationName);

                        _logger.LogInformation("✔ Work Location created | Name={Name}, Id={Id}",
                            item.WorkLocationName, id);
                    }

                    // ------------------------------
                    // Pay Schedule
                    // ------------------------------
                    var paySchedule = await _payScheduleRepo.GetByNameAsync(item.PayScheduleName, companyId);
                    if (paySchedule == null)
                    {
                        _logger.LogInformation("⏱ Creating new Pay Schedule: {PS}", item.PayScheduleName);

                        int id = await _payScheduleRepo.CreateAsync(new PaySchedule
                        {
                            Name = item.PayScheduleName,
                            WorkWeekDays = new List<string>(),
                            SalaryBasedOn = "Fixed",
                            OrganizationWorkingDays = 30,
                            PayOnType = "SpecificDay",
                            SpecificPayDay = 1,
                            FirstPayrollStartFrom = DateTime.UtcNow,
                            PayFrequency = "Monthly",
                            CompanyId = companyId
                        });

                        paySchedule = await _payScheduleRepo.GetByIdAsync(id);
                        summary.CreatedPaySchedules.Add(item.PayScheduleName);

                        _logger.LogInformation("✔ Pay Schedule created | Name={Name}, Id={Id}",
                            item.PayScheduleName, id);
                    }

                    // Assign ID for new employee
                    item.PayScheduleId = paySchedule.Id;

                    // ------------------------------
                    // UPDATE FLOW
                    // ------------------------------
                    if (existing != null)
                    {
                        _logger.LogInformation("🔄 Updating existing employee | Code={Code}", existing.EmployeeCode);

                        existing.FullName = item.FullName;
                        existing.DateOfJoining = item.DateOfJoining;
                        existing.MobileNumber = item.MobileNumber;
                        existing.IsDirector = item.IsDirector;
                        existing.Gender = item.Gender;
                        existing.DepartmentId = dept.Id;
                        existing.DesignationId = desig.Id;
                        existing.WorkLocationId = location.Id;
                        existing.PayScheduleId = item.PayScheduleId;
                        existing.AadhaarCardNumber = item.AadhaarCardNumber;
                        existing.PortalAccessEnabled = item.PortalAccessEnabled;

                        await _repo.UpdateAsync(existing);

                        summary.Updated++;

                        _logger.LogInformation("✔ Employee updated | Code={Code}", existing.EmployeeCode);
                        continue;
                    }

                    // ------------------------------
                    // INSERT FLOW
                    // ------------------------------
                    var emp = new Employee
                    {
                        EmployeeCode = item.EmployeeCode,
                        FullName = item.FullName,
                        DateOfJoining = item.DateOfJoining,
                        WorkEmail = item.WorkEmail,
                        MobileNumber = item.MobileNumber,
                        IsDirector = item.IsDirector,
                        Gender = item.Gender,
                        DepartmentId = dept.Id,
                        DesignationId = desig.Id,
                        WorkLocationId = location.Id,
                        PayScheduleId = item.PayScheduleId,
                        PortalAccessEnabled = item.PortalAccessEnabled,
                        CompanyId = companyId,
                        AadhaarCardNumber = item.AadhaarCardNumber
                    };

                    var newId = await _repo.CreateAsync(emp);

                    summary.Inserted++;

                    _logger.LogInformation("🆕 Employee created | Code={Code}, Id={Id}",
                        item.EmployeeCode, newId);

                    if (item.PortalAccessEnabled)
                    {
                        _logger.LogInformation("📧 Sending setup email to {Email}", item.WorkEmail);
                        await SendSetupEmailAsync(item.WorkEmail, item.FullName, newId);
                    }

                    // Refresh cache
                    existingEmployees = await _repo.GetAllByCompanyIdAsync(companyId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "❌ Error importing employee | Code={Code}, Email={Email}",
                        item.EmployeeCode, item.WorkEmail);

                    summary.Errors.Add(
                        $"{item.EmployeeCode?.ToUpper()} ({item.WorkEmail}) - {ex.Message}"
                    );
                }
            }

            _logger.LogInformation("🏁 Import finished | Inserted={I}, Updated={U}, Errors={E}",
                summary.Inserted, summary.Updated, summary.Errors.Count);

            return summary;
        }




        private async Task SendSetupEmailAsync(string email, string fullName, int employeeId)
        {
            try
            {
                // Build payload
                var payload = new SetupPasswordPayload
                {
                    EmployeeId = employeeId,
                    Email = email,
                    Expiry = DateTime.UtcNow.AddDays(7)
                };

                // Encrypt
                var jsonPayload = JsonSerializer.Serialize(payload);
                var encryptedToken = AesEncryptionHelper.EncryptQueryString(jsonPayload);
                var encodedToken = Uri.EscapeDataString(encryptedToken);

                var setupLink = $"https://digipay.digicodesoftware.com/setup-password?token={encodedToken}";

                Console.WriteLine($"[TOKEN DEBUG] Encrypted setup token for {email}: {encryptedToken}");

                // Send email
                await _emailService.SendEmailAsync(
                    email,
                    "Welcome to DigiPay — Your Account Is Ready",
                    $@"
<div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
    <h2 style='color: #2a7efb;'>Welcome to DigiPay, {fullName}! 🎉</h2>

    <p>We're excited to have you on board. Your employee portal is now set up and ready to roll.</p>

    <p>Inside the portal, you’ll be able to:</p>
    <ul style='margin: 0 0 20px 20px; padding: 0;'>
        <li>Download & review your payslips instantly</li>
        <li>Submit your IT declarations with ease</li>
        <li>Track and create reimbursement claims</li>
        <li>Manage and update your profile</li>
    </ul>

    <p style='margin-top: 25px;'>
        To activate your access, click the button below:
    </p>

    <a href='{setupLink}'
       style='display: inline-block; padding: 12px 20px; background-color: #2a7efb; color: #fff; 
              text-decoration: none; border-radius: 6px; font-weight: bold;'>
        Set Your Password
    </a>

    <p style='margin-top: 20px; font-size: 14px; color: #666;'>
        This secure link will remain valid for <strong>24 hours</strong>.  
        If it expires, you can request a new one from the login page.
    </p>

    <hr style='margin: 30px 0; border: 0; border-top: 1px solid #eee;' />

    <p style='font-size: 14px; color: #777;'>
        If you need help, reply to this email or reach out to your HR team.
    </p>

    <p style='margin-top: 10px;'>Regards,<br/><strong>DigiPay Team</strong></p>
</div>"
                );

                Console.WriteLine($"[EMAIL SUCCESS] Setup email sent to {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EMAIL ERROR] Failed to send setup email to {email}. Error: {ex.Message}");
                Console.WriteLine(ex);

                // Optional: log to your logger if available
                // _logger.LogError(ex, "Failed to send setup email to {email}", email);

                // Throw again if you want upper layers to handle it
                throw;
            }
        }


        public async Task<byte[]> ExportEmployeesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                _logger.LogInformation("Starting ExportEmployeesAsync for CompanyId={CompanyId}", companyId);

                var employees = await _repo.GetAllByCompanyIdAsync(companyId);
                var company = await _companyRepo.GetCompanyByIdAsync(companyId);

                if (employees == null || !employees.Any())
                {
                    _logger.LogWarning("No employees found for CompanyId={CompanyId}", companyId);
                    return ExcelHelper.ExportToExcel(new List<EmployeeExportDto>(), "Employees");
                }

                var exportList = new List<EmployeeExportDto>();

                foreach (var e in employees)
                {
                    // Log per employee (optional)
                    //_logger.LogDebug("Processing employee {EmployeeId}", e.EmployeeId);

                    var dept = await _deptRepo.GetByIdAsync(e.DepartmentId, companyId);
                    var desig = await _designationRepo.GetByIdAsync(e.DesignationId);
                    var loc = await _locationRepo.GetByIdAsync(e.WorkLocationId);
                    var pay = await _payScheduleRepo.GetByIdAsync(e.PayScheduleId);

                    exportList.Add(new EmployeeExportDto
                    {
                        EmployeeCode = e.EmployeeCode,
                        FullName = e.FullName,
                        DateOfJoining = e.DateOfJoining,
                        WorkEmail = e.WorkEmail,
                        MobileNumber = e.MobileNumber,
                        IsDirector = e.IsDirector,
                        Gender = e.Gender,
                        DepartmentName = dept?.Name ?? "N/A",
                        DesignationTitle = desig?.Title ?? "N/A",
                        WorkLocationName = loc?.Name ?? "N/A",
                        CompanyName = company?.CompanyName ?? "N/A",
                        PayScheduleName = pay?.Name ?? "N/A",
                        PortalAccessEnabled = e.PortalAccessEnabled,
                        AdhaarCardNumber = e.AadhaarCardNumber
                    });
                }

                _logger.LogInformation(
                    "Successfully prepared {Count} employee records for export for CompanyId={CompanyId}",
                    exportList.Count, companyId);

                var fileBytes = ExcelHelper.ExportToExcel(exportList, "Employees");

                _logger.LogInformation(
                    "Excel export completed successfully for CompanyId={CompanyId}. FileSize={FileSize} bytes",
                    companyId, fileBytes?.Length ?? 0);

                return fileBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error while exporting employees for CompanyId={CompanyId}. Message={Message}",
                    GetCurrentCompanyId(), ex.Message);

                // rethrow so upper layer (controller) can handle it and return proper response
                throw;
            }
        }


        public async Task<EmployeeImportSummary> ImportEmployeesAsync(Stream fileStream)
        {
            var summary = new EmployeeImportSummary();

            try
            {
                _logger.LogInformation("Starting ImportEmployeesAsync");

                if (fileStream == null || fileStream.Length == 0)
                {
                    _logger.LogWarning("ImportEmployeesAsync: Received empty or null file stream");
                    throw new ArgumentException("Uploaded file is empty.");
                }

                var importList = ExcelHelper.ImportFromExcel<EmployeeImportRequest>(fileStream);

                if (importList == null || !importList.Any())
                {
                    _logger.LogWarning("ImportEmployeesAsync: No valid rows found in Excel");
                }
                else
                {
                    _logger.LogInformation("ImportEmployeesAsync: Parsed {Count} rows from Excel", importList.Count);
                }

                // Call your internal ImportAsync and get result summary
                var result = await ImportAsync(importList);
                summary = result;

                _logger.LogInformation("ImportEmployeesAsync completed successfully");
                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while importing employees. Message={Message}", ex.Message);
                throw; // controller handles
            }
        }

        private Employee MapToModel(EmployeeRequest req, int companyId) => new()
        {
            EmployeeCode = req.EmployeeCode,
            FullName = req.FullName,
            DateOfJoining = req.DateOfJoining,
            WorkEmail = req.WorkEmail,
            MobileNumber = req.MobileNumber,
            IsDirector = req.IsDirector,
            Gender = req.Gender,
            DepartmentId = req.DepartmentId,
            DesignationId = req.DesignationId,
            WorkLocationId = req.WorkLocationId,
            PayScheduleId = req.PayScheduleId,
            CompanyId = companyId, // token value
            AadhaarCardNumber = req.AadhaarCardNumber,
            PortalAccessEnabled = req.PortalAccessEnabled
        };

      
        private EmployeeResponse MapToResponse(
    Employee model,
    EmployeeImage? profileImage)
        {
            return new EmployeeResponse
            {
                Id = model.Id,
                EmployeeCode = model.EmployeeCode,
                FullName = model.FullName,
                DateOfJoining = model.DateOfJoining,
                WorkEmail = model.WorkEmail,
                MobileNumber = model.MobileNumber,
                IsDirector = model.IsDirector,
                Gender = model.Gender,
                DepartmentId = model.DepartmentId,
                DesignationId = model.DesignationId,
                WorkLocationId = model.WorkLocationId,
                PayScheduleId = model.PayScheduleId,
                CompanyId = model.CompanyId,
                PortalAccessEnabled = model.PortalAccessEnabled,
                AadhaarCardNumber = model.AadhaarCardNumber,

                // 👇 null if no image exists (by design)
                ProfileImageUrl = profileImage?.ImageUrl
            };
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid");

            return userId;
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            Console.WriteLine("Claims in HttpContext:");
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
            {
                Console.WriteLine("⚠️ CompanyId claim missing or invalid!");
                throw new UnauthorizedAccessException("Company context missing");
            }

            return companyId.Value;
        }
    }
}
