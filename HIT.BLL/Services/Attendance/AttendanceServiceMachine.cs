using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Attendance;
using HIT.BLL.Interfaces.Biometric;
using HIT.Common.DTOs.Biometric;
using HIT.Common.DTOs.Shift;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using System.Net.Http;

namespace HIT.BLL.Services.Attendance
{
    public class AttendanceServiceMachine : IAttendanceServiceMachine
    {
        private readonly IAttendanceRepositoryMachine _repo;
        private readonly IBiometricAttendanceService _biometricService;
        private readonly IShiftService _shiftService;
        private static readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        public AttendanceServiceMachine(
            IAttendanceRepositoryMachine repo,
            IBiometricAttendanceService biometricService,
            IShiftService shiftService)
        {
            _repo = repo;
            _biometricService = biometricService;
            _shiftService = shiftService;
        }

        public async Task SavePunchAsync(string deviceUserId, DateTime time, string mode, string state, string sn)
        {
            // create log
            var log = new AttendanceLog
            {
                UserId = deviceUserId,
                PunchTime = time,
                Mode = mode,
                State = state,
                DeviceSN = sn
            };

            await _repo.SaveAsync(log); // save directly

            _ = Task.Run(async () =>
            {
                try
                {
                    // Map device user to employee
                    int? employeeId = await _repo.GetEmployeeIdByDeviceUserIdAsync(deviceUserId, sn);
                    if (employeeId == null) return;

                    // Get shift
                    var shift = await _shiftService.GetShiftByEmployeeIdAsync(employeeId.Value);
                    if (shift == null) return;

                    // Determine IN / OUT
                    string punchType = DeterminePunchType(shift, time);

                    // Create biometric request
                    var req = new DeviceAttendanceRequest
                    {
                        PayCode = employeeId.Value.ToString(),
                        DeviceCode = sn,
                        PunchDateTime = time,
                        PunchType = punchType,
                        VerificationMode = mode,
                        VerificationState = int.Parse(state),
                        WorkCode = null,
                        DeviceSerialNumber = sn,
                    };

                    await _biometricService.ProcessDeviceAttendanceAsync(req);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing punch: {ex.Message}");
                }
            });
        }
        public async Task PullLogsFromMachineAsync(string deviceSN, string machineIP)
        {
            try
            {
                var url = $"http://{machineIP}:83/iclock/cdata?SN={deviceSN}&ATTLOG=ALL";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode) return;

                var rawData = await response.Content.ReadAsStringAsync();
                var lines = rawData.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length < 4) continue;

                    var deviceUserId = parts[0].Trim();
                    if (!DateTime.TryParse(parts[1], out var punchTime)) continue;

                    var mode = parts[2].Trim();
                    var state = parts[3].Trim();

                    await SavePunchAsync(deviceUserId, punchTime, mode, state, deviceSN);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error pulling logs from {machineIP} ({deviceSN}): {ex.Message}");
            }
        }

        public async Task PullAllMachinesAsync(IEnumerable<(string SN, string IP)> devices)
        {
            foreach (var (SN, IP) in devices)
            {
                await PullLogsFromMachineAsync(SN, IP);
            }
        }

        public async Task<IEnumerable<AttendanceLog>> GetLogsAsync()
        {
            return await _repo.GetAllAsync();
        }

        private string DeterminePunchType(ShiftResponse shift, DateTime punchTime)
        {
            var shiftStart = punchTime.Date + shift.ShiftStart;
            var shiftEnd = punchTime.Date + shift.ShiftEnd;

            if (shift.MarginBeforeShift.HasValue)
                shiftStart -= shift.MarginBeforeShift.Value;

            if (shift.MarginAfterShift.HasValue)
                shiftEnd += shift.MarginAfterShift.Value;

            var midpoint = shiftStart + TimeSpan.FromTicks((shiftEnd - shiftStart).Ticks / 2);
            return punchTime <= midpoint ? "IN" : "OUT";
        }
    }
}
