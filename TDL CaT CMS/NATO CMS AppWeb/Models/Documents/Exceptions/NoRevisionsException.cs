using System;

namespace Nato.Cms.App.Web.Models.Documents.Exceptions
{
    /// <summary>
    /// Exception thrown when a document contains no revisions.
    /// </summary>
    public class NoRevisionsException : Exception
    {
        public NoRevisionsException()
        {
        }

        public NoRevisionsException(string message)
            : base(message)
        {
        }
    }
}
