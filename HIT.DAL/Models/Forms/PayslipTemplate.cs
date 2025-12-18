using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms
{
    public class PayslipTemplate
    {
        [Key]
        public int TemplateId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public bool IsDefault { get; set; } = false;

        public string? ConfigJson { get; set; }

        public int CompanyId { get; set; }
    }
}