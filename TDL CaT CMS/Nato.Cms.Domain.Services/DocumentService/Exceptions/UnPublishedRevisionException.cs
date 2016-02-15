using System;

namespace Nato.Cms.App.Web.Models.Documents.Exceptions
{
    /// <summary>
    /// Exception thrown when a revision is unpublished
    /// </summary>
    public class UnPublishedRevisionException : Exception
    {
        public UnPublishedRevisionException()
        {
        }

        public UnPublishedRevisionException(string message)
            : base(message)
        {
        }
    }
}
