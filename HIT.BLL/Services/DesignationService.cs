using HIT.BLL.Interfaces;
using HIT.Common.DTOs.Designation;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class DesignationService : IDesignationService
    {
        private readonly IDesignationRepository _repo;
        private readonly ITokenHelper _tokenHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DesignationService(
            IDesignationRepository repo,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repo = repo;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<int> CreateAsync(DesignationRequest request)
        {
            int companyId = GetCurrentCompanyId();
            var designation = new Designation
            {
                Title = request.Title,
                Level = request.Level,
                CompanyId = companyId
            };
            return await _repo.CreateAsync(designation);
        }

        public async Task<bool> UpdateAsync(int id, DesignationRequest request)
        {
            int companyId = GetCurrentCompanyId();
            var designation = new Designation
            {
                Title = request.Title,
                Level = request.Level,
                CompanyId = companyId
            };
            return await _repo.UpdateAsync(id, designation);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<DesignationResponse?> GetByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return null;

            // Optionally verify CompanyId to prevent cross-company access
            if (d.CompanyId != GetCurrentCompanyId())
                throw new UnauthorizedAccessException("Access denied to this designation");

            return new DesignationResponse
            {
                Id = d.Id,
                Title = d.Title,
                Level = d.Level
            };
        }

        public async Task<List<DesignationResponse>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();
            var list = await _repo.GetAllAsync(companyId);

            return list.Select(d => new DesignationResponse
            {
                Id = d.Id,
                Title = d.Title,
                Level = d.Level
            }).ToList();
        }

        public async Task<int[]> BulkInsertAsync(List<DesignationRequest> requests)
        {
            int companyId = GetCurrentCompanyId();
            var data = requests.Select(r => new Designation
            {
                Title = r.Title,
                Level = r.Level,
                CompanyId = companyId
            }).ToList();

            return await _repo.BulkInsertAsync(data);
        }

        public async Task<DesignationImportResult> ImportWithSummaryAsync(List<DesignationRequest> requests)
        {
            int companyId = GetCurrentCompanyId();
            var existing = await _repo.GetAllAsync(companyId);

            var toInsert = new List<Designation>();
            var skipped = new List<string>();

            foreach (var req in requests)
            {
                bool isDuplicate = existing.Any(e =>
                    e.Title.Trim().Equals(req.Title.Trim(), StringComparison.OrdinalIgnoreCase));

                if (isDuplicate)
                {
                    skipped.Add(req.Title);
                    continue;
                }

                toInsert.Add(new Designation
                {
                    Title = req.Title,
                    Level = req.Level,
                    CompanyId = companyId
                });
            }

            var insertedIds = await _repo.BulkInsertAsync(toInsert);

            return new DesignationImportResult
            {
                InsertedIds = insertedIds,
                SkippedDuplicates = skipped
            };
        }

        public async Task<MemoryStream> ExportToExcelAsync(List<DesignationResponse> data)
        {
            var bytes = await ExportToExcelBytesAsync(data);
            return new MemoryStream(bytes);
        }

        public async Task<byte[]> ExportToExcelBytesAsync(List<DesignationResponse> data)
        {
            return ExcelHelper.ExportToExcel(data, "Designations");
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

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
    }
}
