using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.ShiftMapping;
using HIT.Common.DTOs.Shift;
using HIT.Common.DTOs.ShiftMapping;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ShiftMapping;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ShiftMapping
{
    public class EmployeeShiftMappingService : IEmployeeShiftMappingService
    {
        private readonly IEmployeeShiftMappingRepository _repository;
        private readonly IEmployeeService _employeeService;
        private readonly IShiftService _shiftService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public EmployeeShiftMappingService(
            IEmployeeShiftMappingRepository repository,
            IEmployeeService employeeService,
            IShiftService shiftService,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _repository = repository;
            _employeeService = employeeService;
            _shiftService = shiftService;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<EmployeeShiftMappingResponse> AssignShiftAsync(EmployeeShiftMappingRequest dto)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var mappingId = await _repository.AssignShiftToEmployeeAsync(
                    dto.EmployeeId,
                    dto.ShiftId,
                    companyId,
                    userId,
                    dto.EffectiveFrom,
                    dto.EffectiveTo
                );

                var savedMapping = await _repository.GetByIdAsync(mappingId);
                if (savedMapping == null)
                    throw new Exception("Failed to save employee shift mapping");

                return MapToResponse(savedMapping);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AssignShiftAsync: {ex.Message}\n{ex.StackTrace}");
                throw; // rethrow for higher-level handling
            }
        }

        public async Task<EmployeeShiftMappingResponse?> GetByIdAsync(int id)
        {
            try
            {
                var mapping = await _repository.GetByIdAsync(id);
                if (mapping == null) return null;
                return MapToResponse(mapping);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByIdAsync: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeShiftMappingResponse>> GetByEmployeeAsync(int employeeId, DateTime? onDate = null)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var mappings = await _repository.GetByEmployeeAsync(employeeId, companyId, onDate);
                return mappings.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByEmployeeAsync: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeShiftMappingResponse>> GetAllAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var mappings = await _repository.GetAllAsync(companyId);
                return mappings.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllAsync: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        private EmployeeShiftMappingResponse MapToResponse(EmployeeShiftMapping mapping)
        {
            return new EmployeeShiftMappingResponse
            {
                EmployeeShiftMappingId = mapping.EmployeeShiftId,
                EmployeeId = mapping.EmployeeId,
                ShiftId = mapping.ShiftId,
                EffectiveFrom = mapping.EffectiveFrom,
                EffectiveTo = mapping.EffectiveTo,
                CompanyId = mapping.CompanyId
            };
        }


        public async Task<byte[]> ExportShiftMappingsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Load everything ONCE
                var mappings = await _repository.GetAllAsync(companyId);
                var employees = await _employeeService.GetAllAsync();
                var shifts = await _shiftService.GetAllShiftAsync();

                // Convert employees & shifts to lookup dictionaries
                var empLookup = employees.ToDictionary(e => e.Id, e => e);
                var shiftLookup = shifts.ToDictionary(s => s.Id, s => s);

                var exportList = new List<EmployeeShiftMappingExportDto>();

                foreach (var m in mappings)
                {
                    // Skip missing employees
                    if (!empLookup.TryGetValue(m.EmployeeId, out var emp))
                        continue;

                    // Skip missing shifts
                    if (!shiftLookup.TryGetValue(m.ShiftId, out var shift))
                        continue;

                    exportList.Add(new EmployeeShiftMappingExportDto
                    {
                        EmployeeCode = emp.EmployeeCode,
                        EmployeeName = emp.FullName,
                        ShiftName = shift.ShiftName,
                        EffectiveFrom = m.EffectiveFrom,
                        EffectiveTo = m.EffectiveTo
                    });
                }

                return ExcelHelper.ExportToExcel(exportList, "ShiftMappings");
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Failed to export shift mappings. Reason: {ex.Message}",
                    ex
                );
            }
        }


        public async Task<ShiftMappingImportResult> ImportShiftMappingsAsync(Stream fileStream)
        {
            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            var importedRows = ExcelHelper.ImportFromExcel<EmployeeShiftMappingImportDto>(fileStream);

            var employees = await _employeeService.GetAllAsync();
            var shifts = await _shiftService.GetAllShiftAsync();

            var result = new ShiftMappingImportResult
            {
                TotalRows = importedRows.Count
            };

            int rowNumber = 1;

            foreach (var row in importedRows)
            {
                rowNumber++;

                try
                {
                    var emp = employees.FirstOrDefault(e =>
                        e.EmployeeCode?.Trim()
                            .Equals(row.EmployeeCode?.Trim(), StringComparison.OrdinalIgnoreCase) == true);

                    if (emp == null)
                        throw new Exception($"EmployeeCode '{row.EmployeeCode}' not found.");

                    var shift = shifts.FirstOrDefault(s =>
                        s.ShiftName?.Trim()
                            .Equals(row.ShiftName?.Trim(), StringComparison.OrdinalIgnoreCase) == true);

                    if (shift == null)
                        throw new Exception($"Shift '{row.ShiftName}' not found.");

                    int mappingId = await _repository.AssignShiftToEmployeeAsync(
                        emp.Id,
                        shift.Id,
                        companyId,
                        userId,
                        row.EffectiveFrom,
                        row.EffectiveTo
                    );

                    var saved = await _repository.GetByIdAsync(mappingId);

                    result.ImportedMappings.Add(MapToResponse(saved));
                    result.ImportedRows++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add(new ShiftMappingImportError
                    {
                        RowNumber = rowNumber,
                        EmployeeCode = row.EmployeeCode,
                        Message = ex.Message
                    });
                }
            }

            return result;
        }
        public class ShiftMappingImportResult
        {
            public int TotalRows { get; set; }
            public int ImportedRows { get; set; }
            public int SkippedRows => Errors.Count;
            public List<EmployeeShiftMappingResponse> ImportedMappings { get; set; } = new();
            public List<ShiftMappingImportError> Errors { get; set; } = new();
        }

        public class ShiftMappingImportError
        {
            public int RowNumber { get; set; }
            public string EmployeeCode { get; set; }
            public string Message { get; set; }
        }
        // Helper method
        private bool TryParseDate(string input, string[] formats, out DateTime value)
        {
            return DateTime.TryParseExact(
                input,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out value
            );
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");
            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid");

            return userId;
        }
        public async Task<bool> CanMarkAttendanceAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId();
            var today = DateTime.UtcNow.Date;

            // Get today's shift for the employee
            var shiftMapping = (await _repository.GetByEmployeeAsync(employeeId, companyId, today))
                                .FirstOrDefault();

            if (shiftMapping == null)
                throw new Exception("No shift assigned for today.");

            // Define the allowed window (e.g., 30 minutes before shift start)
            var now = DateTime.UtcNow;
            var allowedStart = shiftMapping.EffectiveFrom.AddMinutes(-30); // 30 min early
            var allowedEnd = shiftMapping.EffectiveFrom.AddMinutes(15);    // 15 min late

            return now >= allowedStart && now <= allowedEnd;
        }
    }
}
