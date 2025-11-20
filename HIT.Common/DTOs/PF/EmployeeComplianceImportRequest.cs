using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class EmployeeComplianceImportRequest
    {
        public string EmployeeCode { get; set; }
        public string PFNumber { get; set; }
        public bool? IsPFOpOut { get; set; }
        public int? PFSettingsId { get; set; }

        public string ESINumber { get; set; }
        public bool? ESIApplicable { get; set; }
        public DateTime? ESICoverageStart { get; set; }
    }
}
