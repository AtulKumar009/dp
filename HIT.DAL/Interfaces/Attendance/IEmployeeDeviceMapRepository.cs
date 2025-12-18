using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Attendance
{
    public interface IEmployeeDeviceMapRepository
    {
        Task<EmployeeDeviceMap?> GetMappingAsync(int deviceUserId, string sn);
        Task<int> CreateMappingAsync(EmployeeDeviceMap map);
    }
}
