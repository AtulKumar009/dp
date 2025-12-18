using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class OTRateSlabMasterRepository : IOTRateSlabMasterRepository
    {
        public async Task<int> CreateOTRateSlabAsync(OTRateSlabMaster model)
        {
            try
            {
                await using var connection = DbContextHelper.GetConnection();

                var sql = @"
INSERT INTO OTRateSlabMaster
(
    CompanyId, ComplianceId, FromHours, ToHours, RatePerHour, RateType, MultiplierValue,
    GraceMinutesBeforeOT, EffectiveFrom, EffectiveTo, PaymentAdjustmentId,
    CalculationFormula, AdditionalMetadataJson, IsEnabled, Notes,
    CreatedBy, CreatedDate, MaxOTHours, OverflowHandlingType, OverflowPolicyId,
    OverflowFormula, IncludeOverflowInPayroll
)
VALUES
(
    @CompanyId, @ComplianceId, @FromHours, @ToHours, @RatePerHour, @RateType, @MultiplierValue, 
    @GraceMinutesBeforeOT, @EffectiveFrom, @EffectiveTo, @PaymentAdjustmentId,
    @CalculationFormula, @AdditionalMetadataJson, @IsEnabled, @Notes,
    @CreatedBy, GETUTCDATE(), @MaxOTHours, @OverflowHandlingType, @OverflowPolicyId,
    @OverflowFormula, @IncludeOverflowInPayroll
);
SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                var newId = await connection.QuerySingleAsync<int>(sql, model);
                return newId;
            }
            catch (Exception ex)
            {
                // Log error as needed
                throw new Exception("Error creating OT Rate Slab: " + ex.Message, ex);
            }
        }

        public async Task<(int Id, string Status)> UpdateOTRateSlabAsync(OTRateSlabMaster model)
        {
            try
            {
                await using var connection = DbContextHelper.GetConnection();
                var sql = @"
UPDATE OTRateSlabMaster
SET
    ComplianceId = @ComplianceId,
    FromHours = @FromHours,
    ToHours = @ToHours,
    RatePerHour = @RatePerHour,
    RateType = @RateType,
    MultiplierValue = @MultiplierValue,
    GraceMinutesBeforeOT = @GraceMinutesBeforeOT,
    EffectiveFrom = @EffectiveFrom,
    EffectiveTo = @EffectiveTo,
    PaymentAdjustmentId = @PaymentAdjustmentId,
    CalculationFormula = @CalculationFormula,
    AdditionalMetadataJson = @AdditionalMetadataJson,
    IsEnabled = @IsEnabled,
    Notes = @Notes,
    MaxOTHours = @MaxOTHours,
    OverflowHandlingType = @OverflowHandlingType,
    OverflowPolicyId = @OverflowPolicyId,
    OverflowFormula = @OverflowFormula,
    IncludeOverflowInPayroll = @IncludeOverflowInPayroll,
    UpdatedBy = @UpdatedBy,
    UpdatedDate = GETUTCDATE()
WHERE OTRateSlabId = @OTRateSlabId AND CompanyId = @CompanyId;

SELECT @OTRateSlabId AS Id,
       CASE WHEN @@ROWCOUNT = 0 THEN 'NOT_FOUND' ELSE 'UPDATED' END AS Status;
";

                var result = await connection.QuerySingleAsync<(int Id, string Status)>(sql, model);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating OT Rate Slab with ID {model.OTRateSlabId}: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<OTRateSlabMaster>> GetAllOTRateSlabsAsync(int companyId)
        {
            try
            {
                await using var connection = DbContextHelper.GetConnection();
                var sql = @"SELECT * FROM OTRateSlabMaster 
                            WHERE CompanyId = @CompanyId 
                            ORDER BY CreatedDate DESC;";
                return await connection.QueryAsync<OTRateSlabMaster>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching OT Rate Slabs for CompanyId {companyId}: {ex.Message}", ex);
            }
        }

        public async Task<OTRateSlabMaster?> GetOTRateSlabByIdAsync(int id, int companyId)
        {
            try
            {
                await using var connection = DbContextHelper.GetConnection();
                var sql = @"SELECT * FROM OTRateSlabMaster 
                            WHERE OTRateSlabId = @Id AND CompanyId = @CompanyId;";
                return await connection.QueryFirstOrDefaultAsync<OTRateSlabMaster>(sql, new { Id = id, CompanyId = companyId });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching OT Rate Slab with ID {id} for CompanyId {companyId}: {ex.Message}", ex);
            }
        }
    }
}
