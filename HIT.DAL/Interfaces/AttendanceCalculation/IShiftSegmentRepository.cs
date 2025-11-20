using HIT.DAL.Models.AttendanceCalculation;
using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.AttendanceCalculation
{
    public interface IShiftSegmentRepository
    {
        Task<int> CreateShiftSegmentAsync(ShiftSegment shiftSegment);
        Task<ShiftSegment> GetShiftSegmentByIdAsync(int segmentId ,  int companyId);
        Task<ShiftSegment> GetAllShiftSegmentAsync( int companyId);
        Task<List<ShiftSegment>> GetShiftSegmentsByAttendanceIdAsync(int AttendanceRecordId, int companyId);
        Task<IEnumerable<OTCalculation>> GetAllOTCalculationsByCompanyAsync(int companyId);








    }
}
