using HIT.BLL.Interfaces.PF;
using HIT.Common.DTOs.PF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.PF
{
    [ApiController]
    [Route("api/[controller]")]
    public class PFEmployeeMappingController : ControllerBase
    {
        private readonly IPFEmployeeMappingService _pfEmployeeMappingService;

        public PFEmployeeMappingController(IPFEmployeeMappingService pfEmployeeMappingService)
        {
            _pfEmployeeMappingService = pfEmployeeMappingService;
        }

        /// <summary>
        /// Create PF Employee Mapping
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] createPFEmployeeMappingRequest request)
        {
            try
            {
                var result = await _pfEmployeeMappingService.CreatePFEmployeeMappingAsync(request);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "PF Employee Mapping created successfully",
                    Response = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error creating PF Employee Mapping: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Update PF Employee Mapping
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] updatePFEmployeeMappingRequest request)
        {
            try
            {
                var result = await _pfEmployeeMappingService.UpdatePFEmployeeMappingAsync(id, request);
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "PF Employee Mapping updated successfully",
                    Response = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error updating PF Employee Mapping: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Get PF Employee Mapping by Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _pfEmployeeMappingService.GetPFEmployeeMappingByIdAsync(id);
                if (result == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"PF Employee Mapping with Id {id} not found"
                    });
                }

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "PF Employee Mapping retrieved successfully",
                    Response = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving PF Employee Mapping: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Get all PF Employee Mappings
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _pfEmployeeMappingService.GetAllPFEmployeeMappingAsync();
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = result.Count == 0
                        ? "No PF Employee Mappings found"
                        : "PF Employee Mappings retrieved successfully",
                    Response = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving PF Employee Mappings: {ex.Message}"
                });
            }
        }
    }
}
