using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class EmployeeLeavePolicyAllocation : AuditInfo
    {
        [Key]
        public int AllocationId { get; set; }

        // Employee reference
        public int EmployeeId { get; set; }

        // Leave Policy reference
        public int LeavePolicyId { get; set; }

        public DateTime AllocatedOn { get; set; } = DateTime.UtcNow;

        public DateTime? EffectiveFrom { get; set; } // Optional override from policy
        public DateTime? EffectiveTo { get; set; } // Optional override from policy

        public bool IsActive { get; set; } = true;
        public int CompanyId { get; set; }
    }

}
