using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class EmployeeComplianceImportRow
    {
        public string EmployeeCode { get; set; }
        public string PFNumber { get; set; }
        public bool? IsPFOpOut { get; set; }
        public int? PFSettingsId { get; set; }
        public string ESINumber { get; set; }
        public string ESIApplicableRaw { get; set; } // keep as string
        public bool? ESIApplicable { get; set; }
        public DateTime? ESICoverageStart { get; set; }

        private bool? ParseYesNoToBool(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            value = value.Trim().ToLower();
            return value switch
            {
                "yes" => true,
                "no" => false,
                "true" => true,
                "false" => false,
                _ => null
            };
        }
    }

}
