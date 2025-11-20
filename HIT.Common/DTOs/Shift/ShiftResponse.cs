using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Shift
{
    public class ShiftResponse
    {
        public int Id { get; set; }
        public string ShiftName { get; set; } = string.Empty;

        public TimeSpan ShiftStart { get; set; }
        public TimeSpan ShiftEnd { get; set; }

        public bool IsShiftMarginEnabled { get; set; }
        public TimeSpan? MarginBeforeShift { get; set; }
        public TimeSpan? MarginAfterShift { get; set; }

        public bool IsCoreHoursEnabled { get; set; }
        public TimeSpan? CoreStart { get; set; }
        public TimeSpan? CoreEnd { get; set; }

        public bool IsWeekendBasedOnLocation { get; set; }

        public bool HasShiftAllowance { get; set; }
        public decimal? ShiftAllowanceAmount { get; set; }

     

        public List<int> DepartmentIds { get; set; } = new();
        public int CompanyId { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateAt { get; set; }

        // Convenience
        public bool IsWeekend(DateTime date) => (int)date.DayOfWeek == 0 || (int)date.DayOfWeek == 6;
    }
}
