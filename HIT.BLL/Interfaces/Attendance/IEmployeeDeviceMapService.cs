using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Attendance
{
    public interface IEmployeeDeviceMapService
    {
        Task<EmployeeDeviceMap?> GetMapping(int deviceUserId, string sn);
    }
}
