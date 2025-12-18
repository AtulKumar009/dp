using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Exceptions
{
    public class EmployeeAllocationException : Exception
    {
        public EmployeeAllocationException(string message) : base(message) { }
    }
}
