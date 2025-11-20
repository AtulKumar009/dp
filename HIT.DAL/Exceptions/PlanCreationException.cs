using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Exceptions
{
    public class PlanCreationException : Exception
    {
        public PlanCreationException() { }
        public PlanCreationException(string message) : base(message) { }
        public PlanCreationException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
