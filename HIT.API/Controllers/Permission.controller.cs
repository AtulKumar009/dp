using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Permission;
using HIT.Common.DTOs.RoleListMaster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _service;
        private readonly ILogger<PermissionController> _logger;

        public PermissionController(IPermissionService service, ILogger<PermissionController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // -------------------------------------------------------------
        // ADMIN LEVEL: Set individual permission
        // -------------------------------------------------------------
        [HttpPost("set")]
        public async Task<IActionResult> SetPermission([FromBody] PermissionRequest request)
        {
            try
            {
                var response = await _service.CreateOrUpdateAsync(request);
                if (response.Id > 0)
                    return Ok(new { Success = true, Id = response.Id });

                return BadRequest("Failed to set permission.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to set permission for AdminUser {AdminUserId}", request.AdminUserId);
                return StatusCode(500, "Unable to set permission at this time. Please try again later.");
            }
        }

        // -------------------------------------------------------------
        // ADMIN LEVEL: Get permissions for admin
        // -------------------------------------------------------------
        [HttpGet("admin/{adminUserId}")]
        public async Task<IActionResult> GetPermissions(int adminUserId)
        {
            try
            {
                var list = await _service.GetByAdminAsync(adminUserId);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch permissions for AdminUser {AdminUserId}", adminUserId);
                return StatusCode(500, "Unable to fetch permissions. Please try again later.");
            }
        }

        // -----------------------------------------
        // ROLE LEVEL: Create role permission
        // -----------------------------------------
        [HttpPost("role/create")]
        public async Task<IActionResult> CreateRolePermission([FromBody] RolePermissionCreateRequest request)
        {
            try
            {
                var response = await _service.CreateRolePermissionAsync(request);
                return Ok(new { Success = true, RolePermissionId = response.RolePermissionId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create role permission for RoleId {RoleId}", request.RoleId);
                return StatusCode(500, "Unable to create role permission. Please try again later.");
            }
        }
        // -----------------------------------------
        // ROLE LEVEL: Update role permission
        // -----------------------------------------
        [HttpPut("role/update")]
        public async Task<IActionResult> UpdateRolePermission([FromBody] RolePermissionCreateRequest request)
        {
            try
            {
                var response = await _service.UpdateRolePermissionAsync(request);
                return Ok(new { Success = true, RolePermissionId = response.RolePermissionId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update role permission for RoleId {RoleId}", request.RoleId);
                return StatusCode(500, "Unable to update role permission. Please try again later.");
            }
        }

        // -------------------------------------------------------------
        // ROLE LEVEL: Get role permissions
        // -------------------------------------------------------------
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetRolePermissions(int roleId)
        {
            try
            {
                var list = await _service.GetRolePermissionsAsync(roleId);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch role permissions for RoleId {RoleId}", roleId);
                return StatusCode(500, "Unable to fetch role permissions. Please try again later.");
            }
        }

        // -------------------------------------------------------------
        // EMPLOYEE LEVEL: Get employee module permissions
        // -------------------------------------------------------------
        [HttpGet("employee/{employeeId}/permissions")]
        public async Task<IActionResult> GetEmployeePermissions(int employeeId)
        {
            try
            {
                var list = await _service.GetEmployeePermissionsAsync(employeeId);
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch employee permissions for EmployeeId {EmployeeId}", employeeId);
                return StatusCode(500, "Unable to fetch employee permissions. Please try again later.");
            }
        }

        // -------------------------------------------------------------
        // EMPLOYEE LEVEL: Check if employee can perform action
        // -------------------------------------------------------------
        [HttpGet("employee/{employeeId}/module/{moduleId}/can/{action}")]
        public async Task<IActionResult> CanEmployeePerform(int employeeId, int moduleId, string action)
        {
            try
            {
                bool canPerform = await _service.CanEmployeePerformAsync(employeeId, moduleId, action);
                return Ok(new { EmployeeId = employeeId, ModuleId = moduleId, Action = action, CanPerform = canPerform });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check permission for EmployeeId {EmployeeId}, ModuleId {ModuleId}, Action {Action}", employeeId, moduleId, action);
                return StatusCode(500, "Unable to check permission. Please try again later.");
            }
        }
    }
}
