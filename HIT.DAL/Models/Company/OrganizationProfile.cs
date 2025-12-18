using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Company
{
    public class OrganizationProfile : AuditInfo
    {
        [Key]
        public int OrganizationProfileId { get; set; }

        [Required]
        public int CompanyId { get; set; }


        public int CompanyAddressId { get; set; }

        // Cloudinary URLs
        public string? OrgLogo { get; set; }
        public string? OrgHeaderImage { get; set; }
        public string? OrgFooterImage { get; set; }
        public string? OrgSignature { get; set; }

        [MaxLength(100)]
        public string? BusinessCountry { get; set; }

        [MaxLength(200)]
        public string? Industry { get; set; }

        [MaxLength(200)]
        public string? CompanyEmail { get; set; }

        // Navigation
        public CompanyMaster? Company { get; set; }
        public WorkLocation? WorkLocation { get; set; }
    }
}
