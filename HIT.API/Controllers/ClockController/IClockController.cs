using HIT.BLL.Interfaces.Attendance;
using Microsoft.AspNetCore.Mvc;

namespace HIT.API.Controllers.ClockController
{
    [ApiController]
    [Route("iclock")]
    public class IClockController : ControllerBase
    {
        private readonly IAttendanceServiceMachine _attendanceMachine;

        public IClockController(IAttendanceServiceMachine attendanceMachine)
        {
            _attendanceMachine = attendanceMachine;
        }

        // 1️⃣ Receive live punch from device callback
        // Example: /iclock/cdata?SN=HDP123&ATTLOG=7,2025-11-25 12:30:00,IN,0
        [HttpGet("cdata")]
        public async Task<IActionResult> ReceiveAttendance(
            [FromQuery] string? SN,
            [FromQuery] string? ATTLOG)
        {
            if (string.IsNullOrWhiteSpace(ATTLOG))
                return Ok("OK");

            try
            {
                var parts = ATTLOG.Split(',');
                if (parts.Length < 4)
                    return Ok("OK");

                var deviceUserId = parts[0].Trim();
                if (!DateTime.TryParse(parts[1], out var punchTime))
                    return Ok("OK");

                var mode = parts[2].Trim();
                var state = parts[3].Trim();

                await _attendanceMachine.SavePunchAsync(deviceUserId, punchTime, mode, state, SN ?? "");

                return Ok("OK");
            }
            catch
            {
                return Ok("OK");
            }
        }

        // 2️⃣ Pull all logs from a machine manually
        // Example: /iclock/pull?SN=TEST&IP=192.168.1.30
        [HttpGet("pull")]
        public async Task<IActionResult> PullFromMachine([FromQuery] string SN, [FromQuery] string IP)
        {
            if (string.IsNullOrWhiteSpace(SN) || string.IsNullOrWhiteSpace(IP))
                return BadRequest("SN and IP are required.");

            await _attendanceMachine.PullLogsFromMachineAsync(SN, IP);
            return Ok("Pulled logs from machine");
        }

        // 3️⃣ Get all saved logs from database
        // Example: /iclock/logs
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var list = await _attendanceMachine.GetLogsAsync();
            return Ok(list);
        }
    }
}
