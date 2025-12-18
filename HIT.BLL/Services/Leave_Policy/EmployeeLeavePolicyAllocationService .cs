using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Leave_Policy;
using HIT.Common.DTOs.Leave_Policy;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Leave_Policy;
using HIT.DAL.Models.Leave_Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Leave_Policy
{
    public class EmployeeLeavePolicyAllocationService : IEmployeeLeavePolicyAllocationService
    {
        private readonly IEmployeeLeavePolicyAllocationRepository _repo;
        private readonly IEmployeeService _employeeService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<EmployeeLeavePolicyAllocationService> _logger;


        public EmployeeLeavePolicyAllocationService(IEmployeeLeavePolicyAllocationRepository repo ,
            ILogger<EmployeeLeavePolicyAllocationService> logger,
              IHttpContextAccessor httpContextAccessor,
              IEmployeeService
            employeeService,
                ILeavePolicyService leavePolicyService,
            ITokenHelper tokenHelper



            )
        {
            _repo = repo;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _employeeService = employeeService;
            _leavePolicyService = leavePolicyService;
            _tokenHelper = tokenHelper;
        }
        private int GetCurrentUserId() =>
         int.Parse(_httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? throw new ModuleSoftwareException("User context missing."));

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
            ?? throw new ModuleSoftwareException("Company context missing.");

        public async Task<EmployeeLeavePolicyAllocationResponse> CreateAsync(EmployeeLeavePolicyAllocationRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var companyId = GetCurrentCompanyId();

                // Check if the same allocation already exists
                var existingAllocation = await _repo.GetActiveAllocationAsync(request.EmployeeId, request.LeavePolicyId, companyId);

                if (existingAllocation != null)
                {
                    throw new ModuleSoftwareException(
                        $"Active allocation already exists for EmployeeId {request.EmployeeId} with the same leave policy.");
                }

                var model = new EmployeeLeavePolicyAllocation
                {
                    EmployeeId = request.EmployeeId,
                    LeavePolicyId = request.LeavePolicyId,
                    EffectiveFrom = request.EffectiveFrom,
                    EffectiveTo = request.EffectiveTo,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    CompanyId = companyId
                };

                var saved = await _repo.CreateAllocationAsync(model);

                return ToResponse(saved);
            }
            catch (ModuleSoftwareException ex) // known errors
            {
                _logger.LogWarning(ex.Message);
                throw; // rethrow to let caller handle
            }
            catch (Exception ex) // unexpected errors
            {
                _logger.LogError(ex, "Failed to create EmployeeLeavePolicyAllocation");
                throw new ModuleSoftwareException("An error occurred while creating allocation.", ex);
            }
        }

        // ===========================
        // HELPER: Map model to response DTO
        // ===========================
        private EmployeeLeavePolicyAllocationResponse ToResponse(EmployeeLeavePolicyAllocation model)
        {
            return new EmployeeLeavePolicyAllocationResponse
            {
                AllocationId = model.AllocationId,
                EmployeeId = model.EmployeeId,
                LeavePolicyId = model.LeavePolicyId,
                AllocatedOn = model.AllocatedOn,
                EffectiveFrom = model.EffectiveFrom,
                EffectiveTo = model.EffectiveTo,
                CompanyId = model.CompanyId,
                IsActive = model.IsActive,
                CreatedAt = model.CreatedAt,
                CreatedBy = model.CreatedBy,
                UpdatedAt = model.UpdatedAt,
                UpdatedBy = model.UpdatedBy
            };
        }

        public async Task<EmployeeLeavePolicyAllocationResponse?> UpdateAsync(
       int allocationId,
       EmployeeLeavePolicyAllocationRequest request)
        {
            var userId = GetCurrentUserId();
            var companyId = GetCurrentCompanyId();

            // Get existing allocation
            var existing = await _repo.GetAllocationByIdAsync(allocationId, companyId);
            if (existing == null) return null;

            // Update properties
            existing.EmployeeId = request.EmployeeId;
            existing.LeavePolicyId = request.LeavePolicyId;
            existing.EffectiveFrom = request.EffectiveFrom;
            existing.EffectiveTo = request.EffectiveTo;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = userId;

            // Call full update repo method
            var updated = await _repo.UpdateAllocationAsync(existing, companyId);

            return ToResponse(updated);
        }

        public async Task<bool> DeleteAsync(int allocationId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var companyId = GetCurrentCompanyId();

                var result = await _repo.DeactivateAllocationAsync(allocationId, userId, companyId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deactivate EmployeeLeavePolicyAllocation with ID {AllocationId}", allocationId);
                throw new ModuleSoftwareException("Error occurred while deleting the allocation.", ex);
            }
        }


        public async Task<EmployeeLeavePolicyAllocationResponse?> GetByIdAsync(int allocationId)
        {
            try
            {
                var companyId = GetCurrentCompanyId();

                var model = await _repo.GetAllocationByIdAsync(allocationId, companyId);

                return model == null ? null : ToResponse(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch EmployeeLeavePolicyAllocation with ID {AllocationId}", allocationId);
                throw new ModuleSoftwareException("Error occurred while fetching the allocation.", ex);
            }
        }


        public async Task<List<EmployeeLeavePolicyAllocationResponse>> GetByEmployeeAsync(int employeeId)
        {
            try
            {
                var companyId = GetCurrentCompanyId();

                var list = await _repo.GetAllocationsByEmployeeIdAsync(employeeId, companyId);

                return list.Select(ToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch allocations for EmployeeId {EmployeeId}", employeeId);
                throw new ModuleSoftwareException("Error occurred while fetching employee allocations.", ex);
            }
        }


        public async Task<List<EmployeeLeavePolicyAllocationResponse>> GetAllAsync()
        {
            var companyId = GetCurrentCompanyId(); // fetch current company

            try
            {
                // Fetch all allocations from repo
                var allocations = await _repo.GetAllAsync(companyId);

                // Map to response DTO
                var responses = allocations.Select(a => new EmployeeLeavePolicyAllocationResponse
                {
                    AllocationId = a.AllocationId,
                    EmployeeId = a.EmployeeId,
                    LeavePolicyId = a.LeavePolicyId,
                    AllocatedOn = a.AllocatedOn,
                    EffectiveFrom = a.EffectiveFrom,
                    EffectiveTo = a.EffectiveTo,
                    CompanyId = a.CompanyId,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt,
                    CreatedBy = a.CreatedBy,
                    UpdatedAt = a.UpdatedAt,
                    UpdatedBy = a.UpdatedBy
                }).ToList();

                return responses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch EmployeeLeavePolicyAllocations for CompanyId={CompanyId}", companyId);
                throw new ModuleSoftwareException("Error occurred while fetching allocations.", ex);
            }
        }

        // 🚀 EXPORT
        public async Task<byte[]> ExportToExcelAsync()
        {
            try
            {
                var companyId = GetCurrentCompanyId();
                var employees = await _employeeService.GetAllAsync();
                var leavePolicies = await _leavePolicyService.GetAllLeavePoliciesAsync();

                // Get all allocations for the company
                var list = await _repo.GetAllAsync(companyId);

                // Map to export DTO
                var dtoList = list.Select(allocation =>
                {
                    var employee = employees.FirstOrDefault(e => e.Id == allocation.EmployeeId);
                    var policy = leavePolicies.FirstOrDefault(p => p.LeavePolicyId == allocation.LeavePolicyId);

                    // Calculate allocated days from EffectiveFrom and EffectiveTo
                    int allocatedDays = 0;
                    if (allocation.EffectiveFrom.HasValue && allocation.EffectiveTo.HasValue)
                    {
                        allocatedDays = (allocation.EffectiveTo.Value.Date - allocation.EffectiveFrom.Value.Date).Days + 1;
                    }

                    return new EmployeeLeavePolicyAllocationExportDto
                    {
                        EmployeeCode = employee?.EmployeeCode ?? "",
                        EmployeeName = employee?.FullName ?? "",
                        LeavePolicyName = policy?.PolicyName ?? "",
                        EffectiveFrom = allocation.EffectiveFrom ?? DateTime.MinValue,
                        EffectiveTo = allocation.EffectiveTo ?? DateTime.MinValue,
                        AllocatedDays = allocatedDays,
                        IsActive = allocation.IsActive,
                       
                    };
                }).ToList();

                return ExcelHelper.ExportToExcel(dtoList, "EmployeeLeavePolicyAllocations");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to export EmployeeLeavePolicyAllocations to Excel");
                throw new ModuleSoftwareException("Error occurred while exporting allocations.", ex);
            }
        }

        // 🚀 IMPORT

        public async Task<List<EmployeeLeavePolicyAllocationResponse>> ImportFromExcelAsync(Stream fileStream)
        {
            var importedRows = ExcelHelper.ImportFromExcel<EmployeeLeavePolicyAllocationImportDto>(fileStream);
            var responses = new List<EmployeeLeavePolicyAllocationResponse>();
            var errors = new List<string>(); // collect row errors

            var employees = await _employeeService.GetAllAsync();
            var leavePolicies = await _leavePolicyService.GetAllLeavePoliciesAsync();
            var companyId = GetCurrentCompanyId();
            var userId = GetCurrentUserId();

            DateTime FixDateForSql(DateTime? date)
            {
                if (!date.HasValue || date.Value < (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue)
                    return DateTime.UtcNow;
                if (date.Value > (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue)
                    return (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                return date.Value;
            }

            DateTime? ParseFlexibleDate(object rawValue)
            {
                if (rawValue == null) return null;
                if (rawValue is DateTime dt) return dt;
                if (double.TryParse(rawValue.ToString(), out var oaDate))
                {
                    try { return DateTime.FromOADate(oaDate); }
                    catch { return null; }
                }
                var rawStr = rawValue.ToString()
                    .Normalize(NormalizationForm.FormKC)
                    .Trim()
                    .Replace("\u00A0", "")
                    .Replace("\u200B", "");
                if (string.IsNullOrWhiteSpace(rawStr)) return null;

                string[] formats = { "dd-MM-yyyy HH:mm:ss","dd/MM/yyyy HH:mm:ss","dd-MM-yyyy","dd/MM/yyyy",
                             "yyyy-MM-dd HH:mm:ss","yyyy-MM-dd","MM/dd/yyyy HH:mm:ss","MM/dd/yyyy" };

                if (DateTime.TryParseExact(rawStr, formats, new CultureInfo("en-GB"), DateTimeStyles.None, out dt))
                    return dt;
                if (DateTime.TryParse(rawStr, new CultureInfo("en-GB"), DateTimeStyles.None, out dt))
                    return dt;
                if (DateTime.TryParse(rawStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    return dt;

                errors.Add($"Invalid date format: {rawStr}");
                return null;
            }

            foreach (var row in importedRows)
            {
                try
                {
                    var employee = employees.FirstOrDefault(e => e.EmployeeCode == row.EmployeeCode);
                    var policy = leavePolicies.FirstOrDefault(p => p.PolicyName == row.LeavePolicyName);

                    if (employee == null)
                    {
                        errors.Add($"Employee not found: {row.EmployeeCode}");
                        continue;
                    }
                    if (policy == null)
                    {
                        errors.Add($"Leave policy not found: {row.LeavePolicyName}");
                        continue;
                    }

                    var effectiveFrom = ParseFlexibleDate(row.EffectiveFrom);
                    var effectiveTo = ParseFlexibleDate(row.EffectiveTo);

                    if (!effectiveFrom.HasValue || !effectiveTo.HasValue)
                    {
                        errors.Add($"Invalid EffectiveFrom/EffectiveTo for Employee {row.EmployeeCode}: {row.EffectiveFrom}, {row.EffectiveTo}");
                        continue;
                    }

                    var existingAllocation = await _repo.GetActiveAllocationAsync(employee.Id, policy.LeavePolicyId, companyId);
                    if (existingAllocation != null)
                    {
                        errors.Add($"Allocation already exists for Employee {row.EmployeeCode} with same policy.");
                        continue;
                    }

                    var activeAllocations = await _repo.GetActiveAllocationsByEmployeeIdAsync(employee.Id, companyId);
                    if (activeAllocations.Any())
                    {
                        var allocationToUpdate = activeAllocations.First();
                        allocationToUpdate.LeavePolicyId = policy.LeavePolicyId;
                        allocationToUpdate.EffectiveFrom = FixDateForSql(effectiveFrom);
                        allocationToUpdate.EffectiveTo = FixDateForSql(effectiveTo);
                        allocationToUpdate.UpdatedAt = DateTime.UtcNow;
                        allocationToUpdate.UpdatedBy = userId;

                        var updated = await _repo.UpdateAllocationAsync(allocationToUpdate, companyId);
                        responses.Add(new EmployeeLeavePolicyAllocationResponse
                        {
                            AllocationId = updated.AllocationId,
                            EmployeeId = updated.EmployeeId,
                            LeavePolicyId = updated.LeavePolicyId,
                            AllocatedOn = updated.AllocatedOn,
                            EffectiveFrom = updated.EffectiveFrom,
                            EffectiveTo = updated.EffectiveTo,
                            CompanyId = updated.CompanyId,
                            IsActive = updated.IsActive,
                            CreatedAt = updated.CreatedAt,
                            CreatedBy = updated.CreatedBy,
                            UpdatedAt = updated.UpdatedAt,
                            UpdatedBy = updated.UpdatedBy
                        });
                        continue;
                    }

                    var newAllocation = new EmployeeLeavePolicyAllocation
                    {
                        EmployeeId = employee.Id,
                        LeavePolicyId = policy.LeavePolicyId,
                        EffectiveFrom = FixDateForSql(effectiveFrom),
                        EffectiveTo = FixDateForSql(effectiveTo),
                        IsActive = row.IsActive,
                        CompanyId = companyId,
                        CreatedBy = userId,
                        AllocatedOn = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };

                    var createdAllocation = await _repo.CreateAllocationAsync(newAllocation);
                    responses.Add(new EmployeeLeavePolicyAllocationResponse
                    {
                        AllocationId = createdAllocation.AllocationId,
                        EmployeeId = createdAllocation.EmployeeId,
                        LeavePolicyId = createdAllocation.LeavePolicyId,
                        AllocatedOn = createdAllocation.AllocatedOn,
                        EffectiveFrom = createdAllocation.EffectiveFrom,
                        EffectiveTo = createdAllocation.EffectiveTo,
                        CompanyId = createdAllocation.CompanyId,
                        IsActive = createdAllocation.IsActive,
                        CreatedAt = createdAllocation.CreatedAt,
                        CreatedBy = createdAllocation.CreatedBy,
                        UpdatedAt = createdAllocation.UpdatedAt,
                        UpdatedBy = createdAllocation.UpdatedBy
                    });
                }
                catch (Exception exRow)
                {
                    errors.Add($"Failed to import Employee {row.EmployeeCode}: {exRow.Message}");
                }
            }

            if (errors.Any()) // throw exact errors to controller
                throw new ModuleSoftwareException("Import errors: " + string.Join(" | ", errors));

            return responses;
        }


    }
}
