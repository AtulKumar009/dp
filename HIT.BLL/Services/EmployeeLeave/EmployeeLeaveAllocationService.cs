using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.EmployeeLeave;
using HIT.Common.DTOs.EmployeeLeave;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Exceptions;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Models.ApplyLeave;
using HIT.DAL.Repositories.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.EmployeeLeave
{
    public class EmployeeLeaveAllocationService : IEmployeeLeaveAllocationService
    {
        private readonly IEmployeeLeaveAllocationRepository _repository;
        private readonly ILeaveTypeRepository leaveTypeRepository;
        private readonly IAuthService _authService;
        private readonly ILogger<EmployeeLeaveAllocationService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmployeeLeaveAllocationService(
            IEmployeeLeaveAllocationRepository repository,
            ILogger<EmployeeLeaveAllocationService> logger,
            ILeaveTypeRepository neTypeRepository,
            IAuthService authService,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _authService = authService;
            _logger = logger;
            leaveTypeRepository = neTypeRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }


        private int GetCurrentCompanyId()
        {
            try
            {
                var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
                if (!companyId.HasValue)
                    throw new UnauthorizedAccessException("Company context missing");

                return companyId.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving CompanyId from token.");
                throw;
            }
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }



        // ================= CREATE =================
        public async Task<EmployeeLeaveAllocationResponse> CreateAllocationAsync(EmployeeLeaveAllocationRequest request)
        {
            if (request == null)
                throw new EmployeeLeaveAllocationException("Allocation request is missing. Please provide valid data.");

            try
            {
                var allocation = new EmployeeLeaveAllocation
                {
                    EmployeeId = request.EmployeeId,
                    LeaveTypeId = request.LeaveTypeId,
                    CompanyId = GetCurrentCompanyId(),
                    TotalLeavesAllocated = request.TotalLeavesAllocated,
                    LeavesTaken = request.LeavesTaken,
                    LeavesRemaining = request.LeavesRemaining,
                    Year = request.Year,
                    IsActive = request.IsActive,
                    CreatedBy = GetCurrentUserId(),
                    CreatedOn = DateTime.UtcNow
                };

                var created = await _repository.SaveOrUpdateAsync(allocation);

                _logger.LogInformation(
                    "Successfully created leave allocation for EmployeeId {EmployeeId}, Year {Year}, TotalLeaves {TotalLeaves}",
                    request.EmployeeId, request.Year, request.TotalLeavesAllocated
                );

                return MapToResponse(created);
            }
            catch (EmployeeLeaveAllocationException)
            {
                // Already user-friendly, rethrow
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to create leave allocation for EmployeeId {EmployeeId}, Year {Year}",
                    request.EmployeeId, request.Year
                );

                throw new EmployeeLeaveAllocationException(
                    "Unable to create leave allocation at this time. Please try again later.", ex
                );
            }
        }

        // ================= UPDATE =================
        public async Task<EmployeeLeaveAllocationResponse> UpdateAllocationAsync(EmployeeLeaveAllocationUpdateRequest request)
        {
            if (request == null)
                throw new EmployeeLeaveAllocationException("Allocation update request is missing.");
            int companyId = GetCurrentCompanyId();
            try
            {
                // 1️⃣ Fetch existing allocation
                var existingAllocation = await _repository.GetAllocationByIdAsync(request.AllocationId , companyId);
                if (existingAllocation == null)
                    throw new EmployeeLeaveAllocationException($"Allocation with ID {request.AllocationId} not found.");

                // 2️⃣ Map updated values but preserve CompanyId
                existingAllocation.EmployeeId = request.EmployeeId;
                existingAllocation.LeaveTypeId = request.LeaveTypeId;
                existingAllocation.TotalLeavesAllocated = request.TotalLeavesAllocated;
                existingAllocation.LeavesTaken = request.LeavesTaken;
                existingAllocation.LeavesRemaining = request.LeavesRemaining;
                existingAllocation.Year = request.Year;
                existingAllocation.IsActive = request.IsActive;
                existingAllocation.UpdatedBy = GetCurrentUserId();
                existingAllocation.UpdatedOn = DateTime.UtcNow;

                // 3️⃣ Save
                var updated = await _repository.SaveOrUpdateAsync(existingAllocation);

                _logger.LogInformation("Updated leave allocation {AllocationId} for EmployeeId {EmployeeId}",
                    request.AllocationId, request.EmployeeId);

                return MapToResponse(updated);
            }
            catch (EmployeeLeaveAllocationException)
            {
                // Already user-friendly
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update allocation {AllocationId}", request.AllocationId);
                throw new EmployeeLeaveAllocationException("Failed to update allocation.", ex);
            }
        }

        // ================= GET ALL =================
        public async Task<List<EmployeeLeaveAllocationResponse>> GetAllAllocationsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var allocations = await _repository.GetAllAllocationsAsync(companyId);

                if (allocations == null || !allocations.Any())
                {
                    // Throw exception when no data
                    throw new EmployeeLeaveAllocationException("No leave allocations found.");
                }

                return allocations.Select(MapToResponse).ToList();
            }
            catch (EmployeeLeaveAllocationException)
            {
                throw; // rethrow custom exception
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve all allocations");
                throw new EmployeeLeaveAllocationException("Failed to retrieve allocations.", ex);
            }
        }

        // ================= GET BY EMPLOYEE =================
        public async Task<List<EmployeeLeaveAllocationResponse>> GetAllocationsByEmployeeAsync(int employeeId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var allocations = await _repository.GetAllocationsByEmployeeAsync(employeeId , companyId);
                return allocations.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve allocations for EmployeeId {EmployeeId}", employeeId);
                throw new EmployeeLeaveAllocationException("Failed to retrieve allocations for employee.", ex);
            }
        }

        // ================= DELETE =================
        public async Task<bool> DeleteAllocationAsync(int allocationId)
        {
            try
            {
                var deleted = await _repository.DeleteAllocationAsync(allocationId);
                if (deleted)
                    _logger.LogInformation("Deleted leave allocation {AllocationId}", allocationId);
                return deleted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete allocation {AllocationId}", allocationId);
                throw new EmployeeLeaveAllocationException("Failed to delete allocation.", ex);
            }
        }

        public async Task<byte[]> ExportAllocationsToExcelAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // 1️⃣ Get all employees for mapping
                var employees = await _authService.GetAllEmployeeByCompanyIdAsync();
                var employeeDict = employees.ToDictionary(e => e.Id, e => e);

                // 2️⃣ Get all allocations
                var allocations = await _repository.GetAllAllocationsAsync(companyId);

                // 3️⃣ Map allocations to export DTO asynchronously
                var exportList = new List<EmployeeLeaveAllocationExportDto>();
                foreach (var a in allocations)
                {
                    employeeDict.TryGetValue(a.EmployeeId, out var emp);

                    exportList.Add(new EmployeeLeaveAllocationExportDto
                    {
                        EmployeeCode = emp?.EmployeeCode ?? "N/A",
                        EmployeeName = emp?.FullName ?? "N/A",
                        LeaveType = await GetLeaveTypeNameAsync(a.LeaveTypeId), // Await async method
                        TotalLeavesAllocated = a.TotalLeavesAllocated,
                        LeavesTaken = a.LeavesTaken,
                        LeavesRemaining = a.LeavesRemaining,
                        Year = a.Year,
                        IsActive = a.IsActive
                    });
                }

                // 4️⃣ Export to Excel (will write headers even if list is empty)
                return ExcelHelper.ExportToExcel(exportList, "LeaveAllocations");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to export leave allocations to Excel.");
                throw new EmployeeLeaveAllocationException(
                    "Unable to export leave allocations at this time. Please try again later.", ex
                );
            }
        }

        // Helper to convert LeaveTypeId to name
        private async Task<string> GetLeaveTypeNameAsync(int leaveTypeId)
        {
            int companyId = GetCurrentCompanyId();

            // Await the async method
            var leaveType = await leaveTypeRepository.GetLeaveTypeByIdAsync(leaveTypeId, companyId);

            return leaveType?.LeaveName ?? "Unknown";
        }
        public async Task<int> BulkAllocateLeavesAsync(List<EmployeeLeaveAllocationRequest> requests)
        {
            if (requests == null || !requests.Any())
                throw new ArgumentException("No allocations provided.");

            var companyId = GetCurrentCompanyId();
            var userId = GetCurrentUserId();

            var allocations = requests.Select(r => new EmployeeLeaveAllocation
            {
                EmployeeId = r.EmployeeId,
                LeaveTypeId = r.LeaveTypeId,
                CompanyId = companyId,
                TotalLeavesAllocated = r.TotalLeavesAllocated,
                LeavesTaken = r.LeavesTaken,
                LeavesRemaining = r.LeavesRemaining,
                Year = r.Year,
                IsActive = r.IsActive,
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow
            }).ToList();

            return await _repository.BulkInsertAsync(allocations);
        }
        // ================= EXCEL IMPORT =================
        public async Task<List<EmployeeLeaveAllocationResponse>> ImportAllocationsFromExcelAsync(Stream fileStream)
        {
            if (fileStream == null)
                throw new EmployeeLeaveAllocationException("Excel file is missing. Please upload a valid file.");

            var createdAllocations = new List<EmployeeLeaveAllocationResponse>();

            try
            {
                // 1️⃣ Read Excel rows as DTO
                var dtoList = ExcelHelper.ImportFromExcel<EmployeeLeaveAllocationImportDto>(fileStream);

                _logger.LogInformation("Starting import of {Count} leave allocations from Excel.", dtoList.Count);

                // 2️⃣ Get all employees and leave types for mapping
                var employees = await _authService.GetAllEmployeeByCompanyIdAsync();
                var employeeDict = employees
                    .Where(e => !string.IsNullOrWhiteSpace(e.EmployeeCode))
                    .ToDictionary(e => e.EmployeeCode.Trim(), e => e);

                var leaveTypes = await leaveTypeRepository.GetAllAsync(GetCurrentCompanyId());
                var leaveTypeDict = leaveTypes
                    .Where(l => !string.IsNullOrWhiteSpace(l.LeaveName))
                    .ToDictionary(l => l.LeaveName.Trim(), l => l.LeaveTypeId);

                int rowNumber = 1;
                foreach (var dto in dtoList)
                {
                    try
                    {
                        var employeeCode = dto.EmployeeCode?.Trim();
                        var leaveTypeName = dto.LeaveType?.Trim();

                        if (string.IsNullOrEmpty(employeeCode))
                        {
                            _logger.LogWarning("Row {Row}: EmployeeCode is empty, skipping.", rowNumber);
                            rowNumber++;
                            continue;
                        }

                        if (!employeeDict.TryGetValue(employeeCode, out var employee))
                        {
                            _logger.LogWarning("Row {Row}: EmployeeCode '{EmployeeCode}' not found, skipping.", rowNumber, employeeCode);
                            rowNumber++;
                            continue;
                        }

                        if (string.IsNullOrEmpty(leaveTypeName))
                        {
                            _logger.LogWarning("Row {Row}: LeaveTypeName is empty, skipping.", rowNumber);
                            rowNumber++;
                            continue;
                        }

                        if (!leaveTypeDict.TryGetValue(leaveTypeName, out var leaveTypeId))
                        {
                            _logger.LogWarning("Row {Row}: LeaveType '{LeaveTypeName}' not found, skipping.", rowNumber, leaveTypeName);
                            rowNumber++;
                            continue;
                        }

                        // 3️⃣ Map to actual allocation request
                        var allocationRequest = new EmployeeLeaveAllocationRequest
                        {
                            EmployeeId = employee.Id,
                            LeaveTypeId = leaveTypeId,
                            TotalLeavesAllocated = dto.TotalLeavesAllocated,
                            LeavesTaken = dto.LeavesTaken,
                            LeavesRemaining = dto.LeavesRemaining,
                            Year = dto.Year,
                            IsActive = dto.IsActive
                        };

                        // 4️⃣ Save to DB
                        var created = await CreateAllocationAsync(allocationRequest);
                        createdAllocations.Add(created);

                        _logger.LogInformation(
                            "✅ Row {Row}: Successfully imported allocation for EmployeeCode {EmployeeCode}, Year {Year}, TotalLeaves {TotalLeaves}",
                            rowNumber, employeeCode, dto.Year, dto.TotalLeavesAllocated
                        );
                    }
                    catch (EmployeeLeaveAllocationException ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "⚠️ Row {Row}: Failed to import allocation for EmployeeCode {EmployeeCode}, Year {Year} — {Message}",
                            rowNumber, dto.EmployeeCode, dto.Year, ex.Message
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "❌ Row {Row}: Unexpected error while importing allocation for EmployeeCode {EmployeeCode}, Year {Year}",
                            rowNumber, dto.EmployeeCode, dto.Year
                        );
                    }

                    rowNumber++;
                }

                _logger.LogInformation("Finished importing leave allocations. Total imported: {Count}", createdAllocations.Count);
                return createdAllocations;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import leave allocations from Excel.");
                throw new EmployeeLeaveAllocationException("Failed to import allocations. Please check the Excel file and try again.", ex);
            }
        }
        public async Task<int> GetRemainingLeavesAsync(int employeeId, int leaveTypeId, int year, int leavesToUse = 0)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                var allocations = await _repository.GetAllocationsByEmployeeAsync(employeeId , companyId);
                var allocation = allocations.FirstOrDefault(a => a.LeaveTypeId == leaveTypeId && a.Year == year);

                if (allocation == null)
                {
                    _logger.LogWarning("No allocation found for EmployeeId {EmployeeId}, LeaveTypeId {LeaveTypeId}, Year {Year}",
                        employeeId, leaveTypeId, year);
                    return 0; // No allocation exists
                }

                // If we're using some leaves, decrement the count
                if (leavesToUse > 0)
                {
                    if (allocation.LeavesRemaining < leavesToUse)
                        throw new InvalidOperationException($"Insufficient leave balance. You only have {allocation.LeavesRemaining} leave(s) remaining.");

                    allocation.LeavesRemaining -= leavesToUse;
                    allocation.UpdatedOn = DateTime.UtcNow;

                    await _repository.SaveOrUpdateAsync(allocation); // Update DB
                    _logger.LogInformation("Used {LeavesUsed} leave(s) for EmployeeId {EmployeeId}, LeaveTypeId {LeaveTypeId}", leavesToUse, employeeId, leaveTypeId);
                }

                return allocation.LeavesRemaining;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving remaining leaves for EmployeeId {EmployeeId}, LeaveTypeId {LeaveTypeId}, Year {Year}",
                    employeeId, leaveTypeId, year);
                throw new EmployeeLeaveAllocationException(
                    $"Unable to get remaining leaves for EmployeeId {employeeId}, LeaveTypeId {leaveTypeId}, Year {year}.", ex
                );
            }
        }

        // ================= HELPER =================
        private EmployeeLeaveAllocationResponse MapToResponse(EmployeeLeaveAllocation allocation)
        {
            return new EmployeeLeaveAllocationResponse
            {
                AllocationId = allocation.AllocationId,
                EmployeeId = allocation.EmployeeId,
                LeaveTypeId = allocation.LeaveTypeId,
                CompanyId = allocation.CompanyId,
                TotalLeavesAllocated = allocation.TotalLeavesAllocated,
                LeavesTaken = allocation.LeavesTaken,
                LeavesRemaining = allocation.LeavesRemaining,
                Year = allocation.Year,
                IsActive = allocation.IsActive,
                CreatedBy = allocation.CreatedBy,
                CreatedOn = allocation.CreatedOn,
                UpdatedBy = allocation.UpdatedBy,
                UpdatedOn = allocation.UpdatedOn
            };
        }
    }
}
