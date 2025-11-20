using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums.Reports
{
    public enum JoinType
    {
        Inner,      // Match in both tables
        Left,       // All from left, match from right
        Right,      // All from right, match from left
        Full        // All from both
    }

}
