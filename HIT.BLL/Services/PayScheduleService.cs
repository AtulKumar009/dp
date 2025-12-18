using DocumentFormat.OpenXml.Office2010.Excel;
using HIT.BLL.Interfaces;
using HIT.Common.DTOs.PaySchedule;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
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
            try
            {
                if (file == null || file.Length == 0)
                    throw new Exception("No file uploaded.");

                using var stream = file.OpenReadStream();

                List<PayScheduleExcelDTO> rows;

                try
                {
                    rows = ExcelHelper.ImportFromExcel<PayScheduleExcelDTO>(stream);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Excel Parsing Failed: {ex.Message}");
                    throw new Exception("Excel format is invalid. Please download the sample template and try again.");
                }

                if (rows == null || rows.Count == 0)
                    throw new Exception("Excel file is empty or invalid.");

                int companyId = companyIdOverride ?? GetCurrentCompanyId();
                int userId = userIdOverride ?? GetCurrentUserId();

                int inserted = 0;

                string[] dateFormats =
                {
            "dd-MM-yyyy HH:mm:ss",
            "dd/MM/yyyy HH:mm:ss",
            "MM-dd-yyyy HH:mm:ss",
            "MM/dd/yyyy HH:mm:ss",
            "dd-MM-yyyy",
            "dd/MM/yyyy",
            "MM-dd-yyyy",
            "MM/dd/yyyy"
        };

                foreach (var row in rows)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(row.Name))
                        {
                            Console.WriteLine("⚠ Skipped Row: Name cannot be empty");
                            continue;
                        }

                        // FIXED DATE PARSING
                        DateTime parsedDate;

                        if (!DateTime.TryParseExact(
                                row.FirstPayrollStartFrom,
                                dateFormats,
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.AllowWhiteSpaces,
                                out parsedDate))
                        {
                            Console.WriteLine($"❌ Invalid Date Format for row '{row.Name}', Value='{row.FirstPayrollStartFrom}'");
                            continue;
                        }

                        var model = new PaySchedule
                        {
                            Name = row.Name,
                            WorkWeekDays = (row.WorkWeekDays ?? "")
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList(),

                            SalaryBasedOn = row.SalaryBasedOn,
                            OrganizationWorkingDays = row.OrganizationWorkingDays,
                            PayOnType = row.PayOnType,
                            SpecificPayDay = row.SpecificPayDay,
                            FirstPayrollStartFrom = parsedDate,
                            PayFrequency = row.PayFrequency,
                            CompanyId = companyId,
                            CreatedBy = userId,
                            CreatedOn = DateTime.UtcNow
                        };

                        await _repo.CreateAsync(model);
                        inserted++;
                    }
                    catch (Exception exRow)
                    {
                        Console.WriteLine($"❌ Failed to import row '{row.Name}': {exRow.Message}");
                    }
                }

                return inserted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Import Failed: {ex.Message}");
                throw new Exception("Import failed. Check your Excel file and try again.");
            }
        }


        // Helper to pretty-print lists
        private string PrettyPrint(IEnumerable<string>? list)
        {
            return list == null ? "null" : string.Join(", ", list);
        }

        public async Task<byte[]> ExportToExcelAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var list = await _repo.GetAllAsync(companyId);

                if (list == null || !list.Any())
                    throw new Exception("No PaySchedule records found for export.");

                var dtoList = list.Select(x => new PayScheduleExcelDTO
                {
                    Name = x.Name,
                    WorkWeekDays = string.Join(", ", x.WorkWeekDays ?? new List<string>()),
                    SalaryBasedOn = x.SalaryBasedOn,
                    OrganizationWorkingDays = x.OrganizationWorkingDays,
                    PayOnType = x.PayOnType,
                    SpecificPayDay = x.SpecificPayDay,

                    // 🔥 FIXED: convert to stable string format
                    FirstPayrollStartFrom = x.FirstPayrollStartFrom.ToString("dd-MM-yyyy HH:mm:ss"),

                    PayFrequency = x.PayFrequency
                }).ToList();

                return ExcelHelper.ExportToExcel(dtoList);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Export Failed: {ex.Message}");
                throw new Exception("Export failed. Something cooked itself — try again.");
            }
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
