using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.ShiftModles;
using HIT.DAL.Models.ShiftRelations;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    public class ShiftRepository : IShiftRepository
    {
        private readonly IDbConnection _db;
        private readonly ILogger<ShiftRepository> _logger;

        public ShiftRepository(IDbConnection db, ILogger<ShiftRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<int> CreateShiftAsync(Shift shift, List<int> departmentIds)
        {
            try
            {
                var sql = @"
INSERT INTO Shifts 
    (ShiftName, ShiftStart, ShiftEnd, IsShiftMarginEnabled, MarginBeforeShift, MarginAfterShift, 
     IsCoreHoursEnabled, CoreStart, CoreEnd, IsWeekendBasedOnLocation, HasShiftAllowance, ShiftAllowanceAmount, CreatedAt, CreatedBy, CompanyId)
VALUES 
    (@ShiftName, @ShiftStart, @ShiftEnd, @IsShiftMarginEnabled, @MarginBeforeShift, @MarginAfterShift, 
     @IsCoreHoursEnabled, @CoreStart, @CoreEnd, @IsWeekendBasedOnLocation, @HasShiftAllowance, @ShiftAllowanceAmount, @CreatedAt, @CreatedBy, @CompanyId);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var shiftId = await _db.ExecuteScalarAsync<int>(sql, shift);

                if (departmentIds != null && departmentIds.Any())
                {
                    foreach (var deptId in departmentIds)
                    {
                        await _db.ExecuteAsync(
                            "INSERT INTO DepartmentShifts(DepartmentId, ShiftId, CompanyId) VALUES (@DepartmentId, @ShiftId, @CompanyId)",
                            new { DepartmentId = deptId, ShiftId = shiftId, CompanyId = shift.CompanyId });
                    }
                }

                return shiftId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating shift");
                throw;
            }
        }

        public async Task<bool> UpdateShiftAsync(int id, Shift shift, List<int> departmentIds)
        {
            try
            {
                var sql = @"
UPDATE Shifts SET
    ShiftName = @ShiftName,
    ShiftStart = @ShiftStart,
    ShiftEnd = @ShiftEnd,
    IsShiftMarginEnabled = @IsShiftMarginEnabled,
    MarginBeforeShift = @MarginBeforeShift,
    MarginAfterShift = @MarginAfterShift,
    IsCoreHoursEnabled = @IsCoreHoursEnabled,
    CoreStart = @CoreStart,
    CoreEnd = @CoreEnd,
    IsWeekendBasedOnLocation = @IsWeekendBasedOnLocation,
    HasShiftAllowance = @HasShiftAllowance,
    ShiftAllowanceAmount = @ShiftAllowanceAmount,
    UpdatedAt = GETUTCDATE()
WHERE Id = @Id";

                var rows = await _db.ExecuteAsync(sql, new
                {
                    shift.ShiftName,
                    shift.ShiftStart,
                    shift.ShiftEnd,
                    shift.IsShiftMarginEnabled,
                    shift.MarginBeforeShift,
                    shift.MarginAfterShift,
                    shift.IsCoreHoursEnabled,
                    shift.CoreStart,
                    shift.CoreEnd,
                    shift.IsWeekendBasedOnLocation,
                    shift.HasShiftAllowance,
                    shift.ShiftAllowanceAmount,
                    Id = id
                });

                // Reset departments
                await _db.ExecuteAsync("DELETE FROM DepartmentShifts WHERE ShiftId = @Id", new { Id = id });

                if (departmentIds != null && departmentIds.Any())
                {
                    foreach (var deptId in departmentIds)
                    {
                        await _db.ExecuteAsync(
                            "INSERT INTO DepartmentShifts(DepartmentId, ShiftId, CompanyId) VALUES (@DepartmentId, @ShiftId, @CompanyId)",
                            new { DepartmentId = deptId, ShiftId = id, CompanyId = shift.CompanyId });
                    }
                }

                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating shift Id={ShiftId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteShiftAsync(int id)
        {
            try
            {
                await _db.ExecuteAsync("DELETE FROM DepartmentShifts WHERE ShiftId = @Id", new { Id = id });
                var rows = await _db.ExecuteAsync("DELETE FROM Shifts WHERE Id = @Id", new { Id = id });
                return rows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting shift Id={ShiftId}", id);
                throw;
            }
        }

        public async Task<Shift?> GetShiftByIdAsync(int id, int companyId)
        {
            try
            {
                var shift = await _db.QueryFirstOrDefaultAsync<Shift>(
                    "SELECT * FROM Shifts WHERE Id = @Id AND CompanyId = @CompanyId",
                    new { Id = id, CompanyId = companyId });

                if (shift != null)
                {
                    var deptIds = await _db.QueryAsync<int>(
                        "SELECT DepartmentId FROM DepartmentShifts WHERE ShiftId = @Id AND CompanyId = @CompanyId",
                        new { Id = id, CompanyId = companyId });

                    shift.DepartmentShifts = deptIds.Select(d => new DepartmentShift
                    {
                        DepartmentId = d,
                        ShiftId = id,
                        CompanyId = companyId
                    }).ToList();
                }

                return shift;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching shift Id={ShiftId}", id);
                throw;
            }
        }
        public async Task<Shift?> GetShiftByEmployeeIdAndDateAsync(int employeeId, int companyId, DateTime date)
        {
            try
            {
                var shiftMapping = await _db.QueryFirstOrDefaultAsync<EmployeeShiftMapping>(
                    @"SELECT TOP 1 * FROM EmployeeShiftMapping
              WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId
                AND EffectiveFrom <= @Date
                AND (EffectiveTo IS NULL OR EffectiveTo >= @Date)
              ORDER BY EffectiveFrom DESC",
                    new { EmployeeId = employeeId, CompanyId = companyId, Date = date });

                if (shiftMapping == null)
                    return null;

                return await GetShiftByIdAsync(shiftMapping.ShiftId, companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching shift for EmployeeId={employeeId} on {date:yyyy-MM-dd}");
                throw;
            }
        }

        public async Task<Shift?> GetShiftByEmployeeIdAsync(int employeeId, int companyId)
        {
            try
            {
                var currentDate = DateTime.UtcNow.Date;

                var shiftMapping = await _db.QueryFirstOrDefaultAsync<EmployeeShiftMapping>(
                    @"SELECT TOP 1 * FROM EmployeeShiftMapping
                      WHERE EmployeeId = @EmployeeId AND CompanyId = @CompanyId
                        AND EffectiveFrom <= @CurrentDate
                        AND (EffectiveTo IS NULL OR EffectiveTo >= @CurrentDate)
                      ORDER BY EffectiveFrom DESC",
                    new { EmployeeId = employeeId, CompanyId = companyId, CurrentDate = currentDate });

                if (shiftMapping == null)
                    return null;

                return await GetShiftByIdAsync(shiftMapping.ShiftId, companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching shift for EmployeeId={EmployeeId}", employeeId);
                throw;
            }
        }

        public async Task<List<Shift>> GetAllShiftAsync(int companyId)
        {
            try
            {
                var shifts = (await _db.QueryAsync<Shift>(
                    "SELECT * FROM Shifts WHERE CompanyId = @CompanyId",
                    new { CompanyId = companyId })).ToList();

                foreach (var shift in shifts)
                {
                    var deptIds = await _db.QueryAsync<int>(
                        "SELECT DepartmentId FROM DepartmentShifts WHERE ShiftId = @Id AND CompanyId = @CompanyId",
                        new { Id = shift.Id, CompanyId = companyId });

                    shift.DepartmentShifts = deptIds.Select(d => new DepartmentShift
                    {
                        DepartmentId = d,
                        ShiftId = shift.Id,
                        CompanyId = companyId
                    }).ToList();
                }

                return shifts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all shifts for CompanyId={CompanyId}", companyId);
                throw;
            }
        }

        public async Task<int[]> BulkInsertShiftAsync(List<Shift> shifts)
        {
            try
            {
                var ids = new List<int>();
                foreach (var shift in shifts)
                {
                    var id = await CreateShiftAsync(shift, new List<int>());
                    ids.Add(id);
                }
                return ids.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk inserting shifts");
                throw;
            }
        }
    }
}
