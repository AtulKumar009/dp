using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums.ESI
{
    [Flags] // Use Flags if you want to allow multiple selections
    public enum ESIComponent
    {
        None = 0,
        Basic = 1 << 0,        // 1
        HRA = 1 << 1,          // 2
        Conveyance = 1 << 2,   // 4
        SpecialAllowance = 1 << 3, // 8
        Bonus = 1 << 4   ,
        DA = 7              // 16
    }

}
