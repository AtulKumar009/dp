using HIT.Common.DTOs.WorkLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Company
{
    public class OrganizationProfileFullResponse
    {
        public int OrganizationProfileId { get; set; }
        public string OrgLogo { get; set; }
        public string OrgHeaderImage { get; set; }
        public string OrgFooterImage { get; set; }
        public string OrgSignature { get; set; }
        public string CompanyEmail { get; set; }

        public int CompanyId { get; set; }
        public int CompanyAddressId { get; set; }

        public CompanyMasterResponse Company { get; set; }
        public WorkLocationResponse WorkLocation { get; set; }
    }
}
