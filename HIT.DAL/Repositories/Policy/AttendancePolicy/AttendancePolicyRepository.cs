using Dapper;
using DocumentFormat.OpenXml.InkML;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.AttendancePolicy;
using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.AttendancePolicy
{
    public class AttendancePolicyRepository : IAttendancePolicyRepository
    {
        private
            readonly ILogger<AttendancePolicyRepository> _logger;
        public AttendancePolicyRepository(ILogger<AttendancePolicyRepository> logger)
            {
            _logger = logger;
        }
        public async Task<int> CreateAttendancePolicyAsync(AttendancePolicyMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                // Serialize JSON configs
                string attendanceInputConfigJson = JsonSerializer.Serialize(model.AttendanceInputConfig);
                string escalationConfigJson = JsonSerializer.Serialize(model.EscalationConfig);
                string salaryIntegrationJson = JsonSerializer.Serialize(model.SalaryIntegration);
                string exceptionHandlingJson = JsonSerializer.Serialize(model.ExceptionHandling);

                // Insert main AttendancePolicyMaster record
                var sql = @"
                    INSERT INTO AttendancePolicyMaster
(
    PolicyName, Description, EffectiveFrom, EffectiveTo, IsActive,
    FullDayHours, HalfDayHours,
    AttendanceInputConfig, EscalationConfig, SalaryIntegration,
    ExceptionHandling, AdditionalMetadataJson,
    CreatedBy, CreatedOn, CompanyId
)
VALUES
(
    @PolicyName, @Description, @EffectiveFrom, @EffectiveTo, @IsActive,
    @FullDayHours, @HalfDayHours,
    @AttendanceInputConfig, @EscalationConfig, @SalaryIntegration,
    @ExceptionHandling, @AdditionalMetadataJson,
    @CreatedBy, @CreatedOn, @CompanyId
);
SELECT CAST(SCOPE_IDENTITY() as int);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var parameters = new DynamicParameters();
                parameters.Add("@PolicyName", model.PolicyName);
                parameters.Add("@Description", model.Description);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@FullDayHours", model.FullDayHours);
                parameters.Add("@HalfDayHours", model.HalfDayHours);
                parameters.Add("@IsActive", model.IsActive);
                parameters.Add("@AttendanceInputConfig", attendanceInputConfigJson);
                parameters.Add("@EscalationConfig", escalationConfigJson);
                parameters.Add("@SalaryIntegration", salaryIntegrationJson);
                parameters.Add("@ExceptionHandling", exceptionHandlingJson);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@CreatedOn", model.CreatedOn);
                parameters.Add("@CompanyId", model.CompanyId);
               

                int newId = await connection.QuerySingleAsync<int>(sql, parameters);
                Console.WriteLine($"AttendancePolicyMaster inserted with Id: {newId}");

                // Helper method to insert mappings with FK validation
                async Task InsertMapping(string table, List<int> ids, string parentTable, string parentColumn)
                {
                    if (ids != null && ids.Count > 0)
                    {
                        var mappingSql = $"INSERT INTO {table} (AttendancePolicyId, {table.Replace("AttendancePolicy_", "")}Id) VALUES (@PolicyId, @ItemId)";
                        foreach (var id in ids)
                        {
                            if (id <= 0) continue;

                            // Validate ID exists in parent table using correct PK column
                            bool exists = await connection.ExecuteScalarAsync<bool>(
                                $"SELECT CASE WHEN EXISTS (SELECT 1 FROM {parentTable} WHERE {parentColumn}=@Id) THEN 1 ELSE 0 END",
                                new { Id = id }
                            );

                            if (!exists)
                            {
                                Console.WriteLine($"Skipping invalid {parentTable} Id: {id}");
                                continue;
                            }

                            await connection.ExecuteAsync(mappingSql, new { PolicyId = newId, ItemId = id });
                        }
                    }
                }

                // Insert all mappings with correct PK columns
                await InsertMapping("AttendancePolicy_Department", model.DepartmentIds, "Departments", "Id");
                await InsertMapping("AttendancePolicy_Shift", model.ShiftIds, "Shifts", "Id");
                await InsertMapping("AttendancePolicy_WorkType", model.WorkTypeIds, "WorkTypeMaster", "WorkTypeId");
                await InsertMapping("AttendancePolicy_Location", model.LocationIds, "WorkLocations", "Id");
                await InsertMapping("AttendancePolicy_WeekendPolicy", model.WeekendPolicyIds, "WeekendPolicyMaster", "WeekendPolicyId");
                await InsertMapping("AttendancePolicy_WeekendPolicyMapping", model.WeekendPolicyMappingIds, "WeekendPolicyMapping", "MappingId");
                await InsertMapping("AttendancePolicy_OTPolicy", model.OTPolicyIds, "OTRateSlabMaster", "OTRateSlabId");
                await InsertMapping("AttendancePolicy_OTRateSlab", model.OTRateSlabIds, "OTRateSlabAssignmentRule", "OTRateSlabAssignmentRuleId");
                await InsertMapping("AttendancePolicy_LatePolicy", model.LatePolicyIds, "LatePolicyMaster", "LatePolicyId");
                await InsertMapping("AttendancePolicy_Compliance", model.ComplianceIds, "ComplianceMaster", "ComplianceId");
                await InsertMapping("AttendancePolicy_ComplianceRule", model.ComplianceRuleIds, "ComplianceRuleDetail", "ComplianceRuleDetailId");
                await InsertMapping("AttendancePolicy_LeaveType", model.LeaveTypeIds, "LeaveTypeMaster", "LeaveTypeId");
                await InsertMapping("AttendancePolicy_HolidayList", model.HolidayListIds, "HolidayListMaster", "HolidayId");
                await InsertMapping("AttendancePolicy_BonusPolicy", model.BonusPolicyIds, "BonusPolicyMaster", "BonusPolicyId");




                // await InsertMapping("AttendancePolicy_WorkLocationPolicy", model.WorkLocationPolicyIds, "WorkLocationPolicies", "WorkLocationPolicyId");
                //await InsertMapping("AttendancePolicy_GatePassPolicy", model.GatePassPolicyIds, "GatePassPolicies", "GatePassPolicyId");
                // await InsertMapping("AttendancePolicy_CompOffRule", model.CompOffRuleIds, "CompOffRules", "CompOffRuleId");
                //  await InsertMapping("AttendancePolicy_PolicyRuleMapping", model.PolicyRuleMappingIds, "PolicyRuleMappings", "PolicyRuleMappingId");
                //await InsertMapping("AttendancePolicy_EmployeePolicyMapping", model.EmployeePolicyMappingIds, "EmployeePolicies", "EmployeePolicyId");

                return newId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION: " + ex.ToString());
                if (ex.InnerException != null)
                    Console.WriteLine("INNER EXCEPTION: " + ex.InnerException.ToString());
                throw;
            }
        }
        public async Task<List<EmployeePolicyModel>> GetEmployeePolicyListAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                const string sql = @"
            SELECT 
                eapm.EmployeeId,
                emp.FullName AS EmployeeName,
                apm.AttendancePolicyId AS PolicyId,
                apm.PolicyName,
                eapm.CompanyId
            FROM EmployeeAttendancePolicyMapping eapm
            INNER JOIN Employees emp 
                ON eapm.EmployeeId = emp.Id
            INNER JOIN AttendancePolicyMaster apm 
                ON eapm.AttendancePolicyId = apm.AttendancePolicyId
            WHERE eapm.CompanyId = @CompanyId
              AND emp.CompanyId = @CompanyId
              AND apm.CompanyId = @CompanyId
              AND eapm.IsActive = 1
            ORDER BY emp.FullName, apm.PolicyName;";

                var list = (await connection.QueryAsync<EmployeePolicyModel>(sql, new { CompanyId = companyId })).ToList();

                Console.WriteLine($"[INFO] ✅ Retrieved {list.Count} employee-policy mappings for CompanyId={companyId}.");
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ❌ GetEmployeePolicyListAsync failed for CompanyId={companyId}: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<EmployeeAttendancePolicyMapping>> GetAllPoliciesByEmployeeAsync(int companyId, int employeeId)
        {
            try
            {
                using var conn = DbContextHelper.GetConnection();

                const string sql = @"
            SELECT 
                m.MappingId,
                m.EmployeeId,
                emp.FullName AS EmployeeName,
                m.AttendancePolicyId,
                m.CompanyId,
                m.EffectiveFrom,
                m.EffectiveTo,
                m.IsActive,
                m.CreatedOn,
                m.CreatedBy,
                p.AttendancePolicyId,
                p.PolicyName,
                p.Description,
                p.EffectiveFrom AS PolicyEffectiveFrom,
                p.EffectiveTo AS PolicyEffectiveTo,
                p.IsActive AS PolicyIsActive,
                p.CreatedOn AS PolicyCreatedOn
            FROM EmployeeAttendancePolicyMapping m
            INNER JOIN AttendancePolicyMaster p 
                ON m.AttendancePolicyId = p.AttendancePolicyId
            INNER JOIN Employees emp
                ON m.EmployeeId = emp.Id
            WHERE m.EmployeeId = @EmployeeId 
              AND m.CompanyId = @CompanyId
              AND m.IsActive = 1
            ORDER BY p.PolicyName;";

                var mappingDictionary = new Dictionary<int, EmployeeAttendancePolicyMapping>();

                var result = await conn.QueryAsync<EmployeeAttendancePolicyMapping, AttendancePolicyMaster, EmployeeAttendancePolicyMapping>(
                    sql,
                    (mapping, policy) =>
                    {
                        if (!mappingDictionary.TryGetValue(mapping.MappingId, out var existingMapping))
                        {
                            existingMapping = mapping;
                            mappingDictionary[mapping.MappingId] = existingMapping;
                        }

                        existingMapping.AttendancePolicyMaster = policy;
                        return existingMapping;
                    },
                    new { CompanyId = companyId, EmployeeId = employeeId },
                    splitOn: "AttendancePolicyId"
                );

                Console.WriteLine($"[INFO] ✅ Retrieved {mappingDictionary.Count} attendance policies for EmployeeId={employeeId}, CompanyId={companyId}.");
                return mappingDictionary.Values;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ❌ GetAllPoliciesByEmployeeAsync failed for EmployeeId={employeeId}, CompanyId={companyId}: {ex.Message}");
                throw;
            }
        }
        public async Task<AttendancePolicyMaster?> GetPolicyByEmployeeAsync(int companyId, int employeeId)
        {
            using var connection = DbContextHelper.GetConnection();
            var sql = @"
        SELECT TOP 1 *
        FROM AttendancePolicy
        WHERE CompanyId = @CompanyId AND EmployeeId = @EmployeeId";
            return await connection.QueryFirstOrDefaultAsync<AttendancePolicyMaster>(sql, new { CompanyId = companyId, EmployeeId = employeeId });
        }

        public async Task<IEnumerable<AttendancePolicyMaster>> GetAllAttendancePoliciesAsync(int companyId)
        {
            using var connection = DbContextHelper.GetConnection();

            // 1. Get master policies
            var policies = (await connection.QueryAsync<AttendancePolicyMaster>(
                "SELECT * FROM AttendancePolicyMaster WHERE CompanyId = @CompanyId",
                new { CompanyId = companyId }
            )).ToList();

            // 2. For each policy, get related mappings
            foreach (var policy in policies)
            {
                // Departments
                policy.DepartmentIds = (await connection.QueryAsync<int>(
                    "SELECT DepartmentId FROM AttendancePolicy_Department WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();

                // Shifts
                policy.ShiftIds = (await connection.QueryAsync<int>(
                    "SELECT ShiftId FROM AttendancePolicy_Shift WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();

                // Work Types
                policy.WorkTypeIds = (await connection.QueryAsync<int>(
                    "SELECT WorkTypeId FROM AttendancePolicy_WorkType WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();

                // Locations
                policy.LocationIds = (await connection.QueryAsync<int>(
                    "SELECT LocationId FROM AttendancePolicy_Location WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();

                // ✅ OT Policies
                policy.OTPolicyIds = (await connection.QueryAsync<int>(
                    "SELECT OTPolicyId FROM AttendancePolicy_OTPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();

                // ✅ OT Rate Slabs
                policy.OTRateSlabIds = (await connection.QueryAsync<int>(
                    "SELECT OTRateSlabId FROM AttendancePolicy_OTRateSlab WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();

                // ✅ Late Policies
                policy.LatePolicyIds = (await connection.QueryAsync<int>(
                    "SELECT LatePolicyId FROM AttendancePolicy_LatePolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();
                policy.ComplianceIds = (await connection.QueryAsync<int>(
                   "SELECT ComplianceId FROM AttendancePolicy_Compliance WHERE AttendancePolicyId = @PolicyId",
                   new { PolicyId = policy.AttendancePolicyId }
               )).ToList();
                // ✅ Leave Types
                policy.LeaveTypeIds = (await connection.QueryAsync<int>(
                    "SELECT LeaveTypeId FROM AttendancePolicy_LeaveType WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();
                // ✅ Holiday Lists
                policy.HolidayListIds = (await connection.QueryAsync<int>(
                    "SELECT HolidayListId FROM AttendancePolicy_HolidayList WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();
                // Compliance Rules
                policy.ComplianceRuleIds = (await connection.QueryAsync<int>(
                    "SELECT ComplianceRuleId FROM AttendancePolicy_ComplianceRule WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();
                // Weekend Policies
                policy.WeekendPolicyIds = (await connection.QueryAsync<int>(
                    "SELECT WeekendPolicyId FROM AttendancePolicy_WeekendPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policy.AttendancePolicyId }
                )).ToList();
                policy.BonusPolicyIds = (await connection.QueryAsync<int>(
          "SELECT BonusPolicyId FROM AttendancePolicy_BonusPolicy WHERE AttendancePolicyId = @PolicyId",
          new { PolicyId = policy.AttendancePolicyId }
      )).ToList();
            }

            return policies;
        }
        public async Task<EmployeeAttendancePolicyMapping?> GetPolicyByIdAsync(int attendancePolicyId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();

            var sql = @"
        SELECT m.*, p.*
        FROM EmployeeAttendancePolicyMapping m
        INNER JOIN AttendancePolicyMaster p
            ON m.AttendancePolicyId = p.AttendancePolicyId
        WHERE m.AttendancePolicyId = @AttendancePolicyId AND m.CompanyId = @CompanyId";

            var mappingDict = new Dictionary<int, EmployeeAttendancePolicyMapping>();

            var result = await conn.QueryAsync<EmployeeAttendancePolicyMapping, AttendancePolicyMaster, EmployeeAttendancePolicyMapping>(
                sql,
                (mapping, policy) =>
                {
                    if (!mappingDict.TryGetValue(mapping.MappingId, out var existingMapping))
                    {
                        existingMapping = mapping;
                        mappingDict.Add(mapping.MappingId, existingMapping);
                    }

                    existingMapping.AttendancePolicyMaster = policy;
                    return existingMapping;
                },
                new { AttendancePolicyId = attendancePolicyId, CompanyId = companyId },
                splitOn: "AttendancePolicyId"
            );

            foreach (var mapping in mappingDict.Values)
            {
                var policyId = mapping.AttendancePolicyId; // always use this for queries

                mapping.AttendancePolicyMaster.DepartmentIds = (await conn.QueryAsync<int>(
       "SELECT DepartmentId FROM AttendancePolicy_Department WHERE AttendancePolicyId = @PolicyId",
       new { PolicyId = policyId }
   )).ToList();

                mapping.AttendancePolicyMaster.ShiftIds = (await conn.QueryAsync<int>(
      "SELECT ShiftId FROM AttendancePolicy_Shift WHERE AttendancePolicyId = @PolicyId",
      new { PolicyId = policyId }
  )).ToList();

                mapping.AttendancePolicyMaster.WorkTypeIds = (await conn.QueryAsync<int>(
                    "SELECT WorkTypeId FROM AttendancePolicy_WorkType WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId }
                )).ToList();

                mapping.AttendancePolicyMaster.LocationIds = (await conn.QueryAsync<int>(
                    "SELECT LocationId FROM AttendancePolicy_Location WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId }
                )).ToList();

                // All other related policy IDs
                mapping.AttendancePolicyMaster.LatePolicyIds = (await conn.QueryAsync<int>(
                    "SELECT LatePolicyId FROM AttendancePolicy_LatePolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.OTPolicyIds = (await conn.QueryAsync<int>(
                    "SELECT OTPolicyId FROM AttendancePolicy_OTPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.OTRateSlabIds = (await conn.QueryAsync<int>(
                    "SELECT OTRateSlabId FROM AttendancePolicy_OTRateSlab WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.HolidayListIds = (await conn.QueryAsync<int>(
                    "SELECT HolidayListId FROM AttendancePolicy_HolidayList WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.LeaveTypeIds = (await conn.QueryAsync<int>(
                    "SELECT LeaveTypeId FROM AttendancePolicy_LeaveType WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.ComplianceIds = (await conn.QueryAsync<int>(
                    "SELECT ComplianceId FROM AttendancePolicy_Compliance WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.ComplianceRuleIds = (await conn.QueryAsync<int>(
                    "SELECT ComplianceRuleId FROM AttendancePolicy_ComplianceRule WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.WeekendPolicyIds = (await conn.QueryAsync<int>(
                    "SELECT WeekendPolicyId FROM AttendancePolicy_WeekendPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.BonusPolicyIds = (await conn.QueryAsync<int>(
                    "SELECT BonusPolicyId FROM AttendancePolicy_BonusPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

                mapping.AttendancePolicyMaster.SpecialAllowancePolicyIds = (await conn.QueryAsync<int>(
                    "SELECT SpecialAllowancePolicyId FROM AttendancePolicy_SpecialAllowancePolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();
                // ✅ Bonus Policy Ids
                mapping.AttendancePolicyMaster.BonusPolicyIds = (await conn.QueryAsync<int>(
                    "SELECT BonusPolicyId FROM AttendancePolicy_BonusPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = policyId })).ToList();

            }

            return mappingDict.Values.FirstOrDefault();
        }
        public async Task<AttendancePolicyMaster?> GetAttendecPolicyByIdAsync(int attendancePolicyId, int companyId)
        {
            using var conn = DbContextHelper.GetConnection();

            try
            {
                _logger.LogInformation(
                    "Fetching Attendance Policy | PolicyId:{PolicyId} | CompanyId:{CompanyId}",
                    attendancePolicyId, companyId);

                // 1. Get base policy
                var sql = @"
            SELECT *
            FROM AttendancePolicyMaster
            WHERE AttendancePolicyId = @AttendancePolicyId AND CompanyId = @CompanyId
        ";

                var policy = await conn.QuerySingleOrDefaultAsync<AttendancePolicyMaster>(
                    sql,
                    new { AttendancePolicyId = attendancePolicyId, CompanyId = companyId }
                );

                if (policy == null)
                {
                    _logger.LogWarning(
                        "No AttendancePolicy found | PolicyId:{PolicyId} | CompanyId:{CompanyId}",
                        attendancePolicyId, companyId);

                    return null;
                }

                // 2. Populate related lists (IDs only)
                policy.DepartmentIds = (await conn.QueryAsync<int>(
                    @"SELECT DepartmentId FROM AttendancePolicy_Department WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.ShiftIds = (await conn.QueryAsync<int>(
                    @"SELECT ShiftId FROM AttendancePolicy_Shift WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.WorkTypeIds = (await conn.QueryAsync<int>(
                    @"SELECT WorkTypeId FROM AttendancePolicy_WorkType WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.LocationIds = (await conn.QueryAsync<int>(
                    @"SELECT LocationId FROM AttendancePolicy_Location WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.LatePolicyIds = (await conn.QueryAsync<int>(
                    @"SELECT LatePolicyId FROM AttendancePolicy_LatePolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.OTPolicyIds = (await conn.QueryAsync<int>(
                    @"SELECT OTPolicyId FROM AttendancePolicy_OTPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.OTRateSlabIds = (await conn.QueryAsync<int>(
                    @"SELECT OTRateSlabId FROM AttendancePolicy_OTRateSlab WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.BonusPolicyIds = (await conn.QueryAsync<int>(
                    @"SELECT BonusPolicyId FROM AttendancePolicy_BonusPolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.SpecialAllowancePolicyIds = (await conn.QueryAsync<int>(
                    @"SELECT SpecialAllowancePolicyId FROM AttendancePolicy_SpecialAllowancePolicy WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.HolidayListIds = (await conn.QueryAsync<int>(
                    @"SELECT HolidayListId FROM AttendancePolicy_HolidayList WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.LeaveTypeIds = (await conn.QueryAsync<int>(
                    @"SELECT LeaveTypeId FROM AttendancePolicy_LeaveType WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.ComplianceIds = (await conn.QueryAsync<int>(
                    @"SELECT ComplianceId FROM AttendancePolicy_Compliance WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                policy.ComplianceRuleIds = (await conn.QueryAsync<int>(
                    @"SELECT ComplianceRuleId FROM AttendancePolicy_ComplianceRule WHERE AttendancePolicyId = @PolicyId",
                    new { PolicyId = attendancePolicyId }
                )).ToList();

                _logger.LogInformation(
                    "Attendance Policy fetched successfully | PolicyId:{PolicyId} | CompanyId:{CompanyId}",
                    attendancePolicyId, companyId);

                return policy;
            }
            catch (UserFriendlyException)
            {
                // Already has user-friendly message – no need to wrap again
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while fetching Attendance Policy | PolicyId:{PolicyId} | CompanyId:{CompanyId}",
                    attendancePolicyId, companyId);

                throw new UserFriendlyException(
                    "Couldn't load attendance policy right now. Please try again in a moment.",
                    500
                );
            }
        }

        public async Task<bool> UpdateAttendancePolicyAsync(AttendancePolicyMaster model)
        {
            using var connection = DbContextHelper.GetConnection();

            try
            {
                // OPEN CONNECTION FIRST (your missing step)
                await connection.OpenAsync();

                using var transaction = connection.BeginTransaction();

                string attendanceInputJson = JsonSerializer.Serialize(model.AttendanceInputConfig);
                string escalationJson = JsonSerializer.Serialize(model.EscalationConfig);
                string salaryJson = JsonSerializer.Serialize(model.SalaryIntegration);
                string exceptionJson = JsonSerializer.Serialize(model.ExceptionHandling);

                string sql = @"
UPDATE AttendancePolicyMaster
SET 
    PolicyName = @PolicyName,
    Description = @Description,
    EffectiveFrom = @EffectiveFrom,
    EffectiveTo = @EffectiveTo,
    IsActive = @IsActive,
    FullDayHours = @FullDayHours,
    HalfDayHours = @HalfDayHours,
    AttendanceInputConfig = @AttendanceInputConfig,
    EscalationConfig = @EscalationConfig,
    SalaryIntegration = @SalaryIntegration,
    ExceptionHandling = @ExceptionHandling,
    AdditionalMetadataJson = @AdditionalMetadataJson,
    UpdatedBy = @UpdatedBy,
    UpdatedOn = @UpdatedOn
WHERE AttendancePolicyId = @AttendancePolicyId AND CompanyId = @CompanyId";

                int updated = await connection.ExecuteAsync(sql, new
                {
                    model.PolicyName,
                    model.Description,
                    model.EffectiveFrom,
                    model.EffectiveTo,
                    model.IsActive,
                    model.FullDayHours,
                    model.HalfDayHours,
                    AttendanceInputConfig = attendanceInputJson,
                    EscalationConfig = escalationJson,
                    SalaryIntegration = salaryJson,
                    ExceptionHandling = exceptionJson,
                    model.AdditionalMetadataJson,
                    model.UpdatedBy,
                    model.UpdatedOn,
                    model.AttendancePolicyId,
                    model.CompanyId
                }, transaction);

                if (updated == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                // DELETE OLD MAPPINGS
                string deleteSql = @"
DELETE FROM AttendancePolicy_Department WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_Shift WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_WorkType WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_Location WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_OTPolicy WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_OTRateSlab WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_LatePolicy WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_LeaveType WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_HolidayList WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_Compliance WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_ComplianceRule WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_WeekendPolicy WHERE AttendancePolicyId=@Id;
DELETE FROM AttendancePolicy_BonusPolicy WHERE AttendancePolicyId=@Id;
";

                await connection.ExecuteAsync(deleteSql, new { Id = model.AttendancePolicyId }, transaction);


                // INSERT NEW MAPPINGS
                async Task Insert(string table, string column, List<int> ids)
                {
                    if (ids == null || ids.Count == 0)
                        return;

                    string insertSql = $@"
INSERT INTO {table} (AttendancePolicyId, {column})
VALUES (@PolicyId, @ItemId)";

                    foreach (var id in ids)
                    {
                        await connection.ExecuteAsync(insertSql,
                            new { PolicyId = model.AttendancePolicyId, ItemId = id },
                            transaction);
                    }
                }

                await Insert("AttendancePolicy_Department", "DepartmentId", model.DepartmentIds);
                await Insert("AttendancePolicy_Shift", "ShiftId", model.ShiftIds);
                await Insert("AttendancePolicy_WorkType", "WorkTypeId", model.WorkTypeIds);
                await Insert("AttendancePolicy_Location", "LocationId", model.LocationIds);
                await Insert("AttendancePolicy_OTPolicy", "OTPolicyId", model.OTPolicyIds);
                await Insert("AttendancePolicy_OTRateSlab", "OTRateSlabId", model.OTRateSlabIds);
                await Insert("AttendancePolicy_LatePolicy", "LatePolicyId", model.LatePolicyIds);
                await Insert("AttendancePolicy_LeaveType", "LeaveTypeId", model.LeaveTypeIds);
                await Insert("AttendancePolicy_HolidayList", "HolidayListId", model.HolidayListIds);
                await Insert("AttendancePolicy_Compliance", "ComplianceId", model.ComplianceIds);
                await Insert("AttendancePolicy_ComplianceRule", "ComplianceRuleId", model.ComplianceRuleIds);
                await Insert("AttendancePolicy_WeekendPolicy", "WeekendPolicyId", model.WeekendPolicyIds);
                await Insert("AttendancePolicy_BonusPolicy", "BonusPolicyId", model.BonusPolicyIds);

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("UPDATE ERROR: " + ex.Message);
                throw;
            }
        }


    }
}
