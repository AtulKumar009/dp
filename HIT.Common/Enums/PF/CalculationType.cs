using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums.PF
{
    public enum CalculationType
    {
        Percentage,  // PF = % of salary component
        Fixed   ,     // PF = fixed amount
               Balance,      // depends on another rule (e.g. ER PF = 12% - EPS)
        Excess        // only above ceiling (rare cases)
    }
}

