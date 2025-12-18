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
    public class AttendanceRepositoryMachine :IAttendanceRepositoryMachine
    {

        private readonly IDbConnection _db;

        public AttendanceRepositoryMachine(IDbConnection db)
        {
            _db = db;
        }

        public async Task SaveAsync(AttendanceLog log)
        {
            string query = @"INSERT INTO AttendanceLogs 
                        (UserId, PunchTime, Mode, State, DeviceSN) 
                        VALUES (@UserId, @PunchTime, @Mode, @State, @DeviceSN)";
            await _db.ExecuteAsync(query, log);
        }
        public async Task<int?> GetEmployeeIdByDeviceUserIdAsync(string deviceUserId, string deviceSN)
        {
            string sql = @"SELECT EmployeeId 
                   FROM EmployeeDeviceMap 
                   WHERE DeviceUserId = @deviceUserId AND DeviceSN = @deviceSN";

            return await _db.ExecuteScalarAsync<int?>(sql, new { deviceUserId, deviceSN });
        }
        public async Task<IEnumerable<AttendanceLog>> GetAllAsync()
        {
            return await _db.QueryAsync<AttendanceLog>("SELECT * FROM AttendanceLogs ORDER BY Id DESC");
        }
    }
}
