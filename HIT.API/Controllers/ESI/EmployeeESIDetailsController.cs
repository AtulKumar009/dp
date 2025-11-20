using HIT.BLL.Interfaces.ESI;
using HIT.Common.DTOs.ESI;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.ESI
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeESIDetailsController : ControllerBase
    {
        private readonly IEmployeeESIDetailsService _employeeESIDetailsService;

        public EmployeeESIDetailsController(IEmployeeESIDetailsService employeeESIDetailsService)
        {
            _employeeESIDetailsService = employeeESIDetailsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployeeESIDetails()
        {
            try
            {
                var result = await _employeeESIDetailsService.GetAllEmployeeESIDetails();
                return Ok(new
                {
                    Status = "Success",
                    Message = "Employee ESI details fetched successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Error",
                    Message = $"Failed to fetch Employee ESI details: {ex.Message}"
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeESIDetailsById(int id)
        {
            try
            {
                var result = await _employeeESIDetailsService.GetEmployeeESIDetailsByIdAsync(id);
                if (result == null)
                    return NotFound(new { Status = "Error", Message = "Employee ESI detail not found" });

                return Ok(new
                {
                    Status = "Success",
                    Message = "Employee ESI detail fetched successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Error",
                    Message = $"Failed to fetch Employee ESI detail: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeESIDetails([FromBody] EmployeeESIDetailsRequest request)
        {
            try
            {
                var result = await _employeeESIDetailsService.CreateEmployeeESIDetails(request);
                return Ok(new
                {
                    Status = "Success",
                    Message = "Employee ESI detail created successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Error",
                    Message = $"Failed to create Employee ESI detail: {ex.Message}"
                });
            }
        }
    }
}
