
using HIT.BLL.Interfaces.StatusMaster;
using HIT.Common.DTOs.StatusMaster;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace HIT.API.Controllers.StatusMaster
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusMasterController:ControllerBase
    {

        private readonly IStatusMasterService _statusMasterService;
         public StatusMasterController(IStatusMasterService statusMasterService)
        {
            _statusMasterService = statusMasterService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStatusAsync([FromBody] StatusMasterRequest  request)
        {
             if(request == null)
            {
                return BadRequest(new { Message = "Invalid request data" });
            }
            try
            {
                string CreatedBy = User.Identity?.IsAuthenticated == true
                   ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.Identity?.Name
                     ?? User.FindFirstValue(ClaimTypes.Email)
                     ?? "System"
                   : "TestUser";
                var result =await _statusMasterService.CreateStatusAsync(request);

                return Ok(new
                {
                    status = 201,
                    message = "Status created successfully",
                    data = result
                });


            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStatusesAsync()
        {
            try
            {
                var statuses = await _statusMasterService.GetAllStatusByAsync();
                return Ok(new
                {
                    status = 200,
                    message="Status Fetched Succesfully",
                    data = statuses
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again later.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
