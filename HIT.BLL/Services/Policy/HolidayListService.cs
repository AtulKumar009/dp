using HIT.BLL.Interfaces.Policy;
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
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public HolidayListService(
            IHolidayListRepository holidayRepo,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _holidayRepo = holidayRepo;
            _httpContextAccessor = httpContextAccessor;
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
    }
}
