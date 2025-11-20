using HIT.BLL.Interfaces.Attendance;
using HIT.Common.DTOs.Attendance;
using HIT.Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        private readonly GeoLocationService _geoLocationService;


        public AttendanceController(
            IAttendanceService attendanceService,
                GeoLocationService geoLocationService


            )
        {
            _attendanceService = attendanceService;
            _geoLocationService = geoLocationService;

        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] AttendanceWithLocationRequest request)
        {
            try
            {
                var attendance = await _attendanceService.CreateAttendanceAsync(
                    request.Attendance,
                    request.Latitude,
                    request.Longitude,
                    request.AccuracyMeters,
                    request.Source,
                    request.Address,
                    request.City,
                    request.State,
                    request.Country,
                    request.PostalCode,
                    request.LocationType,
                    request.DeviceInfo,
                    request.IPAddress,
                    request.CapturedAt,
                    request.Remarks);

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateAttendanceRequest request)
        {
            try
            {
                var ip = GetClientIp();

                var latClaim = User.FindFirst("Latitude")?.Value;
                var longClaim = User.FindFirst("Longitude")?.Value;

                double? latitude = double.TryParse(latClaim, out var la) ? la : null;
                double? longitude = double.TryParse(longClaim, out var lo) ? lo : null;

                var result = await _attendanceService.UpdateAttendanceAsync(request, latitude, longitude);

                if (!result)
                    return NotFound(new { Message = "Attendance not found" });

                return Ok(new
                {
                    Message = "Attendance updated successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _attendanceService.DeleteAttendanceAsync(id);

                return result
                    ? Ok(new { Message = "Attendance deleted successfully" })
                    : Ok(new { Message = "Attendance already deleted or does not exist" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var attendance = await _attendanceService.GetAttendanceByIdAsync(id);
                if (attendance == null)
                    return NotFound(new { Message = "Attendance not found" });

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var attendances = await _attendanceService.GetAllAttendancesAsync();
                return Ok(attendances);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        [HttpGet("GetByEmployeeId/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            try
            {
                var attendances = await _attendanceService.GetAttendancesByEmployeeIdAsync(employeeId);

                if (attendances == null || !attendances.Any())
                    return NotFound(new { Message = "No attendance records found for this employee." });

                return Ok(attendances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpGet("employee/{employeeId}/punch-count")]
        public async Task<IActionResult> GetPunchCount(int employeeId, [FromQuery] DateTime date)
        {
            try
            {
                var count = await _attendanceService.GetPunchCountByEmployeeIdAndDateAsync(employeeId, date);
                return Ok(new { EmployeeId = employeeId, Date = date.Date, PunchCount = count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                // Assuming your attendance service knows the current company from token
                int companyId = 0; // optional, or fetch from token if needed
                var fileBytes = await _attendanceService.ExportAttendanceToExcelAsync();

                // Return as downloadable file
                var fileName = $"Attendance_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
                return File(fileBytes,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
        public class AttendanceImportRequest
        {
            public IFormFile File { get; set; }
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Import([FromForm] AttendanceImportRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest(new { Message = "No file uploaded." });

            using var stream = request.File.OpenReadStream();
            int createdRecords = await _attendanceService.ImportAttendanceFromExcelAsync(stream);

            return Ok(new
            {
                Message = $"Attendance imported successfully. Total records created: {createdRecords}"
            });
        }





        private string? GetClientIp()
        {
            // Try X-Forwarded-For header first (if behind proxy/load balancer)
            var forwarded = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwarded))
            {
                return forwarded.Split(',').FirstOrDefault();
            }
            // Fall back to direct connection
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}
