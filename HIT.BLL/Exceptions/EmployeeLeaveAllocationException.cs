using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Exceptions
{
    public class EmployeeLeaveAllocationException : Exception
    {
        public EmployeeLeaveAllocationException()
        {
        }

        public EmployeeLeaveAllocationException(string message)
            : base(message)
        {
        }

        public EmployeeLeaveAllocationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
