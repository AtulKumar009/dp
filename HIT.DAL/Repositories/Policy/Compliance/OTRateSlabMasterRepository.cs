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
            using var connection = DbContextHelper.GetConnection();

            var sql = @"
INSERT INTO OTRateSlabMaster
(
    ComplianceId, FromHours, ToHours, RatePerHour, RateType, MultiplierValue,
    GraceMinutesBeforeOT, EffectiveFrom, EffectiveTo, SpecialAllowancePolicyId, 
    BonusPolicyId, CalculationFormula, AdditionalMetadataJson, IsEnabled, Notes, 
    CreatedBy, CreatedDate, MaxOTHours, OverflowHandlingType, OverflowPolicyId, OverflowFormula, IncludeOverflowInPayroll
)
VALUES
(
    @ComplianceId, @FromHours, @ToHours, @RatePerHour, @RateType, @MultiplierValue, 
    @GraceMinutesBeforeOT, @EffectiveFrom, @EffectiveTo, @SpecialAllowancePolicyId, 
    @BonusPolicyId, @CalculationFormula, @AdditionalMetadataJson, @IsEnabled, @Notes, 
    @CreatedBy, GETUTCDATE(), @MaxOTHours, @OverflowHandlingType, @OverflowPolicyId, @OverflowFormula, @IncludeOverflowInPayroll
);
SELECT CAST(SCOPE_IDENTITY() as int);";

            var newId = await connection.QuerySingleAsync<int>(sql, model);
            return newId;
        }

        public async Task<(int Id, string Status)> UpdateOTRateSlabAsync(OTRateSlabMaster model)
        {
            using var connection = DbContextHelper.GetConnection();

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
    SpecialAllowancePolicyId = @SpecialAllowancePolicyId,
    BonusPolicyId = @BonusPolicyId,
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
WHERE OTRateSlabId = @OTRateSlabId;

SELECT @OTRateSlabId AS Id, 
       CASE WHEN @@ROWCOUNT = 0 THEN 'NOT_FOUND' ELSE 'UPDATED' END AS Status;";

            var result = await connection.QuerySingleAsync<(int Id, string Status)>(sql, model);
            return result;
        }

        public async Task<IEnumerable<OTRateSlabMaster>> GetAllOTRateSlabsAsync()
        {
            using var connection = DbContextHelper.GetConnection();

            var sql = @"SELECT * FROM OTRateSlabMaster ORDER BY CreatedDate DESC;";
            return await connection.QueryAsync<OTRateSlabMaster>(sql);
        }

        public async Task<OTRateSlabMaster?> GetOTRateSlabByIdAsync(int id)
        {
            using var connection = DbContextHelper.GetConnection();

            var sql = @"SELECT * FROM OTRateSlabMaster WHERE OTRateSlabId = @Id;";
            return await connection.QueryFirstOrDefaultAsync<OTRateSlabMaster>(sql, new { Id = id });
        }
    }
}
