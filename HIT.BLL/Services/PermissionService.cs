using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.Permission;
using HIT.Common.DTOs.RoleListMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Models;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _repo;
        private readonly IModuleRepository _moduleRepository;
        private readonly IEmployeeService _employeeService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmployeeRoleMappingService _employeeRoleMappingService;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<PermissionService> _logger;

        public PermissionService(
            IPermissionRepository repo,
            IModuleRepository moduleRepository,
            IEmployeeService employeeService,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor,
            IEmployeeRoleMappingService employeeRoleMappingService,
            ILogger<PermissionService> logger)
        {
            _repo = repo;
            _moduleRepository = moduleRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
            _employeeService = employeeService; 
            _employeeRoleMappingService= employeeRoleMappingService;
            _logger = logger;
        }

        //----------------------------------------------------------------------
        // CREATE OR UPDATE PERMISSION
        //----------------------------------------------------------------------
        public async Task<PermissionResponse> CreateOrUpdateAsync(PermissionRequest request)
        {
            try
            {
                _logger.LogInformation("Starting CreateOrUpdateAsync for AdminUser {AdminUserId}", request.AdminUserId);

                int companyId = GetCurrentCompanyId();

                if (request.ModuleId <= 0)
                    throw new ApplicationException("ModuleId is required.");

                var userName = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "name" ||
                        c.Type.EndsWith("/name"))?.Value;

                if (string.IsNullOrWhiteSpace(userName))
                    throw new ApplicationException("CreatedBy is required.");

                // Check if permission exists
                var existing = await _repo.GetByAdminIdAndModuleAsync(request.AdminUserId, request.ModuleId);

                var model = new Permission
                {
                    AdminUserId = request.AdminUserId,
                    ModuleId = request.ModuleId,
                    CanView = request.CanView,
                    CanCreate = request.CanCreate,
                    CanEdit = request.CanEdit,
                    CanDelete = request.CanDelete,
                    CreatedBy =GetCurrentUserId(),
                    CompanyId = companyId,
                    CreatedAt = DateTime.UtcNow,
                };

                if (existing == null)
                {
                    model.Id = await _repo.CreateAsync(model);
                    _logger.LogInformation("Permission created successfully. Id: {Id}", model.Id);
                }
                else
                {
                    var updated = await _repo.UpdateAsync(model);

                    if (!updated)
                        throw new ApplicationException("Failed to update permission.");

                    model.Id = existing.Id;
                    _logger.LogInformation("Permission updated successfully. Id: {Id}", model.Id);
                }

                var module = await _moduleRepository.GetByIdAsync(request.ModuleId);

                return new PermissionResponse
                {
                    Id = model.Id,
                    AdminUserId = model.AdminUserId,
                    ModuleId = model.ModuleId,
                    ModuleName = module?.ModuleName,
                    CanView = model.CanView,
                    CanCreate = model.CanCreate,
                    CanEdit = model.CanEdit,
                    CanDelete = model.CanDelete,
                    CreatedBy = model.CreatedBy,
                    CompanyId = model.CompanyId,
                    CreatedAt = model.CreatedAt
                };
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Validation or logical failure in CreateOrUpdateAsync.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in CreateOrUpdateAsync.");
                throw new ApplicationException("Something went wrong while saving permission. Please try again.");
            }
        }
        public async Task<List<EmployeeModulePermission>> GetEmployeePermissionsAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Get employee info
                // Get employee
                var employee = await _employeeService.GetByIdAsync(employeeId);
                if (employee == null)
                    throw new ApplicationException("Employee not found.");

                string employeeName = employee.FullName;

                // Get employee role mappings
                var employeeRoleMappings = await _employeeRoleMappingService.GetAllEmployeeRoleMappingsByEmployeeIdAsync(employeeId);

                if (employeeRoleMappings == null || !employeeRoleMappings.Any())
                {
                    throw new ApplicationException("Employee role mapping not found");
                }

                // Assuming you want the first role (if multiple roles exist)
                var roleId = employeeRoleMappings.First().RoleId;

                // Get all role-level permissions for this role
                var rolePermissions = await _repo.GetRolePermissionsByRoleIdAsync(roleId, companyId);

                // Get all employee-level overrides (if any)
                var employeePermissions = await _repo.GetByAdminIdAsync(employeeId);

                // Merge permissions: employee overrides role
                var effectivePermissions = new List<EmployeeModulePermission>();
                var allModuleIds = rolePermissions.Select(rp => rp.ModuleId)
                                      .Union(employeePermissions.Select(ep => ep.ModuleId))
                                      .Distinct()
                                      .ToList();

                var moduleDict = new Dictionary<int, string>();
                foreach (var moduleId in allModuleIds)
                {
                    var module = await _moduleRepository.GetByIdAsync(moduleId);
                    moduleDict[moduleId] = module?.ModuleName ?? "Unknown Module";
                }

                foreach (var moduleId in allModuleIds)
                {
                    var rolePerm = rolePermissions.FirstOrDefault(rp => rp.ModuleId == moduleId);
                    var empPerm = employeePermissions.FirstOrDefault(ep => ep.ModuleId == moduleId);

                    effectivePermissions.Add(new EmployeeModulePermission
                    {
                        EmployeeId = employeeId,
                        EmployeeName = employeeName,
                        ModuleId = moduleId,
                        ModuleName = moduleDict[moduleId],
                        CanView = empPerm?.CanView ?? rolePerm?.CanView ?? false,
                        CanCreate = empPerm?.CanCreate ?? rolePerm?.CanCreate ?? false,
                        CanEdit = empPerm?.CanEdit ?? rolePerm?.CanEdit ?? false,
                        CanDelete = empPerm?.CanDelete ?? rolePerm?.CanDelete ?? false
                    });
                }

                return effectivePermissions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to fetch permissions for EmployeeId={employeeId}");
                throw new ApplicationException("Unable to retrieve employee permissions at this time.");
            }
        }
        public async Task<bool> CanEmployeePerformAsync(int employeeId, int moduleId, string action)
        {
            try
            {
                // Get effective permissions for this employee
                var permissions = await GetEmployeePermissionsAsync(employeeId);

                var modulePermission = permissions.FirstOrDefault(p => p.ModuleId == moduleId);
                if (modulePermission == null)
                    return false; // no permission exists for this module

                return action.ToLower() switch
                {
                    "view" => modulePermission.CanView,
                    "create" => modulePermission.CanCreate,
                    "edit" => modulePermission.CanEdit,
                    "delete" => modulePermission.CanDelete,
                    _ => false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking action permission for EmployeeId={employeeId}, ModuleId={moduleId}, Action={action}");
                return false; // safest fallback
            }
        }


        //----------------------------------------------------------------------
        // GET PERMISSIONS BY ADMIN
        //----------------------------------------------------------------------
        public async Task<List<PermissionResponse>> GetByAdminAsync(int adminUserId)
        {
            try
            {
                _logger.LogInformation("Fetching permissions for AdminUser {AdminUserId}", adminUserId);

                var list = await _repo.GetByAdminIdAsync(adminUserId);

                return list.Select(p => new PermissionResponse
                {
                    Id = p.Id,
                    AdminUserId = p.AdminUserId,
                    ModuleId = p.ModuleId,
                    CompanyId = p.CompanyId,
                    ModuleName = p.ModuleName,
                    CanView = p.CanView,
                    CanCreate = p.CanCreate,
                    CanEdit = p.CanEdit,
                    CanDelete = p.CanDelete
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch permissions for AdminUser {AdminUserId}", adminUserId);
                throw new ApplicationException("Unable to fetch permissions. Please try again.");
            }
        }  // -------------------------------------------------------
           // ROLE-LEVEL: Create/Update Role Permission
           // -------------------------------------------------------
        public async Task<RolePermissionResponse> CreateRolePermissionAsync(RolePermissionCreateRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var userId = GetCurrentUserId();

                var model = new RolePermission
                {
                    RoleId = request.RoleId,
                    ModuleId = request.ModuleId,
                    CanView = request.CanView,
                    CanCreate = request.CanCreate,
                    CanEdit = request.CanEdit,
                    CanDelete = request.CanDelete,
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                model.RolePermissionId = await _repo.CreateRolePermissionAsync(model);

                return new RolePermissionResponse
                {
                    RolePermissionId = model.RolePermissionId,
                    RoleId = model.RoleId,
                    ModuleId = model.ModuleId,
                    CanView = model.CanView,
                    CanCreate = model.CanCreate,
                    CanEdit = model.CanEdit,
                    CanDelete = model.CanDelete,
                    CompanyId = model.CompanyId,
                    CreatedBy = model.CreatedBy ?? 0,
                    CreatedAt = model.CreatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating role permission");
                throw new Exception("Failed to create role permission.");
            }
        }
        public async Task<RolePermissionUpdateResponse> UpdateRolePermissionAsync(RolePermissionCreateRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var userId = GetCurrentUserId();

                var existing = await _repo.GetRolePermissionAsync(request.RoleId, request.ModuleId, companyId);
                if (existing == null)
                    throw new ApplicationException("Role permission does not exist.");

                existing.CanView = request.CanView;
                existing.CanCreate = request.CanCreate;
                existing.CanEdit = request.CanEdit;
                existing.CanDelete = request.CanDelete;
                existing.UpdatedBy = userId;
                existing.UpdatedAt = DateTime.UtcNow;

                bool updated = await _repo.UpdateRolePermissionAsync(existing);
                if (!updated)
                    throw new Exception("Failed to update role permission.");

                return new RolePermissionUpdateResponse
                {
                    RolePermissionId = existing.RolePermissionId,
                    RoleId = existing.RoleId,
                    ModuleId = existing.ModuleId,
                    CanView = existing.CanView,
                    CanCreate = existing.CanCreate,
                    CanEdit = existing.CanEdit,
                    CanDelete = existing.CanDelete,
                    CompanyId = existing.CompanyId,
                    CreatedBy = existing.CreatedBy ?? 0,
                    CreatedAt = existing.CreatedAt,
                    UpdatedBy = existing.UpdatedBy ?? 0,
                    UpdatedAt = (DateTime)existing.UpdatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role permission");
                throw new Exception("Failed to update role permission.");
            }
        }
        // -------------------------------------------------------
        // ROLE-LEVEL: Get Permissions For Role
        // -------------------------------------------------------
        public async Task<List<RolePermissionResponse>> GetRolePermissionsAsync(int roleId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var list = await _repo.GetRolePermissionsByRoleIdAsync(roleId, companyId);

                return list.Select(rp => new RolePermissionResponse
                {
                    RolePermissionId = rp.RolePermissionId,
                    RoleId = rp.RoleId,
                    ModuleId = rp.ModuleId,
                    CanView = rp.CanView,
                    CanCreate = rp.CanCreate,
                    CanEdit = rp.CanEdit,
                    CanDelete = rp.CanDelete,
                    CompanyId = rp.CompanyId,
                    CreatedBy = (int)rp.CreatedBy,
                    CreatedAt = rp.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetRolePermissionsAsync");
                throw new Exception("Failed to retrieve role permissions.");
            }
        }


        //----------------------------------------------------------------------
        // PRIVATE - FETCH COMPANY ID FROM TOKEN
        //----------------------------------------------------------------------
        private int GetCurrentCompanyId()
        {
            try
            {
                var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

                if (!companyId.HasValue)
                    throw new ApplicationException("Company context missing.");

                return companyId.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get CompanyId from token.");
                throw new ApplicationException("Invalid or missing company information.");
            }
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                _logger.LogWarning("User ID missing or invalid in token.");
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");
            }

            return userId;
        }
        private string GetLoggedInUserName()
        {
            try
            {
                var userName = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "name" ||
                        c.Type.EndsWith("/name"))?.Value;

                if (string.IsNullOrWhiteSpace(userName))
                    throw new ApplicationException("User name not found in token.");

                return userName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get logged-in user name from token.");
                throw new ApplicationException("Invalid or missing user identity.");
            }
        }
    }
}
