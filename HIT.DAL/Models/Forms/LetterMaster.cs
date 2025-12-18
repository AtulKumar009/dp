using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms
{
    public class LetterMaster
    {
        [Key]
        public int LetterId { get; set; }

        [Required]
        [MaxLength(100)]
        public string LetterType { get; set; }

        public int? EmployeeId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CandidateName { get; set; }

        [Required]
        public int IssuedBy { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string PdfUrl { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        public string? CustomFieldsJson { get; set; }
        public int CompanyId { get; set; }
    }
}
