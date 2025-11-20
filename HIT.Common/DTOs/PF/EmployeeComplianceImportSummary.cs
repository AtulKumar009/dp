using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class EmployeeComplianceImportSummary
    {
        public int Total { get; set; }
        public int UpdatedPF { get; set; }
        public int UpdatedESI { get; set; }

        public List<string> Errors { get; set; } = new();
    }
}
