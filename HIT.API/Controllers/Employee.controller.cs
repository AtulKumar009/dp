using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Employee;
using HIT.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Security.Claims;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IPermissionService _permissionService;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(
            IEmployeeService employeeService, 
            IPermissionService permissionService
            ,
            ILogger<EmployeeController> logger)
        {
            _employeeService = employeeService;
            _permissionService = permissionService;
            _logger = logger;
        }

        // 🔒 CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeRequest request)
        {
            try
            {
                int currentUserId = GetCurrentUserId();
                string module = "Employee";

                var permissionResult = await CheckModulePermissionAsync(currentUserId, module, PermissionType.View, "employee");
                if (permissionResult != null) return permissionResult;

                var id = await _employeeService.CreateAsync(request);

                _logger.LogInformation("Employee created successfully by UserId {UserId}, EmployeeId {EmployeeId}",
                    currentUserId, id);

                return Ok(new
                {
                    success = true,
                    message = "Employee created successfully.",
                    data = new { id }
                });
            }
            catch (EmployeeAlreadyExistsException ex)
            {
                _logger.LogWarning(ex, "Duplicate employee attempted by UserId {UserId}", GetCurrentUserId());

                return Conflict(new
                {
                    success = false,
                    message = ex.Message   // <-- direct message from service
                });
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogWarning(ex, "Invalid employee payload by UserId {UserId}", GetCurrentUserId());
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request. Please provide all required fields."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee by UserId {UserId}", GetCurrentUserId());
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while creating the employee. Please try again."
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeRequest request)
        {
            try
            {
                int currentUserId = GetCurrentUserId();

                // Check permission
                var permissionResult = await CheckModulePermissionAsync(currentUserId, "Employee", PermissionType.Edit, "employee");
                if (permissionResult != null) return permissionResult;

                // Call service
                await _employeeService.UpdateAsync(id, request);

                _logger.LogInformation("Employee updated successfully. EmployeeId {EmployeeId} by UserId {UserId}", id, currentUserId);

                return Ok(new { success = true, message = "Employee updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee EmployeeId {EmployeeId} by UserId {UserId}", id, GetCurrentUserId());
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message // directly pass service exception message
                });
            }
        }


        // 📄 GET BY ID
        [HttpGet("{id}")]
        // [Authorize(Roles = "SuperAdmin,Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                int currentUserId = GetCurrentUserId();
                string module = "Employee";

                // Check permission
                var permissionResult = await CheckModulePermissionAsync(currentUserId, module, PermissionType.View, "employee");
                if (permissionResult != null) return permissionResult;

                var employee = await _employeeService.GetByIdAsync(id);

                if (employee == null)
                {
                    _logger.LogWarning("Employee not found. EmployeeId {EmployeeId} requested by UserId {UserId}", id, currentUserId);
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee not found."
                    });
                }

                _logger.LogInformation("Employee fetched successfully. EmployeeId {EmployeeId} by UserId {UserId}", id, currentUserId);
                return Ok(new
                {
                    success = true,
                    message = "Employee fetched successfully.",
                    data = employee
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee EmployeeId {EmployeeId} by UserId {UserId}", id, GetCurrentUserId());
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while fetching the employee. Please try again."
                });
            }
        }

        // 📃 GET ALL
        // 📃 GET ALL EMPLOYEES
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                int currentUserId = GetCurrentUserId();
                string module = "Employee";

                bool hasPermission = false;

                // First try admin permissions
                hasPermission = await HasPermission(currentUserId, module, PermissionType.View);

                // If no admin permission, check employee-level permission
                if (!hasPermission)
                {
                    hasPermission = await HasEmployeePermission(currentUserId, module, PermissionType.View);
                }

                if (!hasPermission)
                {
                    _logger.LogWarning("UserId {UserId} tried to access Employee module without view permission.", currentUserId);
                    return StatusCode(StatusCodes.Status403Forbidden, "You don't have permission to view employee records.");
                }

                var list = await _employeeService.GetAllAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all employees for UserId {UserId}", GetCurrentUserId());
                return StatusCode(StatusCodes.Status500InternalServerError, "Unable to fetch employees at this time. Please try again later.");
            }
        }
        // ❌ DELETE
        [HttpDelete("{id}")]
        // [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                int currentUserId = GetCurrentUserId();
                string module = "Employee";

                // Check permission
                var permissionResult = await CheckModulePermissionAsync(currentUserId, module, PermissionType.Delete, "employee");
                if (permissionResult != null) return permissionResult;

                var result = await _employeeService.DeleteAsync(id);

                if (!result)
                {
                    _logger.LogWarning("Employee deletion failed. EmployeeId {EmployeeId} not found by UserId {UserId}", id, currentUserId);
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee not found."
                    });
                }

                _logger.LogInformation("Employee deleted successfully. EmployeeId {EmployeeId} by UserId {UserId}", id, currentUserId);
                return Ok(new
                {
                    success = true,
                    message = "Employee deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee EmployeeId {EmployeeId} by UserId {UserId}", id, GetCurrentUserId());
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while deleting the employee. Please try again."
                });
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportEmployees()
        {
            try
            {
                var fileContent = await _employeeService.ExportEmployeesAsync();
                return File(fileContent,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Employees.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting employees by UserId {UserId}", GetCurrentUserId());
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while exporting employees. Please try again."
                });
            }
        }
        public class EmployeeImportRequest
        {
            public IFormFile File { get; set; }
        }

        [HttpPost("importley")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportEmployees([FromForm] EmployeeImportRequest request)
        {
            try
            {
                if (request?.File == null || request.File.Length == 0)
                {
                    _logger.LogWarning("ImportEmployees: No file uploaded.");
                    return BadRequest("No file uploaded.");
                }

                using var stream = request.File.OpenReadStream();
                var summary = await _employeeService.ImportEmployeesAsync(stream);

                return Ok(summary);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "ImportEmployees: Argument error - {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ImportEmployees: Unexpected error - {Message}", ex.Message);
                return StatusCode(500, "An unexpected error occurred while importing employees.");
            }
        }
        private async Task<IActionResult> CheckModulePermissionAsync(int userId, string module, PermissionType permissionType, string entityName)
        {
            try
            {
                bool hasPermission = await HasPermission(userId, module, permissionType);

                if (!hasPermission)
                {
                    hasPermission = await HasEmployeePermission(userId, module, permissionType);
                }

                if (!hasPermission)
                {
                    _logger.LogWarning("UserId {UserId} tried to access {Module} module without {PermissionType} permission.", userId, module, permissionType);
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = $"You don't have permission to {permissionType.ToString().ToLower()} {entityName} records."
                    });
                }

                return null; // null means permission granted
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission for UserId {UserId} on module {Module} with permission {PermissionType}", userId, module, permissionType);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An error occurred while verifying permissions. Please try again."
                });
            }
        }

        private async Task<bool> HasEmployeePermission(int employeeId, string moduleName, PermissionType type)
        {
            try
            {
                var permissions = await _permissionService.GetEmployeePermissionsAsync(employeeId);

                if (permissions == null || !permissions.Any())
                {
                    _logger.LogWarning("No permissions found for EmployeeId {EmployeeId}", employeeId);
                    return false;
                }

                var modulePerm = permissions.FirstOrDefault(p =>
                    p.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase));

                if (modulePerm == null)
                {
                    _logger.LogWarning("No module permission found for EmployeeId {EmployeeId}, Module {ModuleName}", employeeId, moduleName);
                    return false;
                }

                return type switch
                {
                    PermissionType.View => modulePerm.CanView,
                    PermissionType.Create => modulePerm.CanCreate,
                    PermissionType.Edit => modulePerm.CanEdit,
                    PermissionType.Delete => modulePerm.CanDelete,
                    _ => false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking employee permission for EmployeeId {EmployeeId}, Module {ModuleName}", employeeId, moduleName);
                return false;
            }
        }

        // ✅ Permission Helper
        private async Task<bool> HasPermission(int adminUserId, string moduleName, PermissionType type)
        {
            try
            {
                var perms = await _permissionService.GetByAdminAsync(adminUserId);

                if (perms == null || !perms.Any())
                {
                    _logger.LogWarning("No permissions found for AdminUserId {AdminUserId}", adminUserId);
                    return false;
                }

                var modulePerm = perms.FirstOrDefault(p =>
                    p.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase));

                if (modulePerm == null)
                {
                    _logger.LogWarning("No module permission found for AdminUserId {AdminUserId}, Module {ModuleName}", adminUserId, moduleName);
                    return false;
                }

                return type switch
                {
                    PermissionType.View => modulePerm.CanView,
                    PermissionType.Create => modulePerm.CanCreate,
                    PermissionType.Edit => modulePerm.CanEdit,
                    PermissionType.Delete => modulePerm.CanDelete,
                    _ => false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking admin permission for AdminUserId {AdminUserId}, Module {ModuleName}", adminUserId, moduleName);
                return false;
            }
        }
        [HttpGet("export-compliance-template")]
        public async Task<IActionResult> ExportComplianceTemplate()
        {
            try
            {
                var fileContent = await _employeeService.ExportComplianceTemplateAsync();

                return File(
                    fileContent,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Employee_Compliance_Template.xlsx"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Export compliance template failed");
                return StatusCode(500, new { message = "Export failed", error = ex.Message });
            }
        }
        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            Console.WriteLine($"Claim value: {claim?.Value}");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        [HttpPost("import-compliance")]
        public async Task<IActionResult> ImportCompliance(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file uploaded.");

                using var stream = file.OpenReadStream();
                var summary = await _employeeService.ImportComplianceAsync(stream);

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import compliance failed");
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost("{employeeId}/profile-image")]
        public async Task<IActionResult> UploadProfileImage(
    int employeeId,
    IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new
                    {
                        message = "Please upload a valid image file."
                    });
                }

                var imageUrl = await _employeeService.UpdateProfileImageAsync(
                    employeeId,
                    file.OpenReadStream(),
                    file.FileName,
                    file.ContentType);

                return Ok(new
                {
                    message = "Profile image updated successfully.",
                    profileImageUrl = imageUrl
                });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex,
                    "Profile image upload failed. Employee not found. EmployeeId={EmployeeId}",
                    employeeId);

                return NotFound(new
                {
                    message = "Employee not found."
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex,
                    "Unauthorized profile image update attempt. EmployeeId={EmployeeId}",
                    employeeId);

                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error while uploading profile image. EmployeeId={EmployeeId}",
                    employeeId);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Unable to update profile image at the moment. Please try again later."
                });
            }
        }
    }
}
