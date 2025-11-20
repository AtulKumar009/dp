using HIT.DAL.Models.Policy;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy
{
    public interface IHolidayListRepository
    {
        Task<List<HolidayListMaster>> GetAllHolidaysAsync(int companyId);
        Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId, int companyId);
        Task<int> AddHolidayAsync(HolidayListMaster holiday);
        Task<bool> UpdateHolidayAsync(HolidayListMaster holiday);
        Task<bool> DeleteHolidayAsync(int holidayId, int companyId);
        Task<HolidayListMaster?> GetHolidayByDateAsync(DateTime holidayDate, int companyId);
    }
}
