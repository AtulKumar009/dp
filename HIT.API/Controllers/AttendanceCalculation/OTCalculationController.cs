using HIT.BLL.Interfaces.Policy.AttendancePolicy;
using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.OT;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.AttendanceCalculation
{
    [ApiController]
    [Route("api/[controller]")]
    public class OTCalculationController : ControllerBase
    {
        private readonly IOTCalculationService _otCalculationService;

        public OTCalculationController(IOTCalculationService otCalculationService)
        {
            _otCalculationService = otCalculationService;
        }

        // GET: api/OTCalculation
        [HttpGet]
        public async Task<IActionResult> GetAllOTCalculations()
        {
            try
            {
                var otList = await _otCalculationService.GetAllOTCalculationsAsync();

                if (otList == null)
                    return NotFound(new { StatusCode = 404, Message = "No OT calculations found", Response = otList });

                return Ok(new { StatusCode = 200, Message = "Fetched successfully", Response = otList });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = $"Error fetching OT calculations: {ex.Message}", Response = (object)null });
            }
        }

        // GET: api/OTCalculation/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOTCalculationById(int id)
        {
            try
            {
                var ot = await _otCalculationService.GetOTCalculationByAttendanceAsync(id);

                if (ot == null || !ot.Success)
                    return NotFound(new { StatusCode = 404, Message = ot?.Message ?? "OT calculation not found", Response = ot });

                return Ok(new { StatusCode = 200, Message = "Fetched successfully", Response = ot });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = $"Error fetching OT calculation: {ex.Message}", Response = (object)null });
            }
        }

        // GET: api/OTCalculation/summary/{attendanceId}
        [HttpGet("summary/{attendanceId:int}")]
        public async Task<IActionResult> GetOTSummary(int attendanceId)
        {
            try
            {
                var raw = await _otCalculationService.GetRawOTByAttendanceAsync(attendanceId);
                var adjusted = await _otCalculationService.GetAdjustedOTByAttendanceAsync(attendanceId);

                if (raw == null && adjusted == null)
                    return NotFound(new { StatusCode = 404, Message = "No OT record found for given attendanceId", Response = (object)null });

                var summary = new
                {
                    AttendanceRecordId = attendanceId,
                    Raw = raw,
                    Adjusted = adjusted,
                    HasAdjustment = adjusted != null && (adjusted.OTMinutes != raw?.OTMinutes || adjusted.OTAmount != raw?.OTAmount)
                };

                return Ok(new { StatusCode = 200, Message = "OT Summary fetched successfully", Response = summary });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = $"Error fetching OT Summary: {ex.Message}", Response = (object)null });
            }
        }

        // POST: api/OTCalculation
        [HttpPost]
        public async Task<IActionResult> CreateOTCalculation([FromBody] OTCalculationRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { StatusCode = 400, Message = "Invalid request", Response = (object)null });

                var result = await _otCalculationService.CreateOTCalculationAsync(request);

                if (!result.Success)
                    return BadRequest(new { StatusCode = 400, Message = result.Message, Response = result });

                return Ok(new { StatusCode = 200, Message = result.Message, Response = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = $"Error creating OT calculation: {ex.Message}", Response = (object)null });
            }
        }
    }
}
