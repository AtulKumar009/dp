using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Exceptions
{
    public class PolicyException : Exception
    {
        public int? StatusCode { get; set; }

        public PolicyException(string message, int? statusCode = null)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public PolicyException(string message, Exception innerException, int? statusCode = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
        }
    }
}
