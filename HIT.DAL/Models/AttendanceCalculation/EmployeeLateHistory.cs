using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class EmployeeLateHistory
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime LateDate { get; set; }
        public int LateMinutes { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
