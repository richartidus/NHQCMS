using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.SharePointIntegration.Exceptions
{
    public class MissingPropertyException : Exception
    {
        /// <summary>
        /// Thrown when a requested property does not exist.
        /// </summary>
        public MissingPropertyException(string message) : base(message) { }
    }
}
