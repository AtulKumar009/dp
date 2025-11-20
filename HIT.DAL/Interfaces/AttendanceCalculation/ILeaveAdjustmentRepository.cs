using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.AttendanceCalculation
{
    public interface ILeaveAdjustmentRepository
    {
        Task<int> CreateLeaveAdjustmentAsync(LeaveAdjustment leaveAdjustment);
        Task<LeaveAdjustment> GetLeaveAdjustmentByIdAsync(int adjustmentId , int companyId);
        Task<IEnumerable<LeaveAdjustment>> GetAllLeaveAdjustmentAsync(int companyId);

    }
}
