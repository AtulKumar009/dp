using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class OTRateSlabAssignment
    {
        public int AssignmentId { get; set; }                  // PK
        public int OTRateSlabId { get; set; }                   // FK to OTRateSlabMaster

        // 🎯 Target Entity
        public string EntityType { get; set; }                  // EMPLOYEE / DEPARTMENT / SHIFT / LOCATION
        public int EntityId { get; set; }                       // ID from target table

        // ⏳ Validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        // 📌 Control & Priority
        public int? Priority { get; set; }                      // Higher value = higher priority
        public bool IsEnabled { get; set; }
        public bool IsDeleted { get; set; }
        public string? Notes { get; set; }                      // Reason for assignment

        // 🕵️ Audit Trail
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
