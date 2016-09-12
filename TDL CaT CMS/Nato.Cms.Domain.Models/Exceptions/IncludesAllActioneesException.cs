using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception thrown when an operation cannot be performed because <see cref="BaseActionItem.IncludeAllActionees"/>
    /// is set to true.
    /// </summary>
    public class IncludesAllActioneesException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IncludesAllActioneesException"/> class.
        /// </summary>
        public IncludesAllActioneesException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IncludesAllActioneesException"/> class.
        /// </summary>
        /// <param name="message">Description of why exception was thrown.</param>
        public IncludesAllActioneesException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IncludesAllActioneesException"/> class.
        /// </summary>
        /// <param name="message">Description of why exception was thrown.</param>
        /// <param name="inner">Exception that caused the exception.</param>
        public IncludesAllActioneesException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
