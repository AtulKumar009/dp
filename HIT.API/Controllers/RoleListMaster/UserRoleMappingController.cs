
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.RoleListMaster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
namespace HIT.API.Controllers.RoleListMaster
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleMappingController:ControllerBase
    {
        private readonly IUserRoleMappingService _userRoleMapping;

        public UserRoleMappingController(IUserRoleMappingService userRoleMapping)
        {
            _userRoleMapping = userRoleMapping;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserRoleMappingAsync([FromBody] UserRoleMappingRequest model)
        {
            if(model == null)
            {
                return BadRequest(new 
                { 
                    message = "Role and User data is required" 
                });

            }
            try
            {
                string createdBy = User.Identity?.IsAuthenticated == true
                      ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.Identity?.Name
                        ?? User.FindFirstValue(ClaimTypes.Email)
                        ?? "System"
                      : "TestUser";

                var response = await _userRoleMapping.CreateUserRoleMappingAsync(model);

                return Ok(new
                {
                    message = "User Role mapped Successfully",
                    data = response
                });
            }
            catch (SqlException ex)
            {
                string userMessage = ex.Message switch
                {
                    var msg when msg.Contains("UQ_UserRoleMapping") =>
                        "This uer is already assigned to this role for the selected company.",
                    var msg when msg.Contains("FOREIGN KEY") =>
                        "The selected company or role does not exist. Please check your data.",
                    _ => "An error occurred while saving data. Please try again."
                };

                return StatusCode(500, new { message = userMessage });
            }
            catch
            {
                // Fallback for other exceptions
                return StatusCode(500, new { message = "Something went wrong. Please try again later." });
            }

        }
        [HttpGet]
        public async Task<IActionResult> GetAllUserRoleMapping()
        {
            try
            {
                var userrolemapping = await _userRoleMapping.GetAllUserRoleMappingsAsync();
                return Ok(userrolemapping);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {

                    message = "Error retrieving User role Mapping ",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


    }
}
