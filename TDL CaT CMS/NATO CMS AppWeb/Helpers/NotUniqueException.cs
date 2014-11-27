using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Exception thrown when a database field is not unique within the table.
    /// </summary>
    [Serializable]
    public class NotUniqueException : Exception
    {
        public NotUniqueException() { }
        public NotUniqueException(string message) : base(message) { }
        public NotUniqueException(string message, Exception inner) : base(message, inner) { }
        protected NotUniqueException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}