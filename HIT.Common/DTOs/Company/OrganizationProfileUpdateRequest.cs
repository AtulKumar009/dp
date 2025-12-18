using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Company
{
    public class OrganizationProfileUpdateRequest
    {
        public int? CompanyAddressId { get; set; }

        public IFormFile? OrgLogo { get; set; }
        public IFormFile? OrgHeaderImage { get; set; }
        public IFormFile? OrgFooterImage { get; set; }
        public IFormFile? OrgSignature { get; set; }

        public string? BusinessCountry { get; set; }
        public string? Industry { get; set; }
        public string? CompanyEmail { get; set; }
    }
}
