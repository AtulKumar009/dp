using HIT.BLL.Interfaces.ApprovalMaster;
using HIT.Common.DTOs.ApprovalMaster;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HIT.API.Controllers.ApprovalEngine
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestTypeMasterController : ControllerBase
    {


        private readonly IRequestTypeMasterService _requestTypeMasterService;

        public RequestTypeMasterController(IRequestTypeMasterService requestTypeMasterService)
        {
            _requestTypeMasterService = requestTypeMasterService;
        }


        [HttpPost]
        public async Task<IActionResult> CreateRequestTypeMasterAsync([FromBody] RequestTypeMasterRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    message = "Invalid Request data"
                });
            }

            try
            {
                string CreatedBy = User.Identity?.IsAuthenticated == true
                    ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name
                      ?? User.FindFirstValue(ClaimTypes.Email)
                      ?? "System"
                    : "TestUser";

                var result = await _requestTypeMasterService.CreateRequestTypeAsync(request);

                return Ok(new
                {
                    status = 201,
                    message = "Request type is generated successfully",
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
        public async Task<IActionResult> GetAllRequestTypesAsync()
        {
            try
            {
                var result = await _requestTypeMasterService.GetAllRequestTypesAsync();
                return Ok(new
                {
                    status = 200,
                    message = "Request types retrieved successfully",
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
    }

}
