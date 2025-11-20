using HIT.DAL.Models.Base;
using HIT.DAL.Models.ShiftRelations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIT.DAL.Models.ShiftModles
{
    public class Shift : AuditInfo
    {
        public int Id { get; set; }
        public string ShiftName { get; set; }

        // Time only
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

        public List<DepartmentShift> DepartmentShifts { get; set; } = new();
        public int CompanyId  {get; set;}   
        public int CreateBy { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
