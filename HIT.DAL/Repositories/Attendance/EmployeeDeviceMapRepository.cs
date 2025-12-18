using Dapper;
using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Attendance
{
    public class EmployeeDeviceMapRepository : IEmployeeDeviceMapRepository
    {
        private readonly IDbConnection _db;

        public EmployeeDeviceMapRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<EmployeeDeviceMap?> GetMappingAsync(int deviceUserId, string sn)
        {
            string sql = @"SELECT * FROM EmployeeDeviceMap
                       WHERE DeviceUserId = @DeviceUserId AND DeviceSN = @SN";

            return await _db.QueryFirstOrDefaultAsync<EmployeeDeviceMap>(sql,
                new { DeviceUserId = deviceUserId, SN = sn });
        }

        public async Task<int> CreateMappingAsync(EmployeeDeviceMap map)
        {
            string sql = @"INSERT INTO EmployeeDeviceMap 
                       (EmployeeId, DeviceUserId, DeviceSN)
                       VALUES (@EmployeeId, @DeviceUserId, @DeviceSN);
                       SELECT SCOPE_IDENTITY();";

            return await _db.ExecuteScalarAsync<int>(sql, map);
        }
    }

}