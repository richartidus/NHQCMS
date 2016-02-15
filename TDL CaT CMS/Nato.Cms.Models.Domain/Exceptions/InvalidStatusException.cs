using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown when an account status is in an invalid state for the attempted operation.
    /// </summary>
    [Serializable]
    public class InvalidStatusException : Exception
    {
        public InvalidStatusException()
        {
        }

        public InvalidStatusException(string message) : base(message)
        {
        }

        public InvalidStatusException(string message, Exception inner) : base(message, inner)
        {
        }

        protected InvalidStatusException(
            SerializationInfo info,
            StreamingContext context) : base(info, context)
        {
        }
    }
}
