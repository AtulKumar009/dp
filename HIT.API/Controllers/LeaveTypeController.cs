using HIT.BLL.Interfaces.Policy;
using HIT.Common.DTOs.Policy; // <-- Use DTO namespace
using HIT.Common.Helpers;
using HIT.DAL.Models.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveTypeController : ControllerBase
    {
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveTypeController(ILeaveTypeService leaveTypeService)
        {
            _leaveTypeService = leaveTypeService;
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveOrUpdateLeaveType([FromBody] LeaveTypeCreateDto dto)
        {
            var (isSuccess, leaveType, message) = await _leaveTypeService.SaveOrUpdateAsync(dto);

            if (isSuccess)
                return Ok(new { message, data = leaveType });

            return BadRequest(new { message });

        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateLeaveTypeAsync([FromBody] UpdateLeaveTypeDTO dto)
        {
            try
            {
                var (isSuccess, leaveType, message) = await _leaveTypeService.UpdateLeaveTypeAsync(dto);

                if (isSuccess)
                    return Ok(new { message, data = leaveType });

                // Optional: Add logging here if needed
                return BadRequest(new { message });
            }
            catch (Exception ex)
            {
                // Log the detailed error here (or dump it to console/log file/etc)
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating leave type.",
                    error = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeaveTypeById(int id)
        {
            var leaveType = await _leaveTypeService.GetLeaveTypeByIdAsync(id);

            if (leaveType == null)
                return NotFound(new { message = "Leave Type not found." });

            return Ok(leaveType);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var leaveTypes = await _leaveTypeService.GetAllLeaveTypesAsync();
                return Ok(leaveTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching leave types.",
                    error = ex.Message
                });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeaveTypeAsync(int id)
        {
            var (isSuccess, message) = await _leaveTypeService.DeleteLeaveTypeAsync(id);

            if (isSuccess)
                return Ok(new { message });

            return NotFound(new { message });
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveLeaveTypes()
        {
            var leaveTypes = await _leaveTypeService.GetActiveLeaveTypesAsync();

            if (leaveTypes == null || !leaveTypes.Any())
                return NotFound(new { message = "No active leave types found." });

            return Ok(leaveTypes);
        }

        [HttpPost("leave-type-role")]
        public async Task<IActionResult> MapLeaveTypeToRole([FromBody] LeaveTypeRoleMappingRequest request)
        {
            if (request == null || request.LeaveTypeId <= 0 || request.RoleId <= 0)
                return BadRequest("Invalid mapping request.");

            var result = await _leaveTypeService.MapLeaveTypeToRoleAsync(request.LeaveTypeId, request.RoleId);

            if (result)
                return Ok(new { message = "Mapping successful"  , data=request});

            return StatusCode(500, new { message = "Failed to map leave type to role" });
        }
        [HttpPut("leave-type-role/{mappingId}")]
        public async Task<IActionResult> UpdateLeaveTypeRoleMapping(int mappingId, [FromBody] LeaveTypeRoleMappingRequest request)
        {
            if (request == null || request.LeaveTypeId <= 0 || request.RoleId <= 0)
                return BadRequest("Invalid update data.");

            var result = await _leaveTypeService.UpdateLeaveTypeRoleMappingAsync(mappingId, request.LeaveTypeId, request.RoleId);

            if (result)
                return Ok(new { message = "Mapping updated successfully" , data= request });

            return StatusCode(500, new { message = "Failed to update mapping" });
        }
        [HttpDelete("leave-type-role/{mappingId}")]
        public async Task<IActionResult> DeleteLeaveTypeRoleMapping(int mappingId)
        {
            var result = await _leaveTypeService.DeleteLeaveTypeRoleMappingAsync(mappingId);

            if (result)
                return Ok(new { message = "Mapping deleted successfully" });

            return StatusCode(500, new { message = "Failed to delete mapping" });
        }
        [HttpGet("leave-type-role")]
        public async Task<IActionResult> GetAllLeaveTypeRoleMappings()
        {
            var mappings = await _leaveTypeService.GetAllLeaveTypeRoleMappingsAsync();

            if (mappings.Any())
                return Ok(mappings);

            return NotFound(new { message = "No mappings found" });
        }
        [HttpGet("leave-type-role/{mappingId}")]
        public async Task<IActionResult> GetLeaveTypeRoleMappingById(int mappingId)
        {
            var mapping = await _leaveTypeService.GetLeaveTypeRoleMappingByIdAsync(mappingId);

            if (mapping == null)
                return NotFound(new { message = $"Mapping with ID {mappingId} not found." });

            return Ok(mapping);
        }
        [HttpGet("by-role/{roleId}")]
        public async Task<IActionResult> GetLeaveTypesByRoleId(int roleId)
        {
            var result = await _leaveTypeService.GetLeaveTypesByRoleIdAsync(roleId);

            if (result == null || !result.Any())
                return Ok(new List<LeaveTypeRoleMappingViewRequest>()); // 200 with empty list

            return Ok(result);
        }

        [HttpPost("leave-type-location/add")]
        public async Task<IActionResult> MapLeaveTypeToLocation([FromBody] LeaveTypeLocationMappingRequest request)
        {
            Console.WriteLine("[INFO] Received MapLeaveTypeToLocation request:");
            Console.WriteLine($"        LeaveTypeId: {request.LeaveTypeId}");
            Console.WriteLine($"        LocationId:  {request.LocationId}");

            try
            {
                var (success, message) = await _leaveTypeService.MapLeaveTypeToLocationAsync(request);

                Console.WriteLine(success
                    ? "[SUCCESS] Mapping completed successfully."
                    : "[FAILURE] Mapping failed: " + message);

                return success
                    ? Ok(new { message , data= request })
                    : BadRequest(new { message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in MapLeaveTypeToLocation: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPut("leave-type-location/update/{mappingId}")]
        public async Task<IActionResult> Update(int mappingId, [FromBody] UpdateLeaveTypeLocationDto dto)
        {
            if (mappingId <= 0 || dto == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid data.",
                    Data = dto
                });
            }

            var result = await _leaveTypeService.UpdateLeaveTypeLocationMappingAsync(mappingId, dto);

            if (result)
            {
                return Ok(new
                {
                    Success = true,
                    Message = "Leave type-location mapping updated successfully.",
                    Data = new
                    {
                        MappingId = mappingId,
                        Request = dto
                    }
                });
            }

            return StatusCode(500, new
            {
                Success = false,
                Message = "Update failed due to server error.",
                Data = new
                {
                    MappingId = mappingId,
                    Request = dto
                }
            });
        }
        [HttpDelete("leave-type-location/delete/{mappingId:int}")]
        public async Task<IActionResult> DeleteLeaveTypeLocationMapping(int mappingId)
        {
            Console.WriteLine($"[INFO] Request to delete mappingId: {mappingId}");

            var deleted = await _leaveTypeService.DeleteLeaveTypeLocationMappingAsync(mappingId);

            if (!deleted)
            {
                Console.WriteLine("[FAILURE] Mapping not found or already deleted.");
                return NotFound(new
                {
                    message = $"Mapping with ID {mappingId} was not found or could not be deleted."
                });
            }

            return Ok(new
            {
                message = $"Mapping with ID {mappingId} deleted successfully."
            });
        }

        [HttpGet("leave-type-location/getAll")]
        public async Task<IActionResult> GetAllMappings()
        {
            var mappings = await _leaveTypeService.GetAllMappingsAsync();
            return Ok(mappings);
        }
        [HttpGet("leave-type-location/getById/{mappingId}")]
        public async Task<IActionResult> GetMappingById(int mappingId)
        {
            var result = await _leaveTypeService.GetMappingByIdAsync(mappingId);
            if (result == null)
                return NotFound(new { message = "Mapping not found" });

            return Ok(result);
        }

        [HttpGet("leave-type-location/getBylocation/{locationId}")]
        public async Task<IActionResult> GetLeaveTypesByLocationId(int locationId)
        {
            var result = await _leaveTypeService.GetLeaveTypesByLocationIdAsync(locationId);
            return Ok(result);
        }
        [HttpPost("leave-type-department")]
        public async Task<IActionResult> MapLeaveTypeToDepartment([FromBody] LeaveTypeDepartmentMappingDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request data");

            try
            {
                var success = await _leaveTypeService.AddMappingAsync(dto);
                if (success)
                    return Ok(new { message = "Leave type mapped to department successfully" , data = dto });

                return StatusCode(500, "Failed to map leave type to department");
            }
            catch (Exception ex)
            {
                // 👇 this gives good bug-hunting info
                return StatusCode(500, new
                {
                    message = "An error occurred while mapping leave type to department",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }
        [HttpPut("leave-type-department/{mappingId}")]
        public async Task<IActionResult> UpdateLeaveTypeDepartmentMapping(int mappingId, [FromBody] UpdateLeaveTypeDepartmentDto dto)
        {
            if (dto == null || mappingId <= 0)
                return BadRequest("Invalid input");

            var success = await _leaveTypeService.UpdateLeaveTypeDepartmentMappingAsync(mappingId, dto);

            if (success)
                return Ok(new { message = "Mapping updated successfully" , data = dto });

            return StatusCode(500, new { message = "Failed to update mapping" });
        }


        [HttpGet("leave-type-department/get")]
        public async Task<IActionResult> GetDepartmentMappings()
        {
            var result = await _leaveTypeService.GetAllLeaveTypeDepartmentMappingsAsync();
            return Ok(result);
        }
        [HttpGet("leave-type-department/{departmentId}")]
        public async Task<IActionResult> GetLeaveTypeByDepartmentId(int departmentId)
        {
            if (departmentId <= 0)
                return BadRequest("Invalid department ID");
            var result = await _leaveTypeService.GetLeaveTypeByDepartmentIdAsync(departmentId);
            if (result == null || !result.Any())
                return NotFound(new { message = "No leave types found for this department" });
            return Ok(result);
        }

        [HttpDelete("leave-type-department/delete/{mappingId}")]
        public async Task<IActionResult> DeleteLeaveTypeDepartmentMapping(int mappingId)
        {
            try
            {
                var result = await _leaveTypeService.DeleteLeaveTypeDepartmentMappingAsync(mappingId);

                if (!result)
                    return NotFound($"Mapping with id {mappingId} not found.");

                return Ok(new { message = "Mapping deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"[Controller] Error deleting mapping: {ex.Message}");
            }
        }

        [HttpGet("by-department/{departmentId}")]
        public async Task<IActionResult> GetLeaveTypesByDepartmentId(int departmentId)
        {
            try
            {
                var data = await _leaveTypeService.GetLeaveTypeByDepartmentIdAsync(departmentId);

                if (data == null || !data.Any())
                    return NotFound($"No leave types found for department {departmentId}");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"[Controller] Error fetching leave types: {ex.Message}");
            }
        }
    }
}