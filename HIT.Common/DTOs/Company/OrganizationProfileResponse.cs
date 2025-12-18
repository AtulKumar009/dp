using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Company
{
    public class OrganizationProfileResponse
    {
        public int OrganizationProfileId { get; set; }

        public int CompanyId { get; set; }
        public int CompanyAddressId { get; set; }

        public string OrgLogo { get; set; } = string.Empty;
        public string OrgHeaderImage { get; set; } = string.Empty;
        public string OrgFooterImage { get; set; } = string.Empty;
        public string OrgSignature { get; set; } = string.Empty;

        public string BusinessCountry { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string CompanyEmail { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty; // fetched from CompanyMaster
        public string WorkLocationName { get; set; } = string.Empty; // optional: fetched from WorkLocation
        public string WorkLocationAddress { get; set; } = string.Empty; // optional: for convenience
        public DateTime CreatedAt { get; set; }
    }
}
