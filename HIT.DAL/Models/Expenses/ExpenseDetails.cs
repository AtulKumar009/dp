using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Expenses
{
    public class ExpenseDetails
    {
        public int ExpenseDetailsId { get; set; }

        // Link to the expense head
        public int HeaderId { get; set; }
        public string ExpenseDetailsName { get; set; } = string.Empty;

        // Date range
        public DateTime ExpenseDate { get; set; }
        public DateTime ExpenseLastDate { get; set; }

        // Amount and description
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;

        // File info
        public string FileName { get; set; } = string.Empty;  // name of uploaded file
        public string FilePath { get; set; } = string.Empty;  // server path or URL
        public string FileType { get; set; } = string.Empty;  // mime type like "image/png" or "application/pdf"
        public int StatusId { get; set; }
        // Metadata
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public List<int> CustomApproverIds { get; set; } = new List<int>();
        public string? MaxAllowedAmount { get; set; }
        public int? AllowedToUser { get; set; }
    }
}
