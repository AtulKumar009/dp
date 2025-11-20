using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace HIT.Common.DTOs.Expenses
{
    public class ExpenseDetailsRequest
    {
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
        public IFormFile? File { get; set; }  // << Add this
       

        // Custom approvers
        public List<int>? CustomApproverIds { get; set; }
    }
}
