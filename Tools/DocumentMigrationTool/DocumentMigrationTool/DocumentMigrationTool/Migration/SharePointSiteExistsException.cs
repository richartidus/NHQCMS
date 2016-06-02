using System;
using System.Runtime.Serialization;

namespace DocumentMigrationTool.Migration
{
    [Serializable]
    internal class SharePointSiteExistsException : Exception
    {
        public SharePointSiteExistsException()
        {
        }

        public SharePointSiteExistsException(string message) : base(message)
        {
        }

        public SharePointSiteExistsException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected SharePointSiteExistsException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}