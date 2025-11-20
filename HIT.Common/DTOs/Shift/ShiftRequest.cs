using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Shift
{
    public class ShiftRequest
    {
        [Required]
        public string ShiftName { get; set; }

        [Required]
        public TimeSpan ShiftStart { get; set; }

        [Required]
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
    }
}
