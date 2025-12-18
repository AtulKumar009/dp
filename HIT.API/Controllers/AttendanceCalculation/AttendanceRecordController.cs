using HIT.BLL.Interfaces.AttendanceCalculation;
using HIT.Common.DTOs.AttendanceCalculation;
using HIT.Common.DTOs.Policy.AttendancePolicy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.API.Controllers.AttendanceCalculation
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceRecordController : ControllerBase
    {
        private readonly IAttendanceRecordService _attendanceRecordService;
        private readonly ILogger<AttendanceRecordController> _logger;

        public AttendanceRecordController(
            IAttendanceRecordService attendanceRecordService,
            ILogger<AttendanceRecordController> logger)
        {
            _attendanceRecordService = attendanceRecordService;
            _logger = logger;
        }

        /// <summary>
        /// Create an attendance record for an employee
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAttendanceRecord([FromBody] AttendanceRecordRequest request)
        {
            if (request == null)
                return BadRequest(new { StatusCode = 400, Message = "Invalid request payload", Data = (object)null });

            try
            {
                var attendanceRecord = await _attendanceRecordService.CreateAttendanceRecordAsync(request);
                return Ok(new { StatusCode = 200, Message = "Success", Data = attendanceRecord });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = ex.InnerException?.Message ?? ex.Message,
                    Error = ex.Message,
                    Data = (object)null
                });
            }
        }
       

        /// <summary>
        /// Get attendance record by ID
        /// </summary>
        [HttpGet("getAttendancerecord/{id}")]
        public async Task<IActionResult> GetAttendanceRecordById(int id)
        {
            try
            {
                var record = await _attendanceRecordService.GetAttendanceRecordByIdAsync(id);
                if (record == null)
                    return NotFound(new { StatusCode = 404, Message = "Attendance record not found", Data = (object)null });

                string userMessage = $"Attendance record fetched for employee {record.EmployeeId} on {record.AttendanceDate:yyyy-MM-dd}.";
                if (record.IsDeductedHalfDay) userMessage += " | Half-day deduction applied.";
                if (record.IsDeductedFullDay) userMessage += " | Full-day deduction applied.";
                if (record.ShiftSegments != null && record.ShiftSegments.Any(s => s.OTMinutes > 0))
                    userMessage += $" | OT: {record.ShiftSegments.Sum(s => s.OTMinutes)} mins.";

                return Ok(new { StatusCode = 200, Message = userMessage, Data = record });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Failed to fetch attendance record", Error = ex.Message, Data = (object)null });
            }
        }

        /// <summary>
        /// Get all attendance records
        /// </summary>
        [HttpGet("getAttendancerecord/all")]
        public async Task<IActionResult> GetAllAttendanceAsync()
        {
            try
            {
                var records = await _attendanceRecordService.GetAllAttendanceRecordsAsync();
                if (records == null || !records.Any())
                    return NotFound(new { StatusCode = 404, Message = "No attendance records found", Data = (object)null });

                string userMessage = $"Fetched {records.Count} attendance record(s) successfully.";
                int totalOT = records.Sum(r => r.ShiftSegments?.Sum(s => s.OTMinutes) ?? 0);
                int halfDays = records.Count(r => r.IsDeductedHalfDay);
                int fullDays = records.Count(r => r.IsDeductedFullDay);

                if (totalOT > 0) userMessage += $" | Total OT across all records: {totalOT} mins.";
                if (halfDays > 0) userMessage += $" | Half-day deductions: {halfDays}.";
                if (fullDays > 0) userMessage += $" | Full-day deductions: {fullDays}.";

                return Ok(new { StatusCode = 200, Message = userMessage, Data = records });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Failed to fetch attendance records", Error = ex.Message, Data = (object)null });
            }
        }
        /// Generate monthly attendance for an employee
        /// </summary>
        [HttpPost("generateMonthlyAttendance")]
        public async Task<IActionResult> GenerateMonthlyAttendance([FromBody] MonthlyAttendanceRecordRequest request)
        {
            if (request == null)
                return BadRequest(new { StatusCode = 400, Message = "Invalid request payload", Data = (object)null });

            try
            {
                var (records, message) = await _attendanceRecordService.GenerateMonthlyAttendanceAsync(request);

                if (records == null || !records.Any())
                    return NotFound(new { StatusCode = 404, Message = "No attendance records generated", Data = (object)null });

                return Ok(new { StatusCode = 200, Message = message, Data = records });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "Failed to generate monthly attendance", Error = ex.Message, Data = (object)null });
            }
        }

        /// <summary>
        /// Generate attendance for all employees for a specific date
        /// </summary>
        /// <param name="date">Date to generate attendance for (yyyy-MM-dd)</param>
        [HttpPost("GenerateForDate")]
        public async Task<IActionResult> GenerateAttendanceForDate([FromQuery] DateTime date)
        {
            if (date == default)
                return BadRequest("Invalid date");

            try
            {
                var result = await _attendanceRecordService.GenerateAttendanceForDateAsync(date);
                return Ok(new
                {
                    Success = true,
                    TotalRecords = result.Count,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate attendance for date {Date}", date.ToString("yyyy-MM-dd"));
                return StatusCode(500, new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }


    }
}
