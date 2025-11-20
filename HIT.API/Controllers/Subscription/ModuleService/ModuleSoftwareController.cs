using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Subscription.ModuleInterface;
using HIT.Common.DTOs.Subscription.ModuelModel;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.Subscription.ModuleService
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModuleSoftwareController : ControllerBase
    {
        private readonly IModuleSoftwareService _moduleSoftwareService;

        public ModuleSoftwareController(IModuleSoftwareService moduleSoftwareService)
        {
            _moduleSoftwareService = moduleSoftwareService;
        }

        /// <summary>
        /// Create a new module software
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ModuleSoftwareResponse>>> CreateModuleSoftware([FromBody] ModuleSoftwareRequest request, bool isGlobal = true)
        {
            try
            {
                var result = await _moduleSoftwareService.CreateModuleSoftwareAsync(request, isGlobal);
                return StatusCode(201, new ApiResponse<ModuleSoftwareResponse>
                {
                    Success = true,
                    Message = "Module software created successfully",
                    Data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object> { Success = false, Message = "An unexpected error occurred." });
            }
        }

        /// <summary>
        /// Get all module softwares for the current company
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ModuleSoftwareResponse>>>> GetAllModuleSoftwares()
        {
            try
            {
                var modules = await _moduleSoftwareService.GetAllModuleSoftwaresAsync();
                return Ok(new ApiResponse<List<ModuleSoftwareResponse>>
                {
                    Success = true,
                    Message = modules.Any() ? "Module softwares retrieved successfully" : "No module softwares found",
                    Data = modules
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving module softwares"
                });
            }
        }

        /// <summary>
        /// Get module softwares by module ID
        /// </summary>
        [HttpGet("by-module/{moduleId}")]
        public async Task<ActionResult<ApiResponse<List<ModuleSoftwareResponse>>>> GetModuleSoftwaresByModuleId(int moduleId)
        {
            try
            {
                var modules = await _moduleSoftwareService.GetByModuleIdAsync(moduleId);
                return Ok(new ApiResponse<List<ModuleSoftwareResponse>>
                {
                    Success = true,
                    Message = modules.Any() ? "Module softwares retrieved successfully" : "No module softwares found for the specified module ID",
                    Data = modules
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving module softwares"
                });
            }
        }

        /// <summary>
        /// Update a module software (partial update supported)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ModuleSoftwareResponse>>> UpdateModuleSoftware(int id, [FromBody] ModuleSoftwareRequest request)
        {
            try
            {
                var result = await _moduleSoftwareService.UpdateModuleSoftwareAsync(id, request);
                return Ok(new ApiResponse<ModuleSoftwareResponse>
                {
                    Success = true,
                    Message = "Module software updated successfully",
                    Data = result
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating module software"
                });
            }
        }



        [HttpGet("all-for-user")]
        public async Task<ActionResult<ApiResponse<List<ModuleSoftwareResponse>>>> GetAllModulesForUser()
        {
            try
            {
                var modules = await _moduleSoftwareService.GetAllModulesForUserAsync();
                return Ok(new ApiResponse<List<ModuleSoftwareResponse>>
                {
                    Success = true,
                    Message = modules.Any() ? "Modules retrieved successfully" : "No modules available",
                    Data = modules
                });
            }
            catch (ModuleSoftwareException ex)
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving modules"
                });
            }
        }
    }

    /// <summary>
    /// Standard API response format
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}