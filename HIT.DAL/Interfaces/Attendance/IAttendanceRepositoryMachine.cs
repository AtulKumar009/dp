using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IAttendanceRepositoryMachine
    {
        Task SaveAsync(AttendanceLog log);
        Task<IEnumerable<AttendanceLog>> GetAllAsync();
        Task<int?> GetEmployeeIdByDeviceUserIdAsync(string deviceUserId, string deviceSN);

    }
}
