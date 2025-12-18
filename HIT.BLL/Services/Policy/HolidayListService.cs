using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Policy;
using HIT.Common.DTOs.Policy;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Models.Policy;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Policy
{
    public class HolidayListService : IHolidayListService
    {
        private readonly IHolidayListRepository _holidayRepo;
        private readonly IWorkLocationService _workLocationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public HolidayListService(
            IHolidayListRepository holidayRepo,
            IHttpContextAccessor httpContextAccessor,
            IWorkLocationService workLocationService,
            ITokenHelper tokenHelper)
        {
            _holidayRepo = holidayRepo;
            _httpContextAccessor = httpContextAccessor;
            _workLocationService = workLocationService;
            _tokenHelper = tokenHelper;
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
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }

        public async Task<int> CreateOrUpdateHolidayAsync(HolidayListMaster holiday)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                holiday.CompanyId = companyId;

                if (holiday.HolidayId > 0)
                {
                    var updated = await _holidayRepo.UpdateHolidayAsync(holiday);
                    return updated ? holiday.HolidayId : 0;
                }
                else
                {
                    return await _holidayRepo.AddHolidayAsync(holiday);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.CreateOrUpdateHolidayAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<List<HolidayListMaster>> GetAllHolidaysAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                return await _holidayRepo.GetAllHolidaysAsync(companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.GetAllHolidaysAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                return await _holidayRepo.GetHolidayByIdAsync(holidayId, companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.GetHolidayByIdAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<int> AddHolidayAsync(HolidayListMaster holiday)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                holiday.CompanyId = companyId;
                return await _holidayRepo.AddHolidayAsync(holiday);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.AddHolidayAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateHolidayAsync(HolidayListMaster holiday)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                holiday.CompanyId = companyId;
                return await _holidayRepo.UpdateHolidayAsync(holiday);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.UpdateHolidayAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteHolidayAsync(int holidayId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                return await _holidayRepo.DeleteHolidayAsync(holidayId, companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.DeleteHolidayAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<HolidayListMaster?> GetHolidayByDateAsync(DateTime holidayDate)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                return await _holidayRepo.GetHolidayByDateAsync(holidayDate, companyId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HolidayListService.GetHolidayByDateAsync] ERROR: {ex.Message}");
                throw;
            }
        }

        public async Task<byte[]> ExportHolidaysToExcelAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var holidays = await _holidayRepo.GetAllHolidaysAsync(companyId);

                // Fetch all work locations once
                var workLocations = await _workLocationService.GetAllAsync(); // returns WorkLocationResponse list

                var holidayDtos = holidays.Select(h =>
                {
                    var location = workLocations.FirstOrDefault(w => w.Id == h.WorkLocationId);
                    return new HolidayListDto
                    {
                        HolidayName = h.HolidayName,
                        HolidayDate = h.HolidayDate,
                        HolidayType = h.HolidayType,
                        IsOptional = h.IsOptional,
                        IsRecurring = h.IsRecurring,
                        WorkLocationName = location?.Name ?? string.Empty,
                        IsActive = h.IsActive,
                        IsRestricted = h.IsRestricted,
                        Description = h.Description
                    };
                }).ToList();

                return ExcelHelper.ExportToExcel(holidayDtos, "Holidays");
            }
            catch (Exception ex)
            {
                // Log the error if you have a logger
                // _logger.LogError(ex, "Error exporting holidays to Excel.");

                // Optionally rethrow or wrap in a custom exception
                throw new Exception("Failed to export holidays to Excel.", ex);
            }
        }
        public async Task<List<HolidayListMaster>> ImportHolidaysFromExcelAsync(Stream fileStream)
        {
            var resultList = new List<HolidayListMaster>();

            try
            {
                var importedDtos = ExcelHelper.ImportFromExcel<HolidayListDto>(fileStream);

                int companyId = GetCurrentCompanyId();
                var workLocations = await _workLocationService.GetAllAsync();

                foreach (var dto in importedDtos)
                {
                    var workLocation = workLocations
                        .FirstOrDefault(w => w.Name.Equals(dto.WorkLocationName, StringComparison.OrdinalIgnoreCase));

                    if (workLocation == null)
                        throw new Exception($"Work Location '{dto.WorkLocationName}' not found.");

                    var holiday = new HolidayListMaster
                    {
                        CompanyId = companyId,
                        HolidayName = dto.HolidayName,
                        HolidayDate = dto.HolidayDate,
                        HolidayType = dto.HolidayType,
                        IsOptional = dto.IsOptional,
                        IsRecurring = dto.IsRecurring,
                        WorkLocationId = workLocation.Id, // map name → ID
                        IsActive = dto.IsActive,
                        IsRestricted = dto.IsRestricted,
                        Description = dto.Description,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    await _holidayRepo.AddHolidayAsync(holiday);
                    resultList.Add(holiday);
                }
            }
            catch (Exception ex)
            {
                // Log the exception if you have a logger
                // _logger.LogError(ex, "Error importing holidays from Excel.");

                // Optionally rethrow or wrap in a custom exception
                throw new Exception("Failed to import holidays from Excel.", ex);
            }

            return resultList;
        }
    }
}
