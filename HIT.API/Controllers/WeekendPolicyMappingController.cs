//using HIT.BLL.Interfaces.Employee;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using HIT.BLL.Interfaces.Attendance;
using HIT.DAL.Interfaces.Attendance;


namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeekendPolicyMappingController : ControllerBase
    {
        private readonly IWeekendPolicyMappingService _weekendPolicyMappingService;

        public WeekendPolicyMappingController(IWeekendPolicyMappingService weekendPolicyMappingService)
        {
            _weekendPolicyMappingService = weekendPolicyMappingService;
        }

        //  CREATE
        [HttpPost("create")]
        public async Task<IActionResult> CreateMapping([FromBody] WeekendPolicyMapping mapping)
        {
            try
            {
                var result = await _weekendPolicyMappingService.InsertWeekendPolicyMapping(mapping);
                return Ok(new { message = "Mapping inserted successfully", mappingId = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Insert failed",
                    error = ex.InnerException?.Message ?? ex.Message,
                    stack = ex.StackTrace
                });
            }
        }

        //  GET by employeeId, departmentId, or locationId
        [HttpGet("get")]
        public async Task<IActionResult> GetMappings([FromQuery] int? employeeId, [FromQuery] int? departmentId, [FromQuery] int? locationId)
        {
            try
            {
                var result = await _weekendPolicyMappingService.GetWeekendPolicyMappings(employeeId, departmentId, locationId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Fetch failed", error = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateMapping([FromBody] WeekendPolicyMapping mapping)
        {
            try
            {
                var success = await _weekendPolicyMappingService.UpdateWeekendPolicyMapping(mapping);
                if (success)
                    return Ok(new { message = "Mapping updated successfully" });
                else
                    return NotFound(new
                    {
                        message = "Mapping not found or update failed",
                        input = mapping // See what values you sent
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Update failed",
                    error = ex.Message,
                    stack = ex.StackTrace,
                    inner = ex.InnerException?.Message
                });
            }
        }


        // DELETE
     [HttpDelete("delete/{mappingId}")]
public async Task<IActionResult> DeleteMapping(int mappingId)
{
    try
    {
        if (mappingId <= 0)
        {
            return BadRequest(new { message = "Invalid MappingId. It must be greater than 0." });
        }

        var success = await _weekendPolicyMappingService.DeleteWeekendPolicyMapping(mappingId);

        if (success)
        {
            return Ok(new { message = "Mapping deleted successfully", mappingId });
        }
        else
        {
            return NotFound(new
            {
                message = "Mapping not found. Delete could not be performed.",
                mappingId
            });
        }
    }
    catch (Exception ex)
    {
        return StatusCode(500, new
        {
            message = "Delete failed due to server error.",
            error = ex.Message,
            stack = ex.StackTrace,
            inner = ex.InnerException?.Message
        });
    }
}

    }
}
