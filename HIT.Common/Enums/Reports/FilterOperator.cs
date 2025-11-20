using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums.Reports
{
    public enum FilterOperator
    {
        Equal,              // Exact match (=)
        NotEqual,           // Not equal (<>)
        GreaterThan,        // Greater than (>)
        LessThan,           // Less than (<)
        GreaterThanOrEqual, // >=
        LessThanOrEqual,    // <=
        Like,               // LIKE (partial/text match)
        In,                 // IN (multiple options)
        Between,            // BETWEEN (value ranges)
        IsNull,             // Null check
        IsNotNull           // Not-null check
    }

}
