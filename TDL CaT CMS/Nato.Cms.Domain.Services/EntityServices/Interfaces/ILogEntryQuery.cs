using System;
using System.Collections.Generic;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Represents a query object for retrieving log entries.
    /// </summary>
    public interface ILogEntryQuery
    {
        /// <summary>
        /// Gets or sets the starting date that the logs will be retrieved for.
        /// </summary>
        DateTime FromDate { get; set; }

        /// <summary>
        /// Gets or sets the ending date that the logs will be retrieved for.
        /// </summary>
        DateTime ToDate { get; set; }

        /// <summary>
        /// Gets or sets the types of log that the logs will be retrieved for.
        /// </summary>
        IEnumerable<LogType> LogTypes { get; set; }

        /// <summary>
        /// Validate any values set.
        /// </summary>
        void Validate();
    }
}
