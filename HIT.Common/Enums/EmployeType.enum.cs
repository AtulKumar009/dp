using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.Enums
{
    public enum EmployeeType
    {
        [Display(Name = "All")]
        All = 0,

        [Display(Name = "Active")]
        Active = 1,

        [Display(Name = "Incomplete")]
        Incomplete = 2,

        [Display(Name = "Portal Enabled")]
        PortalEnabled = 3
    }
}
