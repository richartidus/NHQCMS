using System;
using System.Collections.Generic;
using Nato.Cms.App.Web.Builders.Exceptions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Builders.BuilderQueries
{
    /// <summary>
    /// Represents a query for a <see cref="ILogEntry"/> data set.
    /// </summary>
    public class LogEntryQuery : ILogEntryQuery
    {
        /// <summary>
        /// Gets or sets the starting date that the logs will be retrieved for.
        /// </summary>
        public DateTime FromDate { get; set; } = DateTime.UtcNow.AddDays(-1);

        /// <summary>
        /// Gets or sets the ending date that the logs will be retrieved for.
        /// </summary>
        public DateTime ToDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the types of log that the logs will be retrieved for.
        /// </summary>
        public IEnumerable<LogType> LogTypes { get; set; }
            = new List<LogType> { LogType.Error, LogType.Fatal, LogType.Warn, LogType.Info };

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="ToDate"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is lesser than the <see cref="FromDate"/> value.</exception>
        public void Validate()
        {
            if (ToDate <= FromDate)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToDate)} must be greater than {nameof(FromDate)}",
                    nameof(ToDate));
            }
         }
    }
}