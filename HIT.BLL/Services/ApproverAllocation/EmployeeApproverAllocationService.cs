using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.ApproverAllocation;
using HIT.Common.DTOs.ApproverAllocation;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApproverAllocation;
using HIT.DAL.Models.ApproverAllocation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApproverAllocation
{
    public class EmployeeApproverAllocationService : IEmployeeApproverAllocationService
    {
        private readonly IEmployeeApproverAllocationRepository _repo;
        private readonly IHttpContextAccessor _http;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<EmployeeApproverAllocationService> _logger;

        public EmployeeApproverAllocationService(
            IEmployeeApproverAllocationRepository repo,
            IHttpContextAccessor http,
            ITokenHelper tokenHelper,
            ILogger<EmployeeApproverAllocationService> logger)
        {
            _repo = repo;
            _http = http;
            _tokenHelper = tokenHelper;
            _logger = logger;
        }

        private int GetCurrentCompanyId()
        {
            try
            {
                var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_http.HttpContext);

                if (!companyId.HasValue)
                    throw new UnauthorizedAccessException("Unable to detect company. Please login again.");

                return companyId.Value;
            }
            catch (UnauthorizedAccessException)
            {
                // bubble up cleanly — user-facing message already set
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Failed to read company ID from token.");
                throw new ModuleSoftwareException("Something went wrong while verifying your company details.");
            }
        }

        private int GetCurrentUserId()
        {
            try
            {
                var userId = _http.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    throw new ModuleSoftwareException("User session expired. Please login again.");

                return int.Parse(userId);
            }
            catch (ModuleSoftwareException)
            {
                // allow clean user-friendly message to pass through
                throw;
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "[ERROR] Invalid user ID format in claims.");
                throw new ModuleSoftwareException("Login session corrupted. Please login again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Failed to extract user ID from HttpContext.");
                throw new ModuleSoftwareException("Something went wrong while identifying the user.");
            }
        }

        private EmployeeApproverAllocationResponse Map(EmployeeApproverAllocation m)
        {
            try
            {
                if (m == null)
                    throw new ArgumentNullException(nameof(m), "Invalid allocation record.");

                return new EmployeeApproverAllocationResponse
                {
                    AllocationId = m.AllocationId,
                    EmployeeId = m.EmployeeId,
                    ApproverId = m.ApproverId,
                    CompanyId = m.CompanyId,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    CreatedBy = (int)m.CreatedBy
                };
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "[ERROR] Attempted to map a NULL EmployeeApproverAllocation.");
                throw new ModuleSoftwareException("Invalid employee-approver allocation record.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Failed to map EmployeeApproverAllocation to response DTO.");
                throw new ModuleSoftwareException("Unable to process approver allocation data.");
            }
        }
        private EmployeeApproverAllocationUpdateResponse MapToUpdateResponse(EmployeeApproverAllocation m)
        {
            try
            {
                if (m == null)
                    throw new ArgumentNullException(nameof(m), "Invalid allocation record.");

                return new EmployeeApproverAllocationUpdateResponse
                {
                    AllocationId = m.AllocationId,
                    EmployeeId = m.EmployeeId,
                    ApproverId = m.ApproverId,
                    UpdatedBy = (int)m.UpdatedBy,
                    UpdatedAt = m.UpdatedAt ?? DateTime.Now
                };
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "[ERROR] Tried mapping a NULL Approver Allocation in UpdateResponse.");
                throw new ModuleSoftwareException("Invalid approver allocation record.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Failed to map to EmployeeApproverAllocationUpdateResponse.");
                throw new ModuleSoftwareException("Unable to prepare the update response.");
            }
        }

        // ============================================================
        // CREATE
        // ============================================================
        public async Task<EmployeeApproverAllocationResponse> CreateAsync(EmployeeApproverAllocationRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // 🔒 VALIDATION FIRST
                await ValidateAllocationAsync(request, companyId);

                var model = new EmployeeApproverAllocation
                {
                    EmployeeId = request.EmployeeId,
                    ApproverId = request.ApproverId,
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedAt = DateTime.Now,
                };

                var newId = await _repo.CreateAsync(model);

                var created = await _repo.GetByEmployeeIdAsync(request.EmployeeId, companyId);
                return Map(created!);
            }
            catch (ModuleSoftwareException)
            {
                throw; // clean business error → pass through
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to assign default approver for Employee {Eid}", request.EmployeeId);
                throw new ModuleSoftwareException("Couldn’t assign approver. Something broke on our side, not yours.");
            }
        }

        // ============================================================
        // UPDATE
        // ============================================================
        public async Task<EmployeeApproverAllocationUpdateResponse> UpdateAsync(
     EmployeeApproverAllocationRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var existing = await _repo.GetByEmployeeIdAsync(request.EmployeeId, companyId);
                if (existing == null)
                    throw new ModuleSoftwareException("Record doesn’t exist. Try creating it first.");

                existing.ApproverId = request.ApproverId;
                existing.UpdatedBy = userId;
                existing.IsActive = true;
                existing.UpdatedBy = userId;
                existing.UpdatedAt = DateTime.Now;

                await _repo.UpdateAsync(existing);

                var updated = await _repo.GetByEmployeeIdAsync(request.EmployeeId, companyId);

                return MapToUpdateResponse(updated!);
            }
            catch (ModuleSoftwareException) { throw; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update approver for Employee {Eid}", request.EmployeeId);
                throw new ModuleSoftwareException("We couldn’t update the approver details right now.");
            }
        }

        // ============================================================
        // GET SINGLE
        // ============================================================
        public async Task<EmployeeApproverAllocationResponse?> GetByEmployeeIdAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var data = await _repo.GetByEmployeeIdAsync(employeeId, companyId);
                return data is null ? null : Map(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load approver for Employee {Eid}", employeeId);
                throw new ModuleSoftwareException("Couldn’t fetch approver info. Try again.");
            }
        }

        // ============================================================
        // GET ALL
        // ============================================================
        public async Task<List<EmployeeApproverAllocationResponse>> GetAllAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var list = await _repo.GetAllForCompanyAsync(companyId);
                return list.ConvertAll(Map);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch all approver allocations for company.");
                throw new ModuleSoftwareException("Couldn’t load approver mappings.");
            }
        }

        // ============================================================
        // DEACTIVATE
        // ============================================================
        public async Task<bool> DeactivateAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                return await _repo.DeactivateAsync(employeeId, companyId, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deactivate approver mapping for Employee {Eid}", employeeId);
                throw new ModuleSoftwareException("Couldn’t remove the approver mapping.");
            }
        }

        private async Task ValidateAllocationAsync(EmployeeApproverAllocationRequest request, int companyId)
        {
            try
            {
                if (request == null)
                    throw new ModuleSoftwareException("Invalid approver assignment request.");

                if (request.EmployeeId <= 0)
                    throw new ModuleSoftwareException("Invalid Employee ID.");

                if (request.ApproverId <= 0)
                    throw new ModuleSoftwareException("Invalid Approver ID.");

                if (request.EmployeeId == request.ApproverId)
                    throw new ModuleSoftwareException("Employee cannot approve themselves.");

                // Check if employee already has an allocation
                var existing = await _repo.GetByEmployeeIdAsync(request.EmployeeId, companyId);
                if (existing != null && existing.IsActive)
                    throw new ModuleSoftwareException("This employee already has a default approver assigned.");

                // Optional: Validate employee exists (if you have a user repository)
                // var emp = await _userRepo.GetByIdAsync(request.EmployeeId, companyId);
                // if (emp == null) throw new ModuleSoftwareException("Employee does not exist.");

                // Optional: validate approver exists
                // var approver = await _userRepo.GetByIdAsync(request.ApproverId, companyId);
                // if (approver == null) throw new ModuleSoftwareException("Approver does not exist.");
            }
            catch (ModuleSoftwareException)
            {
                throw; // let clean business exceptions bubble up
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ERROR] Validation failed in EmployeeApproverAllocationService.");
                throw new ModuleSoftwareException("Something went wrong while validating approver assignment.");
            }
        }

    }
}
