using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.AttendanceCalculation
{
    public class LeaveAdjustmentRepository : BaseRepository, ILeaveAdjustmentRepository
    {
        public async Task<IEnumerable<LeaveAdjustment>> GetAllLeaveAdjustmentAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
            SELECT 
                LeaveAdjustmentId,
                LeaveTypeId,
                HoursAdjusted,
                LeavePolicyId,
                Remarks
            FROM LeaveAdjustments
            WHERE CompanyId = @CompanyId
        ";

                var result = await connection.QueryAsync<LeaveAdjustment>(sql, new { CompanyId = companyId });
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllLeaveAdjustmentAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<LeaveAdjustment?> GetLeaveAdjustmentByIdAsync(int adjustmentId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                string sql = @"
            SELECT 
                LeaveAdjustmentId,
                LeaveTypeId,
                HoursAdjusted,
                LeavePolicyId,
                Remarks
            FROM LeaveAdjustments
            WHERE LeaveAdjustmentId = @AdjustmentId
              AND CompanyId = @CompanyId
        ";

                var result = await connection.QueryFirstOrDefaultAsync<LeaveAdjustment>(
                    sql,
                    new { AdjustmentId = adjustmentId, CompanyId = companyId }
                );

                return result; // will be null if not found
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetLeaveAdjustmentByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<int> CreateLeaveAdjustmentAsync(LeaveAdjustment leaveAdjustment)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@LeaveTypeId", leaveAdjustment.LeaveTypeId);
                parameters.Add("@HoursAdjusted", leaveAdjustment.HoursAdjusted);
                parameters.Add("@LeavePolicyId", leaveAdjustment.LeavePolicyId);
                parameters.Add("@Remarks", leaveAdjustment.Remarks);
                parameters.Add("@CompanyId", leaveAdjustment.CompanyId); // make sure this exists in model

                string sql = @"
            INSERT INTO LeaveAdjustments
            (
                LeaveTypeId,
                HoursAdjusted,
                LeavePolicyId,
                Remarks,
                CompanyId
            )
            VALUES
            (
                @LeaveTypeId,
                @HoursAdjusted,
                @LeavePolicyId,
                @Remarks,
                @CompanyId
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);
        ";

                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateLeaveAdjustmentAsync] ERROR: {ex.Message}");
                throw;
            }
        }
    }
}
