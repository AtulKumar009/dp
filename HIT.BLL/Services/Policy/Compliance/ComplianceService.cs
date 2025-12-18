using HIT.BLL.Interfaces.Policy.Compliance;
using HIT.Common.DTOs.Policy.Compliance;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy.Compliance;
using HIT.DAL.Models.Policy.Compliance;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy.Compliance
{
    public class ComplianceService : IComplianceService
    {
        private readonly IComplianceRepository _complianceRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ComplianceService(
            IComplianceRepository complianceRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _complianceRepository = complianceRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(
                _httpContextAccessor.HttpContext);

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

        // CREATE
        public async Task<ComplianceResponseDTO> CreateComplianceAsync(ComplianceRequestDTO request)
        {
            try
            {
                // 💥 Validate fields
                var validationErrors = new List<string>();

                if (string.IsNullOrWhiteSpace(request.ComplianceName))
                    validationErrors.Add("ComplianceName is required.");

                if (string.IsNullOrWhiteSpace(request.ComplianceCode))
                    validationErrors.Add("ComplianceCode is required.");

                if (string.IsNullOrWhiteSpace(request.Status))
                    validationErrors.Add("Status is required.");

                if (request.RuleCount < 0)
                    validationErrors.Add("RuleCount cannot be negative.");

                // If any validation failed → throw bad request
                if (validationErrors.Any())
                    throw new ArgumentException(string.Join(" | ", validationErrors));

                // 🏢 Required multi-tenant context
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var model = new ComplianceMaster
                {
                    ComplianceName = request.ComplianceName.Trim(),
                    ComplianceCode = request.ComplianceCode.Trim(),
                    IsEnabled = request.IsEnabled,
                    Description = request.Description,
                    ApplicableStates = request.ApplicableStates,
                    RuleCount = request.RuleCount,
                    Status = request.Status,
                    CompanyId = companyId,

                    // 🔐 Audit fields
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };

                // 📌 Insert in DB
                var id = await _complianceRepository.CreateComplianceAsync(model);

                // 🎯 Return structured response
                return new ComplianceResponseDTO
                {
                    ComplianceId = id,
                    ComplianceName = model.ComplianceName,
                    ComplianceCode = model.ComplianceCode,
                    IsEnabled = model.IsEnabled,
                    Description = model.Description,
                    ApplicableStates = model.ApplicableStates,
                    RuleCount = model.RuleCount,
                    Status = model.Status,
                    IsDeleted = false
                };
            }
            catch (SqlException sqlEx)
            {
                // Duplicate key / unique constraint
                if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    throw new InvalidOperationException("Compliance with this code already exists.");

                throw; // Re-throw others to global middleware
            }
            catch (ArgumentException ex)
            {
                // Validation errors → bubble to global handler
                throw new InvalidOperationException(ex.Message);
            }
            catch (Exception)
            {
                // Let middleware handle the rest
                throw;
            }
        }


        // UPDATE
        public async Task<ComplianceResponseDTO> UpdateComplianceAsync(int id, ComplianceRequestDTO request)
        {
            try
            {
                // 💥 Validate fields
                var validationErrors = new List<string>();

                if (string.IsNullOrWhiteSpace(request.ComplianceName))
                    validationErrors.Add("ComplianceName is required.");

                if (string.IsNullOrWhiteSpace(request.ComplianceCode))
                    validationErrors.Add("ComplianceCode is required.");

                if (string.IsNullOrWhiteSpace(request.Status))
                    validationErrors.Add("Status is required.");

                if (request.RuleCount < 0)
                    validationErrors.Add("RuleCount cannot be negative.");

                if (validationErrors.Any())
                    throw new ArgumentException(string.Join(" | ", validationErrors));

                // 🏢 Multi-tenant & audit context
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var model = new ComplianceMaster
                {
                    ComplianceName = request.ComplianceName.Trim(),
                    ComplianceCode = request.ComplianceCode.Trim(),
                    IsEnabled = request.IsEnabled,
                    Description = request.Description,
                    ApplicableStates = request.ApplicableStates,
                    RuleCount = request.RuleCount,
                    Status = request.Status,
                    CompanyId = companyId,

                    // Audit info
                    UpdatedBy = userId,
                    UpdatedAt = DateTime.UtcNow
                };

                // 📌 Update DB
                var rows = await _complianceRepository.UpdateComplianceAsync(id, model);

                if (rows == 0)
                    throw new InvalidOperationException("Compliance not found or not part of this company");

                // 🎯 Return response
                return new ComplianceResponseDTO
                {
                    ComplianceId = id,
                    ComplianceName = model.ComplianceName,
                    ComplianceCode = model.ComplianceCode,
                    IsEnabled = model.IsEnabled,
                    Description = model.Description,
                    ApplicableStates = model.ApplicableStates,
                    RuleCount = model.RuleCount,
                    Status = model.Status
                };
            }
            catch (SqlException sqlEx)
            {
                // Duplicate code
                if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    throw new InvalidOperationException("Compliance with this code already exists.");

                throw; // Let global middleware handle others
            }
            catch (ArgumentException ex)
            {
                // Validation errors
                throw new InvalidOperationException(ex.Message);
            }
            catch (Exception)
            {
                // Let global middleware handle other exceptions
                throw;
            }
        }

        // DELETE
        public async Task<int> DeleteComplianceAsync(int id)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            return await _complianceRepository.DeleteComplianceAsync(id, userId, companyId);
        }
        // GET BY ID
        public async Task<ComplianceResponseDTO?> GetComplianceByIdAsync(int id)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var compliance = await _complianceRepository.GetComplianceByIdAsync(id, companyId);

                if (compliance == null)
                    return null;

                return new ComplianceResponseDTO
                {
                    ComplianceId = compliance.ComplianceId,
                    ComplianceName = compliance.ComplianceName,
                    ComplianceCode = compliance.ComplianceCode,
                    IsEnabled = compliance.IsEnabled,
                    Description = compliance.Description,
                    ApplicableStates = compliance.ApplicableStates,
                    RuleCount = compliance.RuleCount,
                    Status = compliance.Status,
                    IsDeleted = compliance.IsDeleted
                };
            }
            catch (SqlException sqlEx)
            {
                // Log / handle SQL exceptions if needed
                throw new InvalidOperationException("Database error occurred while fetching compliance.", sqlEx);
            }
            catch (Exception ex)
            {
                // Let global middleware handle other exceptions
                throw new InvalidOperationException("An error occurred while fetching compliance.", ex);
            }
        }

        // GET ALL
        public async Task<IEnumerable<ComplianceResponseDTO>> GetAllCompliancesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var data = await _complianceRepository.GetAllCompliancesAsync(companyId);

                return data.Select(x => new ComplianceResponseDTO
                {
                    ComplianceId = x.ComplianceId,
                    ComplianceName = x.ComplianceName,
                    ComplianceCode = x.ComplianceCode,
                    IsEnabled = x.IsEnabled,
                    Description = x.Description,
                    ApplicableStates = x.ApplicableStates,
                    RuleCount = x.RuleCount,
                    Status = x.Status,
                    IsDeleted = x.IsDeleted
                });
            }
            catch (SqlException sqlEx)
            {
                // Handle DB-specific exceptions
                throw new InvalidOperationException("Database error occurred while fetching all compliances.", sqlEx);
            }
            catch (Exception ex)
            {
                // Let global middleware handle other exceptions
                throw new InvalidOperationException("An error occurred while fetching all compliances.", ex);
            }
        }
    }
}
