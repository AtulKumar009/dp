using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using HIT.DAL.db;
using Dapper;
using System;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy.Compliance
{
    public class PaymentAdjustmentRepository : IPaymentAdjustmentRepository
    {
        public async Task<int> CreatePaymentAdjustmentAsync(PaymentAdjustmentMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                parameters.Add("@PaymentType", model.PaymentType);
                parameters.Add("@ComplianceId", model.ComplianceId);
                parameters.Add("@OTRateSlabId", model.OTRateSlabId);
                parameters.Add("@MaxAllowedAmount", model.MaxAllowedAmount);
                parameters.Add("@IsActive", model.IsActive);
                parameters.Add("@IsUserSelectable", model.IsUserSelectable);
                parameters.Add("@Description", model.Description);
                parameters.Add("@CalculationFormula", model.CalculationFormula);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@ExecutionOrder", model.ExecutionOrder);
                parameters.Add("@PaymentCalculationType", model.PaymentCalculationType);
                parameters.Add("@IsTaxable", model.IsTaxable);
                parameters.Add("@IsRecurring", model.IsRecurring);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@LinkedPaymentAdjustmentId", model.LinkedPaymentAdjustmentId);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@CreatedDate", DateTime.UtcNow);

                var sql = @"
                INSERT INTO PaymentAdjustmentMaster
                (
                    PaymentType, ComplianceId, OTRateSlabId,MaxAllowedAmount,
                    IsActive, IsUserSelectable, Description, CalculationFormula, AdditionalMetadataJson,
                    ExecutionOrder, PaymentCalculationType, IsTaxable, IsRecurring,
                    EffectiveFrom, EffectiveTo, LinkedPaymentAdjustmentId,
                    CreatedBy, CreatedDate
                )
                VALUES
                (
                    @PaymentType, @ComplianceId, @OTRateSlabId, @MaxAllowedAmount,
                    @IsActive, @IsUserSelectable, @Description, @CalculationFormula, @AdditionalMetadataJson,
                    @ExecutionOrder, @PaymentCalculationType, @IsTaxable, @IsRecurring,
                    @EffectiveFrom, @EffectiveTo, @LinkedPaymentAdjustmentId,
                    @CreatedBy, @CreatedDate
                );
                SELECT CAST(SCOPE_IDENTITY() as int);";  

                var newId = await connection.QuerySingleAsync<int>(sql, parameters);
                return newId;
            }
            catch (Exception ex)
            {
                
                throw new Exception("Error while creating Payment Adjustment", ex);
            }
        }

        public async Task<(int Id, string Status)> UpdatePaymentAdjustmentAsync(PaymentAdjustmentMaster model)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@PaymentAdjustmentId", model.PaymentAdjustmentId);
                parameters.Add("@PaymentType", model.PaymentType);
                parameters.Add("@ComplianceId", model.ComplianceId);
                parameters.Add("@OTRateSlabId", model.OTRateSlabId);
                parameters.Add("@MaxAllowedAmount", model.MaxAllowedAmount);
                parameters.Add("@IsActive", model.IsActive);
                parameters.Add("@IsUserSelectable", model.IsUserSelectable);
                parameters.Add("@Description", model.Description);
                parameters.Add("@CalculationFormula", model.CalculationFormula);
                parameters.Add("@AdditionalMetadataJson", model.AdditionalMetadataJson);
                parameters.Add("@ExecutionOrder", model.ExecutionOrder);
                parameters.Add("@PaymentCalculationType", model.PaymentCalculationType);
                parameters.Add("@IsTaxable", model.IsTaxable);
                parameters.Add("@IsRecurring", model.IsRecurring);
                parameters.Add("@EffectiveFrom", model.EffectiveFrom);
                parameters.Add("@EffectiveTo", model.EffectiveTo);
                parameters.Add("@LinkedPaymentAdjustmentId", model.LinkedPaymentAdjustmentId);
                parameters.Add("@UpdatedBy", model.UpdatedBy);
                parameters.Add("@UpdatedAt", DateTime.UtcNow);
                var sql = @"
                    UPDATE PaymentAdjustmentMaster
                    SET 
                        PaymentType = @PaymentType,
                        ComplianceId = @ComplianceId,
                        OTRateSlabId = @OTRateSlabId,
                        
                        MaxAllowedAmount = @MaxAllowedAmount,
                        IsActive = @IsActive,
                        IsUserSelectable = @IsUserSelectable,
                        Description = @Description,
                        CalculationFormula = @CalculationFormula,
                        AdditionalMetadataJson = @AdditionalMetadataJson,
                        ExecutionOrder = @ExecutionOrder,
                        PaymentCalculationType = @PaymentCalculationType,
                        IsTaxable = @IsTaxable,
                        IsRecurring = @IsRecurring,
                        EffectiveFrom = @EffectiveFrom,
                        EffectiveTo = @EffectiveTo,
                        LinkedPaymentAdjustmentId = @LinkedPaymentAdjustmentId,
                        UpdatedBy = @UpdatedBy,
                        UpdatedDate = @UpdatedAt
                    WHERE PaymentAdjustmentId = @PaymentAdjustmentId;
                    SELECT @PaymentAdjustmentId AS Id, 'Updated' AS Status;";
                var result = await connection.QuerySingleAsync<(int Id, string Status)>(sql, parameters);
                return result;

            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating Payment Adjustment", ex);
            }

        }

        public async Task<IEnumerable<PaymentAdjustmentMaster>> GetAllPaymentAdjustmentAsync()
        {
            try
            {
                using var connection  = DbContextHelper.GetConnection();
                var sql = @"SELECT 
                PaymentAdjustmentId,  PaymentType, ComplianceId, OTRateSlabId, MaxAllowedAmount,
                    IsActive, IsUserSelectable, Description, CalculationFormula, AdditionalMetadataJson,
                    ExecutionOrder, PaymentCalculationType, IsTaxable, IsRecurring,
                    EffectiveFrom, EffectiveTo, LinkedPaymentAdjustmentId,
                    CreatedBy, CreatedDate , UpdatedBy , UpdatedDate
                FROM PaymentAdjustmentMaster
                ORDER BY CreatedDate Desc
    
                ";

                return await connection.QueryAsync<PaymentAdjustmentMaster>(sql);

            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating Payment Adjustment", ex);
            }
        }

        public async Task<PaymentAdjustmentMaster> GetPaymentAdjustmentByIdAsync(int id)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"SELECT 
                PaymentAdjustmentId,  PaymentType, ComplianceId, OTRateSlabId,  MaxAllowedAmount,
                    IsActive, IsUserSelectable, Description, CalculationFormula, AdditionalMetadataJson,
                    ExecutionOrder, PaymentCalculationType, IsTaxable, IsRecurring,
                    EffectiveFrom, EffectiveTo, LinkedPaymentAdjustmentId,
                    CreatedBy, CreatedDate , UpdatedBy , UpdatedDate
                FROM PaymentAdjustmentMaster
                WHERE PaymentAdjustmentId = @Id
    
                ";

                return await connection.QueryFirstOrDefaultAsync<PaymentAdjustmentMaster>(sql , new  { Id =id});

            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating Payment Adjustment", ex);
            }
        }

    }
}
