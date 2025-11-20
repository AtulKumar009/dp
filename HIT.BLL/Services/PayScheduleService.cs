using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.PaySchedule;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services
{
    public class PayScheduleService : IPayScheduleService
    {
        private readonly IPayScheduleRepository _repo;
        private readonly IImportExportService<PaySchedule> _importExport;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public PayScheduleService(
            IPayScheduleRepository repo,
            IImportExportService<PaySchedule> importExport,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repo = repo;
            _importExport = importExport;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<int> CreateAsync(PayScheduleRequest request)
        {
            var model = MapToModel(request);
            return await _repo.CreateAsync(model);
        }

        public async Task<List<int>> CreateBulkAsync(PayScheduleBulkRequest request)
        {
            var ids = new List<int>();
            foreach (var schedule in request.PaySchedules)
            {
                var ps = MapToModel(schedule);
                var id = await _repo.CreateAsync(ps);
                ids.Add(id);
            }
            return ids;
        }

        public async Task<PayScheduleResponse?> GetByIdAsync(int id)
        {
            int companyId = GetCurrentCompanyId();
            Console.WriteLine($"🔍 Fetching PaySchedule with ID: {id} for CompanyId: {companyId}");
            var model = await _repo.GetByIdAsync(id);
            if (model == null || model.CompanyId != companyId) return null;
            return MapToResponse(model);
        }

        public async Task<List<PayScheduleResponse>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();
            Console.WriteLine($"🔍 Fetching PaySchedule for CompanyId: {companyId}");


            var list = await _repo.GetAllAsync(companyId);
            return list.Select(MapToResponse).ToList();
        }

        public async Task<bool> UpdateAsync(PayScheduleRequest request, int id)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var model = MapToModel(request);
            model.Id = id;
            model.UpdatedBy = userId;
            model.CompanyId = companyId;

            return await _repo.UpdateAsync(model);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int companyId = GetCurrentCompanyId();
            return await _repo.DeleteAsync(id, companyId);
        }
        /// <summary>
        /// Import PaySchedules from Excel, automatically injecting CompanyId and UserId.
        /// </summary>
        public async Task<int> ImportFromExcelAsync(IFormFile file, int? companyIdOverride = null, int? userIdOverride = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided or file is empty.");

            using var stream = file.OpenReadStream();
            Console.WriteLine($"📥 Starting Excel import: {file.FileName}");

            // Import data as strongly-typed List<PaySchedule>
            var importedData = await _importExport.ImportAsync(stream) as List<PaySchedule>;
            if (importedData == null || !importedData.Any())
                throw new InvalidOperationException("Imported data is empty or not a valid List<PaySchedule>.");

            // Determine CompanyId/UserId: either from override (background job) or HttpContext (API)
            int companyId = companyIdOverride ?? GetCurrentCompanyId();
            int userId = userIdOverride ?? GetCurrentUserId();

            int count = 0;

            foreach (var imported in importedData)
            {
                if (string.IsNullOrWhiteSpace(imported.Name))
                {
                    Console.WriteLine($"[WARN] Skipping empty row {count + 1}");
                    continue;
                }

                // Build a fresh model for DB insertion - IGNORE Excel system fields
                var model = new PaySchedule
                {
                    Name = imported.Name?.Trim(),
                    WorkWeekDays = imported.WorkWeekDays ?? new List<string>(),
                    SalaryBasedOn = imported.SalaryBasedOn?.Trim(),
                    OrganizationWorkingDays = imported.OrganizationWorkingDays,
                    PayOnType = imported.PayOnType?.Trim(),
                    SpecificPayDay = imported.SpecificPayDay,
                    FirstPayrollStartFrom = imported.FirstPayrollStartFrom,
                    PayFrequency = imported.PayFrequency?.Trim(),
                    CompanyId = companyId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = null,
                    UpdatedOn = null
                };

                // Debug log
                Console.WriteLine($"\n[DEBUG] Row {count + 1} ready for insert:");
                Console.WriteLine($"  Name: {model.Name}");
                Console.WriteLine($"  WorkWeekDays: {PrettyPrint(model.WorkWeekDays)}");
                Console.WriteLine($"  SalaryBasedOn: {model.SalaryBasedOn}");
                Console.WriteLine($"  CompanyId: {model.CompanyId}, CreatedBy: {model.CreatedBy}, CreatedOn: {model.CreatedOn}");

                try
                {
                    var id = await _repo.CreateAsync(model);
                    Console.WriteLine($"[DEBUG] Row {count + 1} INSERTED with ID: {id}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] Row {count + 1} FAILED: {ex.Message}");
                    throw;
                }

                count++;
            }

            Console.WriteLine($"✅ Successfully imported {count} rows.");
            return count;
        }

        // Helper to pretty-print lists
        private string PrettyPrint(IEnumerable<string>? list)
        {
            return list == null ? "null" : string.Join(", ", list);
        }

        public async Task<byte[]> ExportToExcelAsync()
        {
            int companyId = GetCurrentCompanyId();
            var list = await _repo.GetAllAsync(companyId);
            return await _importExport.ExportAsync(list);
        }

        // Helpers
        private PaySchedule MapToModel(PayScheduleRequest request)
        {
            return new PaySchedule
            {
                Name = request.Name,
                WorkWeekDays = request.WorkWeekDays,
                SalaryBasedOn = request.SalaryBasedOn,
                OrganizationWorkingDays = request.OrganizationWorkingDays,
                PayOnType = request.PayOnType,
                SpecificPayDay = request.SpecificPayDay,
                FirstPayrollStartFrom = request.FirstPayrollStartFrom,
                PayFrequency = request.PayFrequency,
                CompanyId = GetCurrentCompanyId(),
                CreatedBy = GetCurrentUserId(),
                CreatedOn = DateTime.UtcNow
            };
        }

        private PayScheduleResponse MapToResponse(PaySchedule model)
        {
            return new PayScheduleResponse
            {
                Id = model.Id,
                Name = model.Name,
                WorkWeekDays = model.WorkWeekDays,
                SalaryBasedOn = model.SalaryBasedOn,
                OrganizationWorkingDays = model.OrganizationWorkingDays,
                PayOnType = model.PayOnType,
                SpecificPayDay = model.SpecificPayDay,
                FirstPayrollStartFrom = model.FirstPayrollStartFrom,
                PayFrequency = model.PayFrequency,
                CompanyId = model.CompanyId,
                CreatedBy = model.CreatedBy
            };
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
            var claim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(claim, out var userId))
                throw new UnauthorizedAccessException("User ID claim missing or invalid.");

            return userId;
        }
    }
}
