using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums
{
    [Flags]
    public enum PermissionFlags
    {
        None = 0,
        View = 1,
        Create = 2,
        Edit = 4,
        Delete = 8
    }
}
