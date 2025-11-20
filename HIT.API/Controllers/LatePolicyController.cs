using HIT.BLL.Interfaces.Policy.Late_Policy;
using HIT.Common.DTOs.Policy.LatePolicy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LatePolicyController : ControllerBase
    {
        private readonly ILatePolicyService _latePolicyService;

        public LatePolicyController(ILatePolicyService latePolicyService)
        {
            _latePolicyService = latePolicyService;
        }

        // ✅ 1️⃣ Create Late Policy
        [HttpPost("create")]
        public async Task<IActionResult> CreateLatePolicy([FromBody] LatePolicyMasterRequest dto)
        {
            if (dto == null)
                return BadRequest("Request body is null.");

            try
            {
                var response = await _latePolicyService.CreateLatePolicyAsync(dto);
                return Ok(new
                {
                    message = "Late Policy created successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating Late Policy",
                    error = ex.Message
                });
            }
        }

        // ✅ 2️⃣ Get Late Policy by ID
        [HttpGet("{policyId}")]
        public async Task<IActionResult> GetLatePolicyById(int policyId)
        {
            if (policyId <= 0)
                return BadRequest("Invalid policy ID.");

            try
            {
                var response = await _latePolicyService.GetLatePolicyByIdAsync(policyId);
                if (response == null)
                    return NotFound(new { message = "Late Policy not found" });

                return Ok(new
                {
                    message = "Late Policy fetched successfully",
                    data = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching Late Policy by ID",
                    error = ex.Message
                });
            }
        }

        // ✅ 3️⃣ Get Late Policy for an Employee
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetLatePolicyForEmployee(int employeeId, [FromQuery] DateTime attendanceDate)
        {
            if (employeeId <= 0)
                return BadRequest("Invalid employee ID.");
            if (attendanceDate == default)
                attendanceDate = DateTime.Now;

            try
            {
                var response = await _latePolicyService.GetLatePolicyForEmployeeAsync(employeeId, attendanceDate);
                if (response == null)
                    return NotFound(new
                    {
                        message = $"No active Late Policy found for Employee ID {employeeId} on {attendanceDate:yyyy-MM-dd}"
                    });

                return Ok(new
                {
                    message = "Late Policy fetched successfully for employee",
                    data = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching Late Policy for Employee",
                    error = ex.Message
                });
            }
        }

        // ✅ 4️⃣ Get All Late Policies
        [HttpGet("all")]
        public async Task<IActionResult> GetAllLatePolicies()
        {
            try
            {
                var policies = await _latePolicyService.GetAllLatePoliciesAsync();
                return Ok(new
                {
                    message = "Late Policies fetched successfully",
                    data = policies
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching all Late Policies",
                    error = ex.Message
                });
            }
        }

        // ✅ 5️⃣ Update Late Policy
        [HttpPut("update/{policyId}")]
        public async Task<IActionResult> UpdateLatePolicy(int policyId, [FromBody] LatePolicyMasterRequest dto)
        {
            if (policyId <= 0)
                return BadRequest("Invalid policy ID.");
            if (dto == null)
                return BadRequest("Request body is null.");

            try
            {
                var updated = await _latePolicyService.UpdateLatePolicyAsync(policyId, dto);
                if (!updated)
                    return NotFound(new { message = "Late Policy not found or not updated" });

                return Ok(new { message = "Late Policy updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error updating Late Policy",
                    error = ex.Message
                });
            }
        }

        // ✅ 6️⃣ Delete Late Policy
        [HttpDelete("delete/{policyId}")]
        public async Task<IActionResult> DeleteLatePolicy(int policyId)
        {
            if (policyId <= 0)
                return BadRequest("Invalid policy ID.");

            try
            {
                var deleted = await _latePolicyService.DeleteLatePolicyAsync(policyId);
                if (!deleted)
                    return NotFound(new { message = "Late Policy not found or not deleted" });

                return Ok(new { message = "Late Policy deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error deleting Late Policy",
                    error = ex.Message
                });
            }
        }

        // ✅ 7️⃣ Toggle Active Status
        [HttpPatch("toggle-status/{policyId}")]
        public async Task<IActionResult> ToggleActiveStatus(int policyId, [FromQuery] bool isActive)
        {
            if (policyId <= 0)
                return BadRequest("Invalid policy ID.");

            try
            {
                var toggled = await _latePolicyService.ToggleActiveStatusAsync(policyId, isActive);
                if (!toggled)
                    return NotFound(new { message = "Late Policy not found or status not changed" });

                return Ok(new { message = $"Late Policy status updated to {(isActive ? "Active" : "Inactive")}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error updating Late Policy status",
                    error = ex.Message
                });
            }
        }
    }
}

