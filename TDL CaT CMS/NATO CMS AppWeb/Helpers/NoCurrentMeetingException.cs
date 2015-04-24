using System;

namespace Nato.Cms.App.Web.Helpers
{
    public class NoCurrentMeetingException : Exception
    {
        /// <summary>
        /// Thrown when there is no current meeting for a group.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public NoCurrentMeetingException(string message) : base(message) { }
    }
}