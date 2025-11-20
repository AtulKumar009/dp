using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Exceptions
{
    /// <summary>
    /// Custom exception for errors related to Employee Leave Allocation operations.
    /// </summary>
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
