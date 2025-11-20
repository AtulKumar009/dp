using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Expenses
{
    public class ExpenseStatusUpdateRequest
    {
        public int ExpenseDetailsId { get; set; }
        public int StatusId { get; set; }
    }
    
}
