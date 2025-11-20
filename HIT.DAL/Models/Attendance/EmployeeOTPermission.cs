using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Attendance
{
    public class EmployeeOTPermission :AuditInfo
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public bool IsAllowed { get; set; } = false;
        public decimal? MaxOTHoursPerDay { get; set; }
     
    }
}
