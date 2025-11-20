using HIT.BLL.Interfaces.Attendance;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeekendPolicyController : ControllerBase
    {
        private readonly IWeekendPolicyService _weekendPolicyService;

        public WeekendPolicyController(IWeekendPolicyService weekendPolicyService)
        {
            _weekendPolicyService = weekendPolicyService;
        }
        [HttpPost("insert-or-update")]
        public async Task<IActionResult> InsertOrUpdate([FromBody] WeekendPolicyMaster model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Invalid model", error = "Request body is null" });
                }

                var newId = await _weekendPolicyService.InsertOrUpdateWeekendPolicyAsync(model);
                return Ok(new { weekendPolicyId = newId });
            }
            catch (SqlException sqlEx)
            {
                return BadRequest(new
                {
                    message = "SQL Error while inserting or updating Weekend Policy",
                    error = sqlEx.Message,
                    innerException = sqlEx.InnerException?.Message,
                    stackTrace = sqlEx.StackTrace
                });
            }
            catch (DbUpdateException dbEx)
            {
                return BadRequest(new
                {
                    message = "Database update error",
                    error = dbEx.Message,
                    innerException = dbEx.InnerException?.Message,
                    stackTrace = dbEx.StackTrace
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "General error inserting or updating Weekend Policy",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var policies = await _weekendPolicyService.GetAllWeekendPoliciesAsync();
                return Ok(policies);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "Error fetching Weekend Policies",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var policy = await _weekendPolicyService.GetWeekendPolicyByIdAsync(id);
                if (policy == null)
                    return NotFound(new { message = "Weekend Policy not found" });

                return Ok(policy);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "Error while fetching Weekend Policies by ID",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _weekendPolicyService.DeleteWeekendPolicyAsync(id);
                if (!result)
                    return NotFound(new { message = "Weekend Policy not found or already deleted" });

                return Ok(new { message = "Weekend Policy deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                
                { 
                    message = "Error deleting Weekend Policy",
                    error = ex.Message ,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                
                
                });
            }
        }
    }
}
