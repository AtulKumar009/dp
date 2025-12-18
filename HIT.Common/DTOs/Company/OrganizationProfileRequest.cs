using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Company
{
    public class OrganizationProfileRequest
    {
        [Required]
        public int CompanyAddressId { get; set; }

        public IFormFile? OrgLogo { get; set; }
        public IFormFile? OrgHeaderImage { get; set; }
        public IFormFile? OrgFooterImage { get; set; }
        public IFormFile? OrgSignature { get; set; }

        [MaxLength(100)]
        public string? BusinessCountry { get; set; }

        [MaxLength(200)]
        public string? Industry { get; set; }

        [MaxLength(200)]
        public string? CompanyEmail { get; set; }
    }
}
