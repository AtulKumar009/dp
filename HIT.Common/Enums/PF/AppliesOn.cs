using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums.PF
{
    public enum AppliesOn
    {
        Basic,        // Basic salary only
        Gross,        // Gross salary
        CustomFormula // Use JSON/DSL formula
    }
}
