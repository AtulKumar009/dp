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
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                // 🔹 Add CompanyId
                parameters.Add("@CompanyId", model.CompanyId);

                parameters.Add("@PaymentType", model.PaymentType);
                parameters.Add("@ComplianceId", model.ComplianceId);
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
            CompanyId,
            PaymentType, ComplianceId, MaxAllowedAmount,
            IsActive, IsUserSelectable, Description, CalculationFormula, AdditionalMetadataJson,
            ExecutionOrder, PaymentCalculationType, IsTaxable, IsRecurring,
            EffectiveFrom, EffectiveTo, LinkedPaymentAdjustmentId,
            CreatedBy, CreatedDate
        )
        VALUES
        (
            @CompanyId,
            @PaymentType, @ComplianceId, @MaxAllowedAmount,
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
                // 📌 Wrap exception with context
                throw new Exception("Error while creating Payment Adjustment", ex);
            }
        }
        public async Task<(int Id, string Status)> UpdatePaymentAdjustmentAsync(PaymentAdjustmentMaster model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var parameters = new DynamicParameters();

                // Add CompanyId for SaaS
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@PaymentAdjustmentId", model.PaymentAdjustmentId);
                parameters.Add("@PaymentType", model.PaymentType);
                parameters.Add("@ComplianceId", model.ComplianceId);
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
                parameters.Add("@UpdatedDate", DateTime.UtcNow);

                var sql = @"
            UPDATE PaymentAdjustmentMaster
            SET 
                PaymentType = @PaymentType,
                ComplianceId = @ComplianceId,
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
                UpdatedDate = @UpdatedDate
            WHERE PaymentAdjustmentId = @PaymentAdjustmentId
              AND CompanyId = @CompanyId;

            SELECT @PaymentAdjustmentId AS Id, 
                   CASE WHEN @@ROWCOUNT = 0 THEN 'NOT_FOUND' ELSE 'UPDATED' END AS Status;
        ";

                var result = await connection.QuerySingleAsync<(int Id, string Status)>(sql, parameters);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating Payment Adjustment", ex);
            }
        }

        public async Task<IEnumerable<PaymentAdjustmentMaster>> GetAllPaymentAdjustmentAsync(int companyId)
        {
            if (companyId <= 0)
                throw new ArgumentException("Invalid company ID.", nameof(companyId));

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
            SELECT 
                PaymentAdjustmentId, PaymentType, ComplianceId, CompanyId, MaxAllowedAmount,
                IsActive, IsUserSelectable, Description, CalculationFormula, AdditionalMetadataJson,
                ExecutionOrder, PaymentCalculationType, IsTaxable, IsRecurring,
                EffectiveFrom, EffectiveTo, LinkedPaymentAdjustmentId,
                CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
            FROM PaymentAdjustmentMaster
            WHERE CompanyId = @CompanyId
            ORDER BY CreatedDate DESC
        ";

                var result = await connection.QueryAsync<PaymentAdjustmentMaster>(sql, new { CompanyId = companyId });
                return result ?? Enumerable.Empty<PaymentAdjustmentMaster>();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching Payment Adjustments", ex);
            }
        }
        public async Task<PaymentAdjustmentMaster> GetPaymentAdjustmentByIdAsync(int id, int companyId)
        {
            if (id <= 0) throw new ArgumentException("Invalid PaymentAdjustmentId.", nameof(id));
            if (companyId <= 0) throw new ArgumentException("Invalid CompanyId.", nameof(companyId));

            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
            SELECT 
                PaymentAdjustmentId, PaymentType, ComplianceId, CompanyId, MaxAllowedAmount,
                IsActive, IsUserSelectable, Description, CalculationFormula, AdditionalMetadataJson,
                ExecutionOrder, PaymentCalculationType, IsTaxable, IsRecurring,
                EffectiveFrom, EffectiveTo, LinkedPaymentAdjustmentId,
                CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
            FROM PaymentAdjustmentMaster
            WHERE PaymentAdjustmentId = @PaymentAdjustmentId AND CompanyId = @CompanyId
        ";

                var result = await connection.QuerySingleOrDefaultAsync<PaymentAdjustmentMaster>(
                    sql, new { PaymentAdjustmentId = id, CompanyId = companyId });

                return result; // can be null if not found
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Payment Adjustment with ID {id}", ex);
            }
        }

    }
}
