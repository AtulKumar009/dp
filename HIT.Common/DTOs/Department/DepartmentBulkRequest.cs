using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Department
{
    public class DepartmentBulkRequest
    {
        public List<DepartmentRequest> Departments { get; set; }
    }
}
