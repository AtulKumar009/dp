using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Attendance
{
    public interface IAttendanceServiceMachine
    {
        Task SavePunchAsync(string userId, DateTime time, string mode, string state, string sn);
        Task<IEnumerable<AttendanceLog>> GetLogsAsync();
        Task PullLogsFromMachineAsync(string deviceSN, string machineIP);
        Task PullAllMachinesAsync(IEnumerable<(string SN, string IP)> devices);

    }
}
