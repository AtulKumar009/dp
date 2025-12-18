using HIT.DAL.Models.Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Policy
{
    public interface IHolidayListService
    {
        Task<List<HolidayListMaster>> GetAllHolidaysAsync();
        Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId);
        Task<int> AddHolidayAsync(HolidayListMaster holiday);
        Task<bool> UpdateHolidayAsync(HolidayListMaster holiday);
        Task<bool> DeleteHolidayAsync(int holidayId);
        Task<int> CreateOrUpdateHolidayAsync(HolidayListMaster holiday);
       // Task<HolidayListMaster> GetHolidayByDateAsync(DateTime date);
        
        Task<HolidayListMaster?> GetHolidayByDateAsync(DateTime holidayDate);
        Task<List<HolidayListMaster>> ImportHolidaysFromExcelAsync(Stream fileStream);
        Task<byte[]> ExportHolidaysToExcelAsync();
    }
}
