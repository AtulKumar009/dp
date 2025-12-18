using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Models;
using HIT.DAL.Models.Policy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Threading.Tasks;


namespace HIT.DAL.Repositories.Policy
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly string _connectionString;

        public LeaveTypeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<LeaveTypeMaster?> GetByNameAsync(string leaveName, int companyId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var normalizedName = leaveName?.Trim();
                    if (string.IsNullOrEmpty(normalizedName))
                        return null;

                    return await connection.QueryFirstOrDefaultAsync<LeaveTypeMaster>(
                        @"SELECT * FROM LeaveTypeMaster 
                  WHERE LeaveName = @LeaveName AND CompanyId = @CompanyId",
                        new { LeaveName = normalizedName, CompanyId = companyId });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in GetByNameAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<LeaveTypeMaster?> SaveOrUpdateAndFetchAsync(LeaveTypeMaster model)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    if (model.LeaveName == null)
                        throw new ArgumentNullException(nameof(model.LeaveName), "Leave Name cannot be null");

                    // ✅ Check if Leave Name already exists for the same company
                    var leaveNameExist = await connection.QueryFirstOrDefaultAsync<int>(
                        @"SELECT COUNT(1) 
                  FROM LeaveTypeMaster 
                  WHERE LeaveName = @LeaveName AND CompanyId = @CompanyId",
                        new { model.LeaveName, model.CompanyId });

                    if (leaveNameExist > 0)
                        throw new InvalidOperationException("Leave Name already exists for this company");

                    // ✅ Insert and fetch new ID
                    var sql = @"
                INSERT INTO LeaveTypeMaster
                (
                    LeaveName, LeaveCode, IsPaid, IsCarryForwardAllowed, MaxCarryForwardLimit,
                    MaxLeavesPerYear, MinServiceMonthsRequired, AllowDuringNoticePeriod,
                    AllowOnHolidays, AllowOnWeekends, AllowHalfDay, GenderSpecific,
                    ApplicableGender, IsRoleRestricted, CreatedBy, CompanyId, CreatedOn, IsActive
                )
                VALUES
                (
                    @LeaveName, @LeaveCode, @IsPaid, @IsCarryForwardAllowed, @MaxCarryForwardLimit,
                    @MaxLeavesPerYear, @MinServiceMonthsRequired, @AllowDuringNoticePeriod,
                    @AllowOnHolidays, @AllowOnWeekends, @AllowHalfDay, @GenderSpecific,
                    @ApplicableGender, @IsRoleRestricted, @CreatedBy, @CompanyId, GETDATE(), 1
                );
                SELECT CAST(SCOPE_IDENTITY() as int);";

                    var newId = await connection.ExecuteScalarAsync<int>(sql, model);

                    if (newId <= 0) return null;

                    // ✅ Fetch the newly inserted record
                    return await connection.QueryFirstOrDefaultAsync<LeaveTypeMaster>(
                        "SELECT * FROM LeaveTypeMaster WHERE LeaveTypeId = @LeaveTypeId",
                        new { LeaveTypeId = newId });
                }
            }
            catch (InvalidOperationException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception: {sqlEx.Message}");
                throw new Exception("A database error occurred while saving the leave type.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }
        public async Task<LeaveTypeMaster?> UpdateLeaveTypeAsync(LeaveTypeMaster model)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var sql = @"
                UPDATE LeaveTypeMaster
                SET 
                    LeaveName = @LeaveName,
                    LeaveCode = @LeaveCode,
                    IsPaid = @IsPaid,
                    IsCarryForwardAllowed = @IsCarryForwardAllowed,
                    MaxCarryForwardLimit = @MaxCarryForwardLimit,
                    MaxLeavesPerYear = @MaxLeavesPerYear,
                    MinServiceMonthsRequired = @MinServiceMonthsRequired,
                    AllowDuringNoticePeriod = @AllowDuringNoticePeriod,
                    AllowOnHolidays = @AllowOnHolidays,
                    AllowOnWeekends = @AllowOnWeekends,
                    AllowHalfDay = @AllowHalfDay,
                    GenderSpecific = @GenderSpecific,
                    ApplicableGender = @ApplicableGender,
                    IsRoleRestricted = @IsRoleRestricted,
                    IsActive = @IsActive,
                    UpdatedBy = @UpdatedBy,
                    UpdatedOn = GETDATE()
                WHERE LeaveTypeId = @LeaveTypeId 
                  AND CompanyId = @CompanyId; -- tenant safety check";

                    var rows = await connection.ExecuteAsync(sql, new
                    {
                        model.LeaveTypeId,
                        model.LeaveName,
                        model.LeaveCode,
                        model.IsPaid,
                        model.IsCarryForwardAllowed,
                        model.MaxCarryForwardLimit,
                        model.MaxLeavesPerYear,
                        model.MinServiceMonthsRequired,
                        model.AllowDuringNoticePeriod,
                        model.AllowOnHolidays,
                        model.AllowOnWeekends,
                        model.AllowHalfDay,
                        model.GenderSpecific,
                        model.ApplicableGender,
                        model.IsRoleRestricted,
                        model.IsActive,
                        model.UpdatedBy,
                        model.CompanyId // 👈 used only for WHERE, not updating
                    });

                    if (rows == 0)
                        throw new Exception("Update failed. Either record not found or company mismatch.");

                    // Return updated record
                    return await connection.QueryFirstOrDefaultAsync<LeaveTypeMaster>(
                        "SELECT * FROM LeaveTypeMaster WHERE LeaveTypeId = @LeaveTypeId AND CompanyId = @CompanyId",
                        new { model.LeaveTypeId, model.CompanyId });
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception: {sqlEx.Message}");
                throw new Exception("A database error occurred while updating the leave type.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw new Exception("An error occurred while updating the leave type.");
            }
        }

        public async Task<LeaveTypeMaster?> GetLeaveTypeByIdAsync(int leaveTypeId, int companyId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var sql = @"
                SELECT *
                FROM LeaveTypeMaster
                WHERE LeaveTypeId = @LeaveTypeId
                  AND CompanyId = @CompanyId";

                    var result = await connection.QueryFirstOrDefaultAsync<LeaveTypeMaster>(
                        sql,
                        new { LeaveTypeId = leaveTypeId, CompanyId = companyId }
                    );

                    return result;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception: {sqlEx.Message}");
                throw new Exception("A database error occurred while fetching the leave type.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw new Exception("An error occurred while fetching the leave type.");
            }
        }

        public async Task<IEnumerable<LeaveTypeMaster>> GetAllAsync(int companyId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string query = @"
                SELECT *
                FROM LeaveTypeMaster
                WHERE CompanyId = @CompanyId";

                    var result = await connection.QueryAsync<LeaveTypeMaster>(
                        query,
                        new { CompanyId = companyId }
                    );

                    return result;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception: {sqlEx.Message}");
                throw new Exception("Database error while retrieving leave types.", sqlEx);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw new Exception("An unexpected error occurred while retrieving leave types.", ex);
            }
        }

        public async Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int companyId)
        {
            if (leaveTypeId <= 0)
                throw new ArgumentException("LeaveTypeId must be valid.", nameof(leaveTypeId));

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                DELETE FROM LeaveTypeMaster
                WHERE LeaveTypeId = @LeaveTypeId AND CompanyId = @CompanyId";

                    var affectedRows = await connection.ExecuteAsync(query, new { LeaveTypeId = leaveTypeId, CompanyId = companyId });
                    return affectedRows > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in DeleteLeaveTypeAsync: {sqlEx.Message}");
                throw new Exception("A database error occurred while deleting the leave type.", sqlEx);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in DeleteLeaveTypeAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<LeaveTypeMaster>> GetActiveLeaveTypesAsync(int companyId)
        {
            if (companyId <= 0)
                throw new ArgumentException("Invalid company ID.", nameof(companyId));

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                SELECT *
                FROM LeaveTypeMaster
                WHERE IsActive = 1 AND CompanyId = @CompanyId
                ORDER BY LeaveName";

                    var result = await connection.QueryAsync<LeaveTypeMaster>(query, new { CompanyId = companyId });
                    return result.ToList();
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in GetActiveLeaveTypesAsync: {sqlEx.Message}");
                throw new Exception("Database error while fetching active leave types.", sqlEx);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in GetActiveLeaveTypesAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<bool> MapLeaveTypeToRoleAsync(int leaveTypeId, int roleId, int companyId)
        {
            if (leaveTypeId <= 0 || roleId <= 0)
                throw new ArgumentException("Invalid LeaveTypeId or RoleId.");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                INSERT INTO LeaveTypeRoleMapping (LeaveTypeId, RoleId, CompanyId)
                VALUES (@LeaveTypeId, @RoleId, @CompanyId);";

                    var affectedRows = await connection.ExecuteAsync(query, new
                    {
                        LeaveTypeId = leaveTypeId,
                        RoleId = roleId,
                        CompanyId = companyId
                    });

                    return affectedRows > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in MapLeaveTypeToRoleAsync: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in MapLeaveTypeToRoleAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateLeaveTypeRoleMappingAsync(int mappingId, int leaveTypeId, int roleId, int companyId)
        {
            if (mappingId <= 0 || leaveTypeId <= 0 || roleId <= 0)
                throw new ArgumentException("Invalid mappingId, leaveTypeId, or roleId.");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                UPDATE LeaveTypeRoleMapping
                SET LeaveTypeId = @LeaveTypeId,
                    RoleId = @RoleId
                WHERE MappingId = @MappingId
                  AND CompanyId = @CompanyId;";

                    var affectedRows = await connection.ExecuteAsync(query, new
                    {
                        MappingId = mappingId,
                        LeaveTypeId = leaveTypeId,
                        RoleId = roleId,
                        CompanyId = companyId
                    });

                    return affectedRows > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in UpdateLeaveTypeRoleMappingAsync: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in UpdateLeaveTypeRoleMappingAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteLeaveTypeRoleMappingAsync(int mappingId, int companyId)
        {
            if (mappingId <= 0)
                throw new ArgumentException("Invalid MappingId.");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                DELETE FROM LeaveTypeRoleMapping
                WHERE MappingId = @MappingId
                  AND CompanyId = @CompanyId;";

                    var affectedRows = await connection.ExecuteAsync(query, new
                    {
                        MappingId = mappingId,
                        CompanyId = companyId
                    });

                    return affectedRows > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in DeleteLeaveTypeRoleMappingAsync: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in DeleteLeaveTypeRoleMappingAsync: {ex.Message}");
                return false;
            }
        }
        public async Task<IEnumerable<LeaveTypeRoleMapping>> GetAllLeaveTypeRoleMappingsAsync(int companyId)
        {
            if (companyId <= 0)
                throw new ArgumentException("Invalid CompanyId.");

            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = @"
            SELECT MappingId, LeaveTypeId, RoleId, CompanyId
            FROM LeaveTypeRoleMapping
            WHERE CompanyId = @CompanyId
        ";

                var result = await connection.QueryAsync<LeaveTypeRoleMapping>(sql, new { CompanyId = companyId });
                return result;
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL ERROR] {sqlEx.Message}");
                return Enumerable.Empty<LeaveTypeRoleMapping>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DAL ERROR] {ex.Message}");
                return Enumerable.Empty<LeaveTypeRoleMapping>();
            }
        }
        public async Task<LeaveTypeRoleMapping> GetLeaveTypeRoleMappingByIdAsync(int mappingId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var sql = "SELECT MappingId, LeaveTypeId, RoleId FROM LeaveTypeRoleMapping WHERE MappingId = @MappingId";
                    var result = await connection.QueryFirstOrDefaultAsync<LeaveTypeRoleMapping>(sql, new { MappingId = mappingId });
                    return result;
                }
                catch
                {
                    return null;
                }
            }
        }
        public async Task<IEnumerable<LeaveTypeRoleMappingViewModel>> GetLeaveTypesByRoleIdAsync(int roleId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var query = @"
    SELECT 
        ltrm.MappingId,
        ltrm.LeaveTypeId,
        ltm.LeaveName AS LeaveTypeName, 
        ltrm.RoleId,
        rl.RoleName
    FROM LeaveTypeRoleMapping ltrm
    INNER JOIN LeaveTypeMaster ltm ON ltrm.LeaveTypeId = ltm.LeaveTypeId
    INNER JOIN RoleList rl ON ltrm.RoleId = rl.RoleID
    WHERE ltrm.RoleId = @RoleId";

                    var result = await connection.QueryAsync<LeaveTypeRoleMappingViewModel>(query, new { RoleId = roleId });

                    Console.WriteLine($"[Repository] Query executed for RoleId: {roleId}. Records fetched: {result.Count()}");
                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Repository] Exception occurred: {ex.Message}");
                    return Enumerable.Empty<LeaveTypeRoleMappingViewModel>();
                }
            }
        }

        public async Task<bool> MapLeaveTypeToLocationAsync(int leaveTypeId, int locationId, int companyId)
        {
            if (leaveTypeId <= 0 || locationId <= 0)
                throw new ArgumentException("Invalid LeaveTypeId or LocationId.");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                IF NOT EXISTS (
                    SELECT 1 FROM LeaveTypeLocationMapping
                    WHERE LeaveTypeId = @LeaveTypeId
                      AND LocationId = @LocationId
                      AND CompanyId = @CompanyId
                )
                BEGIN
                    INSERT INTO LeaveTypeLocationMapping (LeaveTypeId, LocationId, CompanyId)
                    VALUES (@LeaveTypeId, @LocationId, @CompanyId);
                    SELECT 1;
                END
                ELSE
                BEGIN
                    SELECT 0;
                END";

                    var result = await connection.ExecuteScalarAsync<int>(query, new
                    {
                        LeaveTypeId = leaveTypeId,
                        LocationId = locationId,
                        CompanyId = companyId
                    });

                    return result > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in MapLeaveTypeToLocationAsync: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in MapLeaveTypeToLocationAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateLeaveTypeLocationMappingAsync(int mappingId, int leaveTypeId, int locationId, int companyId)
        {
            if (mappingId <= 0 || leaveTypeId <= 0 || locationId <= 0)
                throw new ArgumentException("Invalid input parameters.");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"
                UPDATE LeaveTypeLocationMapping
                SET LeaveTypeId = @LeaveTypeId,
                    LocationId = @LocationId
                WHERE MappingId = @MappingId
                  AND CompanyId = @CompanyId;

                SELECT CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS RowsAffected;
            ";

                    var result = await connection.ExecuteScalarAsync<int>(query, new
                    {
                        MappingId = mappingId,
                        LeaveTypeId = leaveTypeId,
                        LocationId = locationId,
                        CompanyId = companyId
                    });

                    return result > 0;
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in UpdateLeaveTypeLocationMappingAsync: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in UpdateLeaveTypeLocationMappingAsync: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> DeleteLeaveTypeLocationMappingAsync(int mappingId, int companyId)
        {
            if (mappingId <= 0)
                throw new ArgumentException("Invalid Mapping ID.");

            try
            {
                using var connection = new SqlConnection(_connectionString);
                var query = @"
            DELETE FROM LeaveTypeLocationMapping
            WHERE MappingId = @MappingId
              AND CompanyId = @CompanyId;

            SELECT CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END;
        ";

                var result = await connection.ExecuteScalarAsync<int>(query, new
                {
                    MappingId = mappingId,
                    CompanyId = companyId
                });

                return result == 1;
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Exception in DeleteLeaveTypeLocationMappingAsync: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in DeleteLeaveTypeLocationMappingAsync: {ex.Message}");
                return false;
            }
        }
        public async Task<IEnumerable<getLeaveTypeLocationMapping>> GetAllMappingsAsync(int companyId)
        {
            var mappings = new List<getLeaveTypeLocationMapping>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
          SELECT 
    LLM.MappingId,
    LLM.LeaveTypeId,
    LTM.LeaveName,
    LLM.LocationId,
    WL.Name AS WorkLocationName,
    LLM.CompanyId     -- ✅ include this
FROM LeaveTypeLocationMapping LLM
INNER JOIN LeaveTypeMaster LTM 
    ON LLM.LeaveTypeId = LTM.LeaveTypeId AND LTM.CompanyId = @CompanyId
INNER JOIN WorkLocations WL 
    ON LLM.LocationId = WL.Id AND WL.CompanyId = @CompanyId
WHERE LLM.CompanyId = @CompanyId;
        ";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CompanyId", companyId);

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var mapping = new getLeaveTypeLocationMapping
                    {
                        MappingId = reader.GetInt32(reader.GetOrdinal("MappingId")),
                        LeaveTypeId = reader.GetInt32(reader.GetOrdinal("LeaveTypeId")),
                        LeaveName = reader.GetString(reader.GetOrdinal("LeaveName")),
                        LocationId = reader.GetInt32(reader.GetOrdinal("LocationId")),
                        WorkLocationName = reader.GetString(reader.GetOrdinal("WorkLocationName")),
                        CompanyId = reader.GetInt32(reader.GetOrdinal("CompanyId"))
                    };

                    mappings.Add(mapping);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to fetch leave type-location mappings: {ex.Message}");
                throw;
            }

            return mappings;
        }


        public async Task<getLeaveTypeLocationMapping?> GetMappingByIdAsync(int mappingId)
        {
            try
            {
                Console.WriteLine($"[DEBUG] Entered GetMappingByIdAsync with MappingId = {mappingId}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Entered GetMappingByIdAsync with MappingId = {mappingId}");
                string query = @"
    SELECT 
        LLM.MappingId,
        LLM.LeaveTypeId,
        LTM.LeaveName,
        LLM.LocationId,
        WL.Name AS WorkLocationName,
        LLM.CompanyId
    FROM LeaveTypeLocationMapping LLM
    INNER JOIN LeaveTypeMaster LTM ON LLM.LeaveTypeId = LTM.LeaveTypeId
    LEFT JOIN WorkLocations WL ON LLM.LocationId = WL.Id
    WHERE LLM.MappingId = @MappingId;";

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var result = await connection.QueryFirstOrDefaultAsync<getLeaveTypeLocationMapping>(
                        query,
                        new { MappingId = mappingId }
                    );

                    if (result != null)
                    {
                        Console.WriteLine("===== DEBUG: Mapping Record Fetched =====");
                        Console.WriteLine($"MappingId: {result.MappingId}");
                        Console.WriteLine($"LeaveTypeId: {result.LeaveTypeId}");
                        Console.WriteLine($"LeaveName: {result.LeaveName}");
                        Console.WriteLine($"LocationId: {result.LocationId}");
                        Console.WriteLine($"WorkLocationName: '{result.WorkLocationName ?? "NULL"}'");
                        Console.WriteLine("===== END DEBUG =====");

                        System.Diagnostics.Debug.WriteLine("===== DEBUG: Mapping Record Fetched =====");
                        System.Diagnostics.Debug.WriteLine($"MappingId: {result.MappingId}");
                        System.Diagnostics.Debug.WriteLine($"LeaveTypeId: {result.LeaveTypeId}");
                        System.Diagnostics.Debug.WriteLine($"LeaveName: {result.LeaveName}");
                        System.Diagnostics.Debug.WriteLine($"LocationId: {result.LocationId}");
                        System.Diagnostics.Debug.WriteLine($"WorkLocationName: '{result.WorkLocationName ?? "NULL"}'");
                        System.Diagnostics.Debug.WriteLine("===== END DEBUG =====");
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ No mapping found with MappingId = {mappingId}");
                        System.Diagnostics.Debug.WriteLine($"⚠️ No mapping found with MappingId = {mappingId}");
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔥 ERROR in GetMappingByIdAsync for MappingId = {mappingId}");
                Console.WriteLine(ex.ToString());

                System.Diagnostics.Debug.WriteLine($"🔥 ERROR in GetMappingByIdAsync for MappingId = {mappingId}");
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                throw new Exception($"[DAL] Error getting mapping by ID {mappingId}", ex);
            }
        }

        public async Task<IEnumerable<getLeaveTypeLocationMapping>> GetLeaveTypesByLocationIdAsync(int locationId)
        {
            try
            {
                Console.WriteLine($"[DEBUG] Fetching mappings for LocationId = {locationId}");

                string query = @"
           SELECT 
    LLM.MappingId,
    LLM.LeaveTypeId,
    LTM.LeaveName,
    LLM.LocationId,             -- matches model's LocationId
    WL.Name AS WorkLocationName,
    ISNULL(LLM.CompanyId, 0) AS CompanyId -- ensures not NULL
FROM LeaveTypeLocationMapping LLM
INNER JOIN LeaveTypeMaster LTM ON LLM.LeaveTypeId = LTM.LeaveTypeId
LEFT JOIN WorkLocations WL ON LLM.LocationId = WL.Id
WHERE LLM.LocationId = @LocationId";

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var mappings = await connection.QueryAsync<getLeaveTypeLocationMapping>(
                        query,
                        new { LocationId = locationId }
                    );

                    Console.WriteLine($"[DEBUG] Retrieved {mappings.Count()} records for LocationId = {locationId}");

                    return mappings;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to fetch mappings for LocationId = {locationId}");
                Console.WriteLine(ex);
                throw new Exception($"[DAL] Error retrieving leave types by location ID {locationId}", ex);
            }
        }
        // department hehe
        public async Task<int> AddLeaveTypeDepartmentMappingAsync(LeaveTypeDepartmentMappingModel mapping, int companyId)
        {
            if (mapping.LeaveTypeId <= 0 || mapping.DepartmentId <= 0)
                throw new ArgumentException("Invalid LeaveTypeId or DepartmentId.");

            try
            {
                using var connection = new SqlConnection(_connectionString);

                var query = @"
            IF NOT EXISTS (
                SELECT 1 FROM LeaveTypeDepartmentMapping
                WHERE LeaveTypeId = @LeaveTypeId
                  AND DepartmentId = @DepartmentId
                  AND CompanyId = @CompanyId
            )
            BEGIN
                INSERT INTO LeaveTypeDepartmentMapping (LeaveTypeId, DepartmentId, CompanyId)
                VALUES (@LeaveTypeId, @DepartmentId, @CompanyId);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            END
            ELSE
            BEGIN
                SELECT 0; -- already exists
            END
        ";

                var parameters = new
                {
                    mapping.LeaveTypeId,
                    mapping.DepartmentId,
                    CompanyId = companyId
                };

                return await connection.ExecuteScalarAsync<int>(query, parameters);
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL ERROR] {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DAL ERROR] {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateLeaveTypeDepartmentMappingAsync(int mappingId, int leaveTypeId, int departmentId, int companyId)
        {
            if (mappingId <= 0 || leaveTypeId <= 0 || departmentId <= 0 || companyId <= 0)
                throw new ArgumentException("Invalid input parameters.");

            try
            {
                using var connection = new SqlConnection(_connectionString);
                var query = @"
            UPDATE LeaveTypeDepartmentMapping
            SET LeaveTypeId = @LeaveTypeId,
                DepartmentId = @DepartmentId
            WHERE MappingId = @MappingId AND CompanyId = @CompanyId;
        ";

                var rowsAffected = await connection.ExecuteAsync(query, new
                {
                    MappingId = mappingId,
                    LeaveTypeId = leaveTypeId,
                    DepartmentId = departmentId,
                    CompanyId = companyId
                });

                return rowsAffected > 0;
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"[SQL ERROR] {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DAL ERROR] {ex.Message}");
                return false;
            }
        }

        public async Task<List<LeaveTypeDepartmentMappingModel>> GetAllLeaveTypeDepartmentMappingsAsync(int companyId)
        {
            try
            {
                string query = @"
            SELECT 
                ltdm.MappingId,
                ltdm.LeaveTypeId,
                lt.LeaveName,
                ltdm.DepartmentId,
                d.Name,
                ISNULL(ltdm.CompanyId, 0) AS CompanyId
            FROM 
                LeaveTypeDepartmentMapping ltdm
            INNER JOIN 
                LeaveTypeMaster lt ON ltdm.LeaveTypeId = lt.LeaveTypeId AND lt.CompanyId = @CompanyId
            INNER JOIN 
                Departments d ON ltdm.DepartmentId = d.Id AND d.CompanyId = @CompanyId
            WHERE 
                ltdm.CompanyId = @CompanyId";  // ✅ filter by company

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var result = await connection.QueryAsync<LeaveTypeDepartmentMappingModel>(
                        query,
                        new { CompanyId = companyId }   // ✅ pass parameter
                    );

                    return result.AsList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"[DAL] Error fetching department mappings for CompanyId={companyId}", ex);
            }
        }
        public async Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetByIdLeaveTypeDepartmentMappingAsync(int departmentId, int companyId)
        {
            try
            {
                string query = @"
            SELECT 
                ltdm.MappingId,
                ltdm.LeaveTypeId,
                lt.LeaveName AS LeaveName,         
                ltdm.DepartmentId,
                d.Name AS Name,
                ISNULL(ltdm.CompanyId, 0) AS CompanyId
            FROM LeaveTypeDepartmentMapping ltdm
            INNER JOIN LeaveTypeMaster lt 
                ON ltdm.LeaveTypeId = lt.LeaveTypeId AND lt.CompanyId = @CompanyId
            INNER JOIN Departments d 
                ON ltdm.DepartmentId = d.Id AND d.CompanyId = @CompanyId
            WHERE ltdm.DepartmentId = @DepartmentId 
              AND ltdm.CompanyId = @CompanyId";  // ✅ restrict to company

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var result = await connection.QueryAsync<LeaveTypeDepartmentMappingModel>(
                        query,
                        new { DepartmentId = departmentId, CompanyId = companyId }
                    );

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"[DAL] Error getting leave types for DepartmentId {departmentId} and CompanyId {companyId}", ex);
            }
        }

        public async Task<bool> DeleteLeaveTypeDepartmentMappingAsync(int mappingId)
        {
            try
            {
                string query = @"DELETE FROM LeaveTypeDepartmentMapping WHERE MappingId = @MappingId";

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var affectedRows = await connection.ExecuteAsync(query, new { MappingId = mappingId });
                    return affectedRows > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"[DAL] Error deleting LeaveTypeDepartmentMapping with MappingId {mappingId}", ex);
            }
        }

        public async Task<LeaveTypeRoleMapping?> GetLeaveTypeRoleMappingByIdAsync(int mappingId, int companyId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var sql = @"
                SELECT MappingId, LeaveTypeId, RoleId, CompanyId
                FROM LeaveTypeRoleMapping
                WHERE MappingId = @MappingId AND CompanyId = @CompanyId";

                    var result = await connection.QueryFirstOrDefaultAsync<LeaveTypeRoleMapping>(
                        sql, new { MappingId = mappingId, CompanyId = companyId });

                    return result; // will be null if not found
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in GetLeaveTypeRoleMappingByIdAsync: {ex.Message}");
                    throw;
                }
            }
        }

        public async Task<IEnumerable<LeaveTypeDepartmentMappingModel>> GetLeaveTypesByDepartmentIdAsync(int departmentId)
        {
            try
            {
                string query = @"
            SELECT 
                ltdm.MappingId,
                ltdm.LeaveTypeId,
                lt.LeaveName,
                ltdm.DepartmentId,
                d.Name AS Name
            FROM LeaveTypeDepartmentMapping ltdm
            INNER JOIN LeaveTypeMaster lt ON ltdm.LeaveTypeId = lt.LeaveTypeId
            INNER JOIN Departments d ON ltdm.DepartmentId = d.Id
            WHERE ltdm.DepartmentId = @DepartmentId";

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    var result = await connection.QueryAsync<LeaveTypeDepartmentMappingModel>(query, new { DepartmentId = departmentId });
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"[DAL] Error fetching leave types for department {departmentId}", ex);
            }
        }

    }
}




