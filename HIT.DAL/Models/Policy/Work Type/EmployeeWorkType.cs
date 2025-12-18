using HIT.DAL.Models.Base;
using System;

namespace HIT.DAL.Models.Policy.Work_Type
{
    public class EmployeeWorkType : AuditInfo
    {
        public int EmployeeWorkTypeId { get; set; }

        // 🔗 Relationships
        public int EmployeeId { get; set; }
        public int WorkTypeId { get; set; }
        public int CategoryId { get; set; }         // Add this
        public int WorkNatureId { get; set; }       // Add this
        public int EmploymentTypeId { get; set; }   // Add this

        // 📅 Track assignment history
        public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
        public DateTime? EffectiveTo { get; set; }

        // 🟢 Company + system fields
        public int CompanyId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
