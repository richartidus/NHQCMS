using System;
using System.Runtime.Serialization;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Exception thrown when a database field is not unique within the table.
    /// </summary>
    [Serializable]
    public class NotUniqueException : Exception
    {
        public NotUniqueException()
        {
        }

        public NotUniqueException(string message)
            : base(message)
        {
        }

        public NotUniqueException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected NotUniqueException(
            SerializationInfo info, 
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
