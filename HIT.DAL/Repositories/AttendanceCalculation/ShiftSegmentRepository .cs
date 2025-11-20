using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.AttendanceCalculation
{
    public class ShiftSegmentRepository : BaseRepository, IShiftSegmentRepository
    {
        public async Task<ShiftSegment> GetShiftSegmentByIdAsync(int segmentId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string str = @"
                    SELECT * FROM ShiftSegment WHERE SegmentId =@SegmentId AND CompanyId = @CompanyId
                ";
                return await connection.QueryFirstOrDefaultAsync<ShiftSegment>(str, new { SegmentId = segmentId, CompanyId = companyId });


            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetShiftSegmentByIdAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<ShiftSegment> GetAllShiftSegmentAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string str = @"
                    SELECT * FROM ShiftSegment WHERE  CompanyId = @CompanyId
                ";
                return await connection.QueryFirstOrDefaultAsync<ShiftSegment>(str, new { CompanyId = companyId });


            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllShiftSegmentAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<int> CreateShiftSegmentAsync(ShiftSegment shiftSegment)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@AttendanceRecordId", shiftSegment.AttendanceRecordId);
                parameters.Add("@ShiftId", shiftSegment.ShiftId);
                parameters.Add("@ShiftStart", shiftSegment.ShiftStart);
                parameters.Add("@ShiftEnd", shiftSegment.ShiftEnd);
                parameters.Add("@CoreStart", shiftSegment.CoreStart);
                parameters.Add("@CoreEnd", shiftSegment.CoreEnd);
                parameters.Add("@LateMinutes", shiftSegment.LateMinutes);
                parameters.Add("@EarlyLeaveMinutes", shiftSegment.EarlyLeaveMinutes);
                parameters.Add("@OTMinutes", shiftSegment.OTMinutes);
                parameters.Add("@CoreHoursViolated", shiftSegment.CoreHoursViolated);
                parameters.Add("@CompanyId", shiftSegment.CompanyId);


                var query = @"
            INSERT INTO ShiftSegment
            (
                AttendanceRecordId, ShiftId, ShiftStart, ShiftEnd, CoreStart, CoreEnd,
                LateMinutes, EarlyLeaveMinutes, OTMinutes, CoreHoursViolated, CompanyId
            )
            VALUES
            (
                @AttendanceRecordId, @ShiftId, @ShiftStart, @ShiftEnd, @CoreStart, @CoreEnd,
                @LateMinutes, @EarlyLeaveMinutes, @OTMinutes, @CoreHoursViolated, @CompanyId
            );
            SELECT CAST(SCOPE_IDENTITY() as int);
        ";

                var newId = await connection.ExecuteScalarAsync<int>(query, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateShiftSegmentAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<List<ShiftSegment>> GetShiftSegmentsByAttendanceIdAsync(int AttendanceRecordId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                string str = @"
                SELECT * 
                FROM ShiftSegment
                WHERE AttendanceRecordId = @AttendanceRecordId
                  AND CompanyId = @CompanyId
            ";
                return (await connection.QueryAsync<ShiftSegment>(str, new { AttendanceRecordId = AttendanceRecordId, CompanyId = companyId })).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetShiftSegmentsByAttendanceIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<OTCalculation>> GetAllOTCalculationsByCompanyAsync(int companyId)
        {
            using var conn =DbContextHelper.GetConnection();
            var sql = @"SELECT * FROM OTCalculation WHERE CompanyId = @CompanyId";
            var result = await conn.QueryAsync<OTCalculation>(sql, new { CompanyId = companyId });
            return result;
        }
    }
}