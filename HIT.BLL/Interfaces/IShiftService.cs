using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.DTOs.Shift;

namespace HIT.BLL.Interfaces
{
    public interface IShiftService
    {
        Task<int> CreateShiftAsync(ShiftRequest request);
        Task<bool> UpdateShiftAsync(int id, ShiftRequest request);
        Task<bool> DeleteShiftAsync(int id);
        Task<ShiftResponse?> GetShiftByIdAsync(int id);
        Task<List<ShiftResponse>> GetAllShiftAsync();

        Task<byte[]> ExportShiftAsync();
        Task<int[]> ImportShiftAsync(List<ShiftRequest> shifts);
        //Task<int?> GetShiftByIdAsync(object value);


        Task<int?> GetEmployeeShiftIdAsync(int employeeId, DateTime attendanceDate);
        Task<ShiftResponse?> GetShiftByEmployeeIdAsync(int employeeId);

    }
}
