using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Work_Type;
using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Work_Type
{
    public class WorkTypeMasterRepository : IWorkTypeMasterRepository
    {
        public async Task<int> AddWorkTypeMasterAsync(WorkTypeMaster workType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@WorkTypeName", workType.WorkTypeName);
                parameters.Add("@Description", workType.Description);
                parameters.Add("@CategoryId", workType.CategoryId);
                parameters.Add("@EmploymentTypeId", workType.EmploymentTypeId);
                parameters.Add("@WorkNatureId", workType.WorkNatureId);
                parameters.Add("@ShiftId", workType.ShiftId);
                parameters.Add("@WorkHoursPerDay", workType.WorkHoursPerDay);
                parameters.Add("@BreakHours", workType.BreakHours);
                parameters.Add("@OvertimeApplicable", workType.OvertimeApplicable);
                parameters.Add("@OTRateSlabId", workType.OTRateSlabId);
                parameters.Add("@WeekendPolicyId", workType.WeekendPolicyId);
                parameters.Add("@PayScheduleId", workType.PayScheduleId);
                parameters.Add("@MinWageRate", workType.MinWageRate);
                parameters.Add("@IsPieceRateApplicable", workType.IsPieceRateApplicable);
                parameters.Add("@PieceRateFormulaId", workType.PieceRateFormulaId);
                parameters.Add("@ComplianceGroupId", workType.ComplianceGroupId);
                parameters.Add("@UnionApplicable", workType.UnionApplicable);
                parameters.Add("@FactoryActCoverage", workType.FactoryActCoverage);
                parameters.Add("@PFApplicable", workType.PFApplicable);
                parameters.Add("@ESIApplicable", workType.ESIApplicable);
                parameters.Add("@LeavePolicyId", workType.LeavePolicyId);
                parameters.Add("@IsActive", workType.IsActive);
                parameters.Add("@CreatedBy", workType.CreatedBy);
                parameters.Add("@CreatedAt", workType.CreatedAt);
                parameters.Add("@CompanyId", workType.CompanyId);

                var sql = @"
                    INSERT INTO WorkTypeMaster
                        (WorkTypeName, Description, CategoryId, EmploymentTypeId, WorkNatureId, ShiftId, WorkHoursPerDay, BreakHours,
                        OvertimeApplicable, OTRateSlabId, WeekendPolicyId, PayScheduleId, MinWageRate,
                        IsPieceRateApplicable, PieceRateFormulaId, ComplianceGroupId, UnionApplicable, FactoryActCoverage,
                        PFApplicable, ESIApplicable, LeavePolicyId, IsActive, CreatedBy, CreatedAt, CompanyId)
                    VALUES
                        (@WorkTypeName, @Description, @CategoryId, @EmploymentTypeId, @WorkNatureId, @ShiftId, @WorkHoursPerDay, @BreakHours,
                        @OvertimeApplicable, @OTRateSlabId, @WeekendPolicyId, @PayScheduleId, @MinWageRate,
                        @IsPieceRateApplicable, @PieceRateFormulaId, @ComplianceGroupId, @UnionApplicable, @FactoryActCoverage,
                        @PFApplicable, @ESIApplicable, @LeavePolicyId, @IsActive, @CreatedBy, @CreatedAt, @CompanyId)
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.QuerySingleAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating work type: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<WorkTypeMaster>> GetAllWorkTypesAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM WorkTypeMaster WHERE CompanyId = @CompanyId ORDER BY CreatedAt DESC";
                return await connection.QueryAsync<WorkTypeMaster>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching work types: " + ex.Message, ex);
            }
        }

        public async Task<WorkTypeMaster?> GetWorkTypeByIdAsync(int id, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = "SELECT * FROM WorkTypeMaster WHERE WorkTypeId = @Id AND CompanyId = @CompanyId";
                return await connection.QueryFirstOrDefaultAsync<WorkTypeMaster>(sql, new { Id = id, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching work type by ID: " + ex.Message, ex);
            }
        }

        public async Task<bool> UpdateWorkTypeAsync(WorkTypeMaster workType)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                    UPDATE WorkTypeMaster
                    SET WorkTypeName = @WorkTypeName,
                        Description = @Description,
                        CategoryId = @CategoryId,
                        EmploymentTypeId = @EmploymentTypeId,
                        WorkNatureId = @WorkNatureId,
                        ShiftId = @ShiftId,
                        WorkHoursPerDay = @WorkHoursPerDay,
                        BreakHours = @BreakHours,
                        OvertimeApplicable = @OvertimeApplicable,
                        OTRateSlabId = @OTRateSlabId,
                        WeekendPolicyId = @WeekendPolicyId,
                        PayScheduleId = @PayScheduleId,
                        MinWageRate = @MinWageRate,
                        IsPieceRateApplicable = @IsPieceRateApplicable,
                        PieceRateFormulaId = @PieceRateFormulaId,
                        ComplianceGroupId = @ComplianceGroupId,
                        UnionApplicable = @UnionApplicable,
                        FactoryActCoverage = @FactoryActCoverage,
                        PFApplicable = @PFApplicable,
                        ESIApplicable = @ESIApplicable,
                        LeavePolicyId = @LeavePolicyId,
                        UpdatedBy = @UpdatedBy,
                        UpdatedAt = @UpdatedAt
                    WHERE WorkTypeId = @WorkTypeId AND CompanyId = @CompanyId";

                int rows = await connection.ExecuteAsync(sql, workType);
                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating work type: " + ex.Message, ex);
            }
        }
    }
}
