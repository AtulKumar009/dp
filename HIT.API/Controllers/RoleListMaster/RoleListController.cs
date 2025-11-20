using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.RoleListMaster;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
namespace HIT.API.Controllers.RoleListMaster
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleListController : ControllerBase
    {
        private readonly IRoleService _roleListService;
        public RoleListController(IRoleService roleListService)
        {
            _roleListService = roleListService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateRoleAsync([FromBody] RoleListRequest model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest("Role data is required.");
                }
                string createdBy;
                if (User.Identity?.IsAuthenticated == true)
                {
                    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var username = User.Identity?.Name;
                    var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                    createdBy = userId ?? username ?? userEmail ?? "System";
                }
                else
                {
                    createdBy = "TestUser";
                }
                var response = await _roleListService.CreateRoleAsync(model);
                return Ok(new
                {
                    message = "Role Created Successfully",
                    roleId = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating role",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet("getall")]
        public async Task<IActionResult> GetAllRolesAsync()
        {
            try
            {
                var roles = await _roleListService.GetAllRolesAsync();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error retrieving roles",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
