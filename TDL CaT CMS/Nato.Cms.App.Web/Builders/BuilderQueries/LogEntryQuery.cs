using System;
using System.Collections.Generic;
using System.Linq;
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
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via a starting date value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        public bool ByFromDate(ILogEntry entry)
        {
            ValidateFromDate();
            return entry.Time >= FromDate;
        }

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via an ending date value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        public bool ByToDate(ILogEntry entry)
        {
            ValidateToDate();
            return entry.Time <= ToDate;
        }

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via an error type value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        public bool ByErrorType(ILogEntry entry)
        {
            var filterBooking = false;
            if (LogTypes != null)
            {
                filterBooking = LogTypes.Contains(entry.LogType);
            }

            return filterBooking;
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="ToDate"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is lesser than the <see cref="FromDate"/> value.</exception>
        private void ValidateToDate()
        {
            if (ToDate <= FromDate)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToDate)} must be greater than {nameof(FromDate)}",
                    nameof(ToDate));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="FromDate"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is greater than the <see cref="ToDate"/> value.</exception>
        private void ValidateFromDate()
        {
            if (FromDate >= ToDate)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToDate)} must be greater than {nameof(FromDate)}",
                    nameof(FromDate));
            }
        }
    }
}