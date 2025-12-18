using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Attendance
{
    public class EmployeeDeviceMap
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int DeviceUserId { get; set; }
        public string DeviceSN { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    
}
