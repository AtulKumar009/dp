using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class ComplianceTemplateExportModel
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string PFNumber { get; set; }
        public string IsPFOptOut { get; set; }
        public string PFSettingsId { get; set; }
        public string ESINumber { get; set; }
        public string ESIApplicable { get; set; }
        public string ESICoverageStart { get; set; }
    }
}
