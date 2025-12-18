using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Forms
{
    public class LetterMasterRequest
    {
        public int LetterId { get; set; }
        public string LetterType { get; set; } = string.Empty;
        public int EmployeeId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public int IssuedBy { get; set; }
        public DateTime IssueDate { get; set; }
        public string? PdfUrl { get; set; }
        public string? Description { get; set; }
        public string? Reason { get; set; }
        public string? CustomFieldsJson { get; set; }
    }
}
