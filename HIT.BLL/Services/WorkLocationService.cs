using HIT.BLL.Interfaces;
using HIT.Common.DTOs.WorkLocation;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.IO;

namespace HIT.BLL.Services
{
    public class WorkLocationService : IWorkLocationService
    {
        private readonly IWorkLocationRepository _repo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public WorkLocationService(IWorkLocationRepository repo, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _repo = repo;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<WorkLocationResponse?> CreateAsync(WorkLocationRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();

                var location = new WorkLocation
                {
                    Name = request.Name,
                    AddressLine1 = request.AddressLine1,
                    AddressLine2 = request.AddressLine2,
                    State = request.State,
                    City = request.City,
                    PinCode = request.PinCode,
                    CompanyId = companyId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                if (await _repo.GetDuplicateAsync(location) != null) return null;

                int id = await _repo.CreateAsync(location);
                var created = await _repo.GetByIdAsync(id);

                return created == null ? null : MapToResponse(created);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating WorkLocation", ex);
            }
        }

        public async Task<bool> UpdateAsync(int id, WorkLocationRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();

                var location = new WorkLocation
                {
                    Name = request.Name,
                    AddressLine1 = request.AddressLine1,
                    AddressLine2 = request.AddressLine2,
                    State = request.State,
                    City = request.City,
                    PinCode = request.PinCode,
                    CompanyId = companyId,
                    UpdatedAt = DateTime.UtcNow,
                    UpdatedBy = userId
                };

                return await _repo.UpdateAsync(id, location);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating WorkLocation with Id {id}", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                return await _repo.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting WorkLocation with Id {id}", ex);
            }
        }

        public async Task<WorkLocationResponse?> GetByIdAsync(int id, int companyId)
        {
            try
            {
                var loc = await _repo.GetByIdAsync(id);
                if (loc == null || loc.CompanyId != companyId) return null;
                return MapToResponse(loc);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching WorkLocation with Id {id}", ex);
            }
        }

        public async Task<List<WorkLocationResponse>> GetAllAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var list = await _repo.GetAllAsync(companyId);
                return list.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching WorkLocations for CompanyId ", ex);
            }
        }

        public async Task<byte[]> ExportToExcelAsync(int companyId)
        {
            try
            {
                var list = await GetAllAsync();
                return ExcelHelper.ExportToExcel(list, "WorkLocations");
            }
            catch (Exception ex)
            {
                throw new Exception("Error exporting WorkLocations to Excel", ex);
            }
        }

        public async Task<WorkLocationImportResult> ImportFromExcelAsync(Stream fileStream, int companyId)
        {
            try
            {
                var imported = ExcelHelper.ImportFromExcel<WorkLocationResponse>(fileStream);
                var existing = await _repo.GetAllAsync(companyId);
                var userId = GetCurrentUserId();

                var toInsert = new List<WorkLocation>();
                var skipped = new List<string>();

                foreach (var loc in imported)
                {
                    if (existing.Any(e => e.Name.Equals(loc.Name, StringComparison.OrdinalIgnoreCase) &&
                                          e.AddressLine1.Equals(loc.AddressLine1, StringComparison.OrdinalIgnoreCase)))
                    {
                        skipped.Add(loc.Name);
                        continue;
                    }

                    toInsert.Add(new WorkLocation
                    {
                        Name = loc.Name,
                        AddressLine1 = loc.AddressLine1,
                        AddressLine2 = loc.AddressLine2,
                        City = loc.City,
                        State = loc.State,
                        PinCode = loc.PinCode,
                        CompanyId = companyId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId
                    });
                }

                foreach (var loc in toInsert)
                {
                    await _repo.CreateAsync(loc);
                }

                return new WorkLocationImportResult
                {
                    InsertedCount = toInsert.Count,
                    SkippedDuplicates = skipped
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error importing WorkLocations from Excel", ex);
            }
        }

        public int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue) throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.Claims
                              .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found or invalid.");
            return userId;
        }

        private WorkLocationResponse MapToResponse(WorkLocation loc)
        {
            return new WorkLocationResponse
            {
                Id = loc.Id,
                Name = loc.Name,
                AddressLine1 = loc.AddressLine1,
                AddressLine2 = loc.AddressLine2,
                State = loc.State,
                City = loc.City,
                PinCode = loc.PinCode,
                CompanyId = loc.CompanyId
            };
        }
    }
}
