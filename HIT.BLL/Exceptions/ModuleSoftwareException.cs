using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Exceptions
{
    public class ModuleSoftwareException : Exception
    {
        public ModuleSoftwareException(string message)
            : base(message) { }

        public ModuleSoftwareException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
