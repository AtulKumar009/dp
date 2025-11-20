using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.PunchEvent;
using HIT.DAL.Models.PunchEvent;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.PunchEvent
{
    public class PunchEventRepository : BaseRepository, IPunchEventRepository
    {
        public async Task<int> CreatePunchEventAsync(PunchEventMaster model)
        {
            try
            {
                using var _connection = DbContextHelper.GetConnection();
                var sql = @"
                    INSERT INTO PunchEvent (
                        CompanyId, EmployeeId, PunchType, Source, DeviceId, DeviceModel,
                        PunchTime, Latitude, Longitude, DeviceIP, BiometricType,
                        BiometricHash, BiometricVerified, FaceMatchScore, IsWFH,
                        WFHApprovalId, GeoValid, IpValid, ValidationReason, IsManual,
                        ManualApproved, CreatedBy, CreatedAt, ExtraJson
                    ) VALUES (
                        @CompanyId, @EmployeeId, @PunchType, @Source, @DeviceId, @DeviceModel,
                        @PunchTime, @Latitude, @Longitude, @DeviceIP, @BiometricType,
                        @BiometricHash, @BiometricVerified, @FaceMatchScore, @IsWFH,
                        @WFHApprovalId, @GeoValid, @IpValid, @ValidationReason, @IsManual,
                        @ManualApproved, @CreatedBy, SYSUTCDATETIME(), @ExtraJson
                    );
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await _connection.QuerySingleAsync<int>(sql, model);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreatePunchEventAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<PunchEventMaster?> GetPunchEventByIdAsync(int companyId, int punchEventId)
        {
            try
            {
                using var _connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM PunchEvent WHERE PunchEventId = @PunchEventId AND CompanyId = @CompanyId";
                return await _connection.QueryFirstOrDefaultAsync<PunchEventMaster>(sql, new { PunchEventId = punchEventId, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetPunchEventByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<PunchEventMaster>> GetPunchEventsByEmployeeAndDateAsync(int companyId, int employeeId, DateTime punchDate)
        {
            try
            {
                using var _connection = DbContextHelper.GetConnection();
                var sql = @"
                    SELECT *
                    FROM PunchEvent
                    WHERE CompanyId = @CompanyId
                      AND EmployeeId = @EmployeeId
                      AND CAST(PunchTime AS DATE) = @PunchDate
                    ORDER BY PunchTime";

                return await _connection.QueryAsync<PunchEventMaster>(sql, new { CompanyId = companyId, EmployeeId = employeeId, PunchDate = punchDate.Date });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetPunchEventsByEmployeeAndDateAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<PunchEventMaster>> GetPunchEventsByCompanyAsync(int companyId)
        {
            try
            {
                using var _connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM PunchEvent WHERE CompanyId = @CompanyId ORDER BY PunchTime DESC";
                return await _connection.QueryAsync<PunchEventMaster>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetPunchEventsByCompanyAsync failed: " + ex.Message);
                throw;
            }
        }
    }
}
