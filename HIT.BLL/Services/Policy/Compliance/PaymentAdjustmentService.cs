using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Compliance
{
    public class PaymentAdjustmentService :IPaymentAdjustmentService
    {
        private readonly IPaymentAdjustmentRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<PaymentAdjustmentService> _logger;

        public PaymentAdjustmentService(
            IPaymentAdjustmentRepository repository,
              IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<PaymentAdjustmentService> logger


            )
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }


        public async Task<PaymentAdjustmentResponse> CreatePaymentAdjustmentAsync(PaymentAdjustmentRequest dto)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                var model = new PaymentAdjustmentMaster
                {
                    PaymentType = dto.PaymentType,
                    ComplianceId = dto.ComplianceId,
                    MaxAllowedAmount = dto.MaxAllowedAmount,
                    IsActive = dto.IsActive,
                    IsUserSelectable = dto.IsUserSelectable,
                    Description = dto.Description,
                    CalculationFormula = dto.CalculationFormula,
                    AdditionalMetadataJson = dto.AdditionalMetadataJson,
                    ExecutionOrder = dto.ExecutionOrder,
                    PaymentCalculationType = dto.PaymentCalculationType,
                    IsTaxable = dto.IsTaxable,
                    IsRecurring = dto.IsRecurring,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = dto.EffectiveTo,
                    LinkedPaymentAdjustmentId = dto.LinkedPaymentAdjustmentId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    CompanyId=companyId
                };

                var newId = await _repository.CreatePaymentAdjustmentAsync(model);

                var response = new PaymentAdjustmentResponse
                {
                    PaymentAdjustmentId = newId,
                    PaymentType = model.PaymentType,
                    ComplianceId = model.ComplianceId,
                    MaxAllowedAmount = model.MaxAllowedAmount,
                    IsActive = model.IsActive,
                    IsUserSelectable = model.IsUserSelectable,
                    Description = model.Description,
                    CalculationFormula = model.CalculationFormula,
                    AdditionalMetadataJson = model.AdditionalMetadataJson,
                    ExecutionOrder = model.ExecutionOrder,
                    PaymentCalculationType = model.PaymentCalculationType,
                    IsTaxable = model.IsTaxable,
                    IsRecurring = model.IsRecurring,
                    EffectiveFrom = model.EffectiveFrom,
                    EffectiveTo = model.EffectiveTo,
                    LinkedPaymentAdjustmentId = model.LinkedPaymentAdjustmentId,
                    CreatedBy = model.CreatedBy,
                    CreatedDate = model.CreatedDate,
                    CompanyId=model.CompanyId
                };

                _logger.LogInformation("Payment adjustment created successfully. PaymentAdjustmentId {PaymentAdjustmentId}, User {UserId}", newId, userId);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment adjustment for User {UserId}. DTO: {@Dto}", GetCurrentUserId(), dto);
                throw;
            }
        }

        public async Task<PaymentAdjustmentResponse> UpdatePaymentAdjustmentAsync(int id, PaymentAdjustmentRequest dto)
        {
            try
            {
                int userId = GetCurrentUserId();

                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                var model = new PaymentAdjustmentMaster
                {
                    PaymentAdjustmentId = id,
                    PaymentType = dto.PaymentType,
                    ComplianceId = dto.ComplianceId,
                    MaxAllowedAmount = dto.MaxAllowedAmount,
                    IsActive = dto.IsActive,
                    IsUserSelectable = dto.IsUserSelectable,
                    Description = dto.Description,
                    CalculationFormula = dto.CalculationFormula,
                    AdditionalMetadataJson = dto.AdditionalMetadataJson,
                    ExecutionOrder = dto.ExecutionOrder,
                    PaymentCalculationType = dto.PaymentCalculationType,
                    IsTaxable = dto.IsTaxable,
                    IsRecurring = dto.IsRecurring,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = dto.EffectiveTo,
                    LinkedPaymentAdjustmentId = dto.LinkedPaymentAdjustmentId,
                    UpdatedBy = userId,
                    UpdatedDate = DateTime.Now
                };

                var (updatedId, status) = await _repository.UpdatePaymentAdjustmentAsync(model);

                if (status != "Success" && status != "Updated")
                {
                    _logger.LogWarning("Payment adjustment update failed. Status: {Status}. User {UserId}, Id: {Id}", status, userId, id);
                    throw new Exception($"Error updating payment adjustment. Repo returned status: {status}");
                }

                var response = new PaymentAdjustmentResponse
                {
                    PaymentAdjustmentId = updatedId,
                    PaymentType = model.PaymentType,
                    ComplianceId = model.ComplianceId,
                    MaxAllowedAmount = model.MaxAllowedAmount,
                    IsActive = model.IsActive,
                    IsUserSelectable = model.IsUserSelectable,
                    Description = model.Description,
                    CalculationFormula = model.CalculationFormula,
                    AdditionalMetadataJson = model.AdditionalMetadataJson,
                    ExecutionOrder = model.ExecutionOrder,
                    PaymentCalculationType = model.PaymentCalculationType,
                    IsTaxable = model.IsTaxable,
                    IsRecurring = model.IsRecurring,
                    EffectiveFrom = model.EffectiveFrom,
                    EffectiveTo = model.EffectiveTo,
                    LinkedPaymentAdjustmentId = model.LinkedPaymentAdjustmentId,
                    UpdatedBy = model.UpdatedBy,
                    UpdatedDate = model.UpdatedDate
                };

                _logger.LogInformation("Payment adjustment updated successfully. PaymentAdjustmentId {PaymentAdjustmentId}, User {UserId}", updatedId, userId);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment adjustment. Id: {Id}, User {UserId}, DTO: {@Dto}", id, GetCurrentUserId(), dto);
                throw;
            }
        }


        public async Task<IEnumerable<PaymentAdjustmentResponse>> GetAllPaymentAdjustmentAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                var paymentsadjustment = await _repository.GetAllPaymentAdjustmentAsync( companyId);
                _logger.LogInformation("Fetched all payment adjustments. Count: {Count}", paymentsadjustment?.Count() ?? 0);
                return paymentsadjustment.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all payment adjustments.");
                throw;
            }
        }

        public async Task<PaymentAdjustmentResponse> GetPaymentAdjustmentByIdAsync(int id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var paymentadjustment = await _repository.GetPaymentAdjustmentByIdAsync(id, companyId);
                if (paymentadjustment == null)
                {
                    _logger.LogWarning("Payment adjustment not found. Id: {Id}", id);
                    return null;
                }
                _logger.LogInformation("Fetched payment adjustment. Id: {Id}", id);
                return MapToResponse(paymentadjustment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment adjustment by Id: {Id}", id);
                throw;
            }
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        private PaymentAdjustmentResponse MapToResponse(PaymentAdjustmentMaster model)
        {
            return new PaymentAdjustmentResponse
            {
                PaymentAdjustmentId = model.PaymentAdjustmentId,
                PaymentType = model.PaymentType,
                ComplianceId = model.ComplianceId,
                MaxAllowedAmount = model.MaxAllowedAmount,
                IsActive = model.IsActive,
                IsUserSelectable = model.IsUserSelectable,
                Description = model.Description,
                CalculationFormula = model.CalculationFormula,
                AdditionalMetadataJson = model.AdditionalMetadataJson,
                ExecutionOrder = model.ExecutionOrder,
                PaymentCalculationType = model.PaymentCalculationType,
                IsTaxable = model.IsTaxable,
                IsRecurring = model.IsRecurring,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                LinkedPaymentAdjustmentId = model.LinkedPaymentAdjustmentId,
                CreatedBy = model.CreatedBy,
                CreatedDate = model.CreatedDate, 
                UpdatedBy = model.UpdatedBy,
                UpdatedDate = model.UpdatedDate,
                CompanyId = model.CompanyId,
            };
        }
    }
}
