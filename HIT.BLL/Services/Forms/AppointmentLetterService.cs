using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Company;
using HIT.BLL.Interfaces.Forms;
using HIT.Common.DTOs.Forms;
using HIT.Common.Interfaces;
using HIT.Common.Model;
using HIT.DAL.Interfaces.Forms;
using HIT.DAL.Models.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace HIT.BLL.Services.Forms
{
    public class AppointmentLetterService : IAppointmentLetterService
    {
        private readonly IAppointmentLetterRepository _appointmentLetterRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IDesignationService _designationService;
        private readonly IWorkLocationService _workLocationService;
        private readonly IEmailService _emailService;
        private readonly ICompanyService _companyService;
        private readonly ILogger<AppointmentLetterService> _logger;

        public AppointmentLetterService(
            IAppointmentLetterRepository appointmentLetterRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            ICloudinaryService cloudinaryService,
            IWorkLocationService workLocationService,
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IDesignationService designationService,
            IEmailService emailService,
            ICompanyService companyService,
             ILogger<AppointmentLetterService> logger
        )
        {
            _appointmentLetterRepository = appointmentLetterRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _cloudinaryService = cloudinaryService;
            _workLocationService = workLocationService;
            _employeeService = employeeService;
            _departmentService = departmentService;
            _designationService = designationService;
            _emailService = emailService;
            _companyService = companyService;
            _logger = logger;

        }

        // Get all with mapping (add organization & authorized person info as needed)
        public async Task<List<AppointmentLetterResponseDto>> GetAllAppointmentLettersAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Assuming GetAllAppointmentLettersAsync returns entity with all needed info populated
                var letters = await _appointmentLetterRepository.GetAllAppointmentLettersAsync(companyId);

                // Map entities directly to DTOs without extra fetches
                var result = letters.Select(l => new AppointmentLetterResponseDto
                {
                    AppointmentId = l.AppointmentId,
                    EmployeeName = l.EmployeeName,
                    EmployeeEmail = l.EmployeeEmail,
                    FatherName = l.FatherName,
                    Designation = l.DesignationId,
                    Department = l.DepartmentId,
                    DateOfJoining = l.DateOfJoining ?? default,
                    IssueDate = l.IssueDate ?? default,
                    SalaryComponents = l.SalaryComponents?.Select(sc => new SalaryComponentDto
                    {
                        ComponentName = sc.ComponentName,
                        Amount = sc.Amount
                    }).ToList(),
                    TermsAndConditions = l.TermsAndConditions,
                    AuthorizedPersonName = l.AuthorizedPersonName,
                    AuthorizedPersonDesignation = l.AuthorizedDesignation,
                    DigitalSignatureUrl = l.DigitalSignatureUrl,
                    CompanyLogoUrl = l.CompanyLogoUrl,
                    CompanyId = l.CompanyId,
                    Email = l.Email,
                    OrganizationName = l.OrganizationName,       // populated in entity from DB
                    OrganizationAddress = l.OrganizationAddress, // populated in entity from DB
                    AuthorizedPersonEmail = l.Email, // populated in entity from DB
                    CreatedBy = l.CreatedBy,
                    CreatedOn = l.CreatedOn,
                    UpdatedBy = l.UpdatedBy,
                    UpdatedOn = l.UpdatedOn
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllAppointmentLettersAsync failed: " + ex.Message);
                throw;
            }
        }


        // Get single appointment letter with enriched data
        public async Task<AppointmentLetterResponseDto?> GetAppointmentLetterByIdAsync(int appointmentId)
        {
            try
            {
                var companyId = GetCurrentCompanyId();

                // Fetch raw appointment letter entity from DB
                var entity = await _appointmentLetterRepository.GetAppointmentLetterByIdAsync(appointmentId, companyId);
                if (entity == null)
                    return null;

                // Fetch organization name from company service
                var organization = await _companyService.GetCompanyByIdAsync(entity.CompanyId);

                // Fetch work location (address) from work location service

                // Map data to DTO including organization and location info
                var dto = new AppointmentLetterResponseDto
                {
                    AppointmentId = entity.AppointmentId,
                    EmployeeName = entity.EmployeeName,
                    EmployeeEmail = entity.EmployeeEmail,
                    FatherName = entity.FatherName,
                    Designation = entity.DesignationId,
                    Department = entity.DepartmentId,
                    DateOfJoining = entity.DateOfJoining ?? default,
                    IssueDate = entity.IssueDate ?? default,
                    SalaryComponents = entity.SalaryComponents?.Select(sc => new SalaryComponentDto
                    {
                        ComponentName = sc.ComponentName,
                        Amount = sc.Amount
                    }).ToList(),
                    TermsAndConditions = entity.TermsAndConditions,
                    AuthorizedPersonName = entity.AuthorizedPersonName,
                    AuthorizedPersonDesignation = entity.AuthorizedDesignation,
                    DigitalSignatureUrl = entity.DigitalSignatureUrl,
                    CompanyLogoUrl = entity.CompanyLogoUrl,
                    CompanyId = entity.CompanyId,
                    Email = entity.Email,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = entity.CreatedOn,
                    UpdatedBy = entity.UpdatedBy,
                    UpdatedOn = entity.UpdatedOn,

                    OrganizationName = entity.OrganizationName,
                    OrganizationAddress = entity.OrganizationAddress
                };

                return dto;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAppointmentLetterByIdAsync failed: " + ex.Message);
                throw;
            }
        }



        private int GetCurrentUserId()
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out int id))
            {
                throw new UnauthorizedAccessException("User context missing");
            }
            return id;
        }

        private string? GetCurrentUserName()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
        }
        // Create appointment letter with salary components and digital signature upload
        public async Task<AppointmentLetterResponseDto> CreateAppointmentLetterAsync(
       AppointmentLetterRequestDto request,
       IFormFile signatureFile,
       IFormFile? companyLogoFile = null)
        {
            _logger.LogInformation("Starting appointment letter creation for employee: {EmployeeName}", request?.EmployeeName);

            if (request == null)
                throw new ArgumentNullException(nameof(request), "Request object cannot be null.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var salaryComponents = new List<SalaryComponentDto>();

            // Deserialize Salary Components JSON if present
            if (!string.IsNullOrWhiteSpace(request.SalaryComponentsJson))
            {
                try
                {
                    _logger.LogInformation("Deserializing SalaryComponentsJson for {EmployeeName}", request.EmployeeName);

                    try
                    {
                        salaryComponents = JsonConvert.DeserializeObject<List<SalaryComponentDto>>(request.SalaryComponentsJson);
                    }
                    catch (Exception ex1)
                    {
                        _logger.LogWarning(ex1, "Failed to parse as list, retrying with normalized format...");

                        var raw = request.SalaryComponentsJson.Trim();
                        if (!raw.StartsWith("[")) raw = $"[{raw}]";
                        salaryComponents = JsonConvert.DeserializeObject<List<SalaryComponentDto>>(raw);
                    }

                    _logger.LogInformation("Parsed {Count} salary components for {EmployeeName}",
                        salaryComponents.Count, request.EmployeeName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Invalid format for SalaryComponentsJson while creating appointment letter for {EmployeeName}",
                        request.EmployeeName);
                    throw new ArgumentException("Invalid format for SalaryComponentsJson.");
                }
            }

            // Validation
            try
            {
                if (string.IsNullOrWhiteSpace(request.EmployeeName))
                    throw new ArgumentException("Employee name is required.");
                if (request.DateOfJoining == default)
                    throw new ArgumentException("Date of joining must be valid.");
                if (request.IssueDate == default)
                    throw new ArgumentException("Issue date must be valid.");
                if (salaryComponents == null || !salaryComponents.Any())
                    throw new ArgumentException("At least one salary component is required.");

                if (signatureFile == null || signatureFile.Length == 0)
                    throw new ArgumentException("Digital signature file is required.");
                if (!signatureFile.ContentType.StartsWith("image/"))
                    throw new ArgumentException("Only image files are allowed for signature.");
                if (signatureFile.Length > 5 * 1024 * 1024)
                    throw new ArgumentException("Signature file size must be less than 5MB.");

                if (companyLogoFile != null)
                {
                    if (!companyLogoFile.ContentType.StartsWith("image/"))
                        throw new ArgumentException("Only image files are allowed for company logo.");
                    if (companyLogoFile.Length > 5 * 1024 * 1024)
                        throw new ArgumentException("Company logo file size must be less than 5MB.");
                }

                _logger.LogInformation("Validation passed for appointment letter of {EmployeeName}", request.EmployeeName);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Validation failed for appointment letter creation: {Message}", ex.Message);
                throw;
            }

            _logger.LogInformation("Fetching organization and authorizer data for employee: {EmployeeName}", request.EmployeeName);

            var organization = await _companyService.GetCompanyByIdAsync(companyId);
            var selectedLocation = await _workLocationService.GetByIdAsync(request.OrganizationAddressId, companyId);
            var authorizerEmployee = await _employeeService.GetByIdAsync(userId)
                                 ?? throw new ArgumentException("Authorizer employee not available");
            var authorizerDesignation = await _designationService.GetByIdAsync(authorizerEmployee.DesignationId);

            string digitalSignatureUrl = string.Empty;
            string companyLogoUrl = string.Empty;

            try
            {
                // Upload Signature
                using (var stream = signatureFile.OpenReadStream())
                {
                    digitalSignatureUrl = await _cloudinaryService.UploadImageAsync(stream, signatureFile.FileName);
                }

                if (string.IsNullOrEmpty(digitalSignatureUrl))
                    throw new Exception("Failed to upload digital signature.");
                _logger.LogInformation("Digital signature uploaded successfully for {EmployeeName}", request.EmployeeName);

                // Upload Company Logo
                if (companyLogoFile != null && companyLogoFile.Length > 0)
                {
                    using var logoStream = companyLogoFile.OpenReadStream();
                    companyLogoUrl = await _cloudinaryService.UploadImageAsync(logoStream, companyLogoFile.FileName);

                    if (string.IsNullOrEmpty(companyLogoUrl))
                        throw new Exception("Failed to upload company logo.");

                    _logger.LogInformation("Company logo uploaded successfully for {EmployeeName}", request.EmployeeName);
                }

                // Build Entity
                var appointmentLetter = new AppointmentLetter
                {
                    EmployeeName = request.EmployeeName,
                    EmployeeEmail = request.EmployeeEmail,
                    FatherName = request.FatherName,
                    DesignationId = request.DesignationId,
                    DepartmentId = request.DepartmentId,
                    DateOfJoining = request.DateOfJoining,
                    IssueDate = request.IssueDate,
                    TermsAndConditions = request.TermsAndConditions,

                    OrganizationName = organization?.CompanyName,
                    OrganizationAddress = selectedLocation?.Name,

                    AuthorizedPersonName = authorizerEmployee.FullName,
                    AuthorizedDesignation = authorizerDesignation?.Title,

                    DigitalSignatureUrl = digitalSignatureUrl,
                    CompanyLogoUrl = companyLogoUrl,
                    CompanyId = companyId,
                    Email = authorizerEmployee.WorkEmail,

                    SalaryComponents = salaryComponents.Select(sc => new SalaryComponent
                    {
                        ComponentName = sc.ComponentName,
                        Amount = sc.Amount
                    }).ToList(),

                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow
                };

                int newId = await _appointmentLetterRepository.CreateAppointmentLetterAsync(appointmentLetter);
                _logger.LogInformation("Appointment letter created successfully with ID {Id} for {EmployeeName}", newId, request.EmployeeName);

                // ✅ Generate PDF
                _logger.LogInformation("Generating appointment letter PDF for {EmployeeName}", appointmentLetter.EmployeeName);
                var pdfBytes = GenerateAppointmentLetterPdf(appointmentLetter);

                var attachments = new List<EmailAttachment>
        {
            new EmailAttachment
            {
                FileName = $"{appointmentLetter.EmployeeName}_AppointmentLetter.pdf",
                ContentType = "application/pdf",
                FileBytes = pdfBytes
            }
        };

                // ✅ Email to employee
                if (!string.IsNullOrWhiteSpace(request.EmployeeEmail))
                {
                    var subjectEmp = "Your Appointment Letter";
                    var bodyEmp = $@"
                <p>Dear {appointmentLetter.EmployeeName},</p>
                <p>Please find attached your appointment letter.</p>
                <p>Best regards,<br/>HR Team</p>";

                    var emailSent = await _emailService.SendEmailWithAttachmentsAsync(
                        request.EmployeeEmail,
                        subjectEmp,
                        bodyEmp,
                        attachments,
                        isHtml: true
                    );

                    if (emailSent)
                        _logger.LogInformation("✅ Appointment letter email sent to {EmployeeEmail}", request.EmployeeEmail);
                    else
                        _logger.LogWarning("⚠️ Failed to send appointment letter email to {EmployeeEmail}", request.EmployeeEmail);
                }

                // ✅ Email to Authorizer
                if (!string.IsNullOrWhiteSpace(authorizerEmployee.WorkEmail) &&
                    !string.Equals(authorizerEmployee.WorkEmail, request.EmployeeEmail, StringComparison.OrdinalIgnoreCase))
                {
                    var subjectAuth = $"Appointment Letter Issued for {appointmentLetter.EmployeeName}";
                    var bodyAuth = $@"
                <p>Dear {appointmentLetter.AuthorizedPersonName},</p>
                <p>You have successfully issued an appointment letter for {appointmentLetter.EmployeeName}.</p>
                <p>A copy of the letter is attached for your reference.</p>
                <p>Best regards,<br/>HR Team</p>";

                    var authorizerEmailSent = await _emailService.SendEmailWithAttachmentsAsync(
                        authorizerEmployee.WorkEmail,
                        subjectAuth,
                        bodyAuth,
                        attachments,
                        isHtml: true
                    );

                    if (authorizerEmailSent)
                        _logger.LogInformation("✅ Appointment notification email sent to {AuthorizerEmail}", authorizerEmployee.WorkEmail);
                    else
                        _logger.LogWarning("⚠️ Failed to send appointment notification email to {AuthorizerEmail}", authorizerEmployee.WorkEmail);
                }

                // ✅ Return Response
                return new AppointmentLetterResponseDto
                {
                    AppointmentId = newId,
                    EmployeeName = appointmentLetter.EmployeeName,
                    EmployeeEmail = appointmentLetter.EmployeeEmail,
                    FatherName = appointmentLetter.FatherName,
                    Designation = appointmentLetter.DesignationId,
                    Department = appointmentLetter.DepartmentId,
                    DateOfJoining = appointmentLetter.DateOfJoining ?? default,
                    IssueDate = appointmentLetter.IssueDate ?? default,
                    SalaryComponents = salaryComponents,
                    TermsAndConditions = appointmentLetter.TermsAndConditions,
                    AuthorizedPersonName = appointmentLetter.AuthorizedPersonName,
                    AuthorizedPersonDesignation = appointmentLetter.AuthorizedDesignation,
                    DigitalSignatureUrl = appointmentLetter.DigitalSignatureUrl,
                    CompanyLogoUrl = appointmentLetter.CompanyLogoUrl,
                    CompanyId = appointmentLetter.CompanyId,
                    Email = appointmentLetter.Email,
                    CreatedBy = appointmentLetter.CreatedBy,
                    CreatedOn = appointmentLetter.CreatedOn,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during appointment letter creation for employee {EmployeeName}", request?.EmployeeName);

                // Cleanup uploaded images if something failed after upload
                if (!string.IsNullOrEmpty(digitalSignatureUrl))
                {
                    var publicId = Path.GetFileNameWithoutExtension(signatureFile.FileName);
                    await _cloudinaryService.DeleteImageAsync(publicId);
                    _logger.LogWarning("Rolled back uploaded signature for {EmployeeName}", request.EmployeeName);
                }
                if (!string.IsNullOrEmpty(companyLogoUrl) && companyLogoFile != null)
                {
                    var publicIdLogo = Path.GetFileNameWithoutExtension(companyLogoFile.FileName);
                    await _cloudinaryService.DeleteImageAsync(publicIdLogo);
                    _logger.LogWarning("Rolled back uploaded company logo for {EmployeeName}", request.EmployeeName);
                }

                throw;
            }
        }
        private byte[] GenerateAppointmentLetterPdf(AppointmentLetter appointmentLetter)
        {
            using (var memoryStream = new MemoryStream())
            {
                var document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 50, 50, 50, 50);
                PdfWriter.GetInstance(document, memoryStream);
                document.Open();

                // --- Fonts ---
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                var textFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

                document.Add(new Paragraph("Appointment Letter", titleFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("\n"));

                // --- Company Info ---
                if (!string.IsNullOrEmpty(appointmentLetter.OrganizationName))
                    document.Add(new Paragraph($"Organization: {appointmentLetter.OrganizationName}", boldFont));
                if (!string.IsNullOrEmpty(appointmentLetter.OrganizationAddress))
                    document.Add(new Paragraph($"Address: {appointmentLetter.OrganizationAddress}", textFont));

                document.Add(new Paragraph("\n"));

                // ✅ Fetch department and designation names dynamically
                string departmentName = string.Empty;
                string designationName = string.Empty;

                try
                {
                    var deptTask = _departmentService.GetByIdAsync(appointmentLetter.DepartmentId);
                    var desgTask = _designationService.GetByIdAsync(appointmentLetter.DesignationId);

                    Task.WaitAll(deptTask, desgTask);

                    departmentName = deptTask.Result?.Name ?? "N/A";
                    designationName = desgTask.Result?.Title ?? "N/A";
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch department/designation names for PDF generation");
                }

                // --- Employee Info ---
                document.Add(new Paragraph($"Employee Name: {appointmentLetter.EmployeeName}", textFont));
                document.Add(new Paragraph($"Father's Name: {appointmentLetter.FatherName}", textFont));
                document.Add(new Paragraph($"Department: {departmentName}", textFont));
                document.Add(new Paragraph($"Designation: {designationName}", textFont));
                document.Add(new Paragraph($"Date of Joining: {appointmentLetter.DateOfJoining?.ToString("dd MMM yyyy")}", textFont));
                document.Add(new Paragraph($"Issue Date: {appointmentLetter.IssueDate?.ToString("dd MMM yyyy")}", textFont));
                document.Add(new Paragraph("\n"));

                // --- Salary Section ---
                if (appointmentLetter.SalaryComponents != null && appointmentLetter.SalaryComponents.Count > 0)
                {
                    document.Add(new Paragraph("Salary Breakdown", boldFont));
                    document.Add(new Paragraph("\n"));

                    PdfPTable table = new PdfPTable(2);
                    table.WidthPercentage = 80;
                    table.SetWidths(new float[] { 2f, 1f });

                    // Table headers
                    table.AddCell(new PdfPCell(new Phrase("Component", boldFont)));
                    table.AddCell(new PdfPCell(new Phrase("Amount (₹)", boldFont)));

                    // Add each component
                    foreach (var comp in appointmentLetter.SalaryComponents)
                    {
                        table.AddCell(new PdfPCell(new Phrase(comp.ComponentName, textFont)));
                        table.AddCell(new PdfPCell(new Phrase(comp.Amount, textFont)));
                    }

                    document.Add(table);
                    document.Add(new Paragraph("\n"));
                }

                // --- Terms & Conditions ---
                document.Add(new Paragraph("Terms & Conditions", boldFont));
                document.Add(new Paragraph(appointmentLetter.TermsAndConditions, textFont));
                document.Add(new Paragraph("\n\n"));

                // --- Signature Section ---
                if (!string.IsNullOrEmpty(appointmentLetter.AuthorizedPersonName))
                {
                    document.Add(new Paragraph($"Authorized Signatory: {appointmentLetter.AuthorizedPersonName}", textFont));
                    document.Add(new Paragraph($"Designation: {appointmentLetter.AuthorizedDesignation}", textFont));
                }

                document.Close();
                return memoryStream.ToArray();
            }
        }

        // Helper: get company id from token
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }
    }
}
