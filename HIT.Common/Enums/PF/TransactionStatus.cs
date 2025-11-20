using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums.PF
{
    public enum TransactionStatus
    {
        Pending,    // Calculation done but not processed
        Processed,  // Successfully posted
        Failed      // Error during posting
    }
}
