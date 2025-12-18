using HIT.BLL.Interfaces.Attendance;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Attendance
{

    public class EmployeeDeviceMapService : IEmployeeDeviceMapService
    {
        private readonly IEmployeeDeviceMapRepository _repo;

        public EmployeeDeviceMapService(IEmployeeDeviceMapRepository repo)
        {
            _repo = repo;
        }

        public Task<EmployeeDeviceMap?> GetMapping(int deviceUserId, string sn)
        {
            return _repo.GetMappingAsync(deviceUserId, sn);
        }
    }
}
