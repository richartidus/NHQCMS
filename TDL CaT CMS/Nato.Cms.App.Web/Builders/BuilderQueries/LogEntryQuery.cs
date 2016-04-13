using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Builders.Exceptions;
using Nato.Cms.Domain.Services.LogServices;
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
        public DateTime FromDate { get; set; } = DateTime.UtcNow.Date;

        /// <summary>
        /// Gets or sets the ending date that the logs will be retrieved for.
        /// </summary>
        public DateTime ToDate { get; set; } = DateTime.UtcNow.Date;

        /// <summary>
        /// Gets or sets the starting time that the logs will be retrieved for.
        /// </summary>
        public TimeSpan FromTime { get; set; } = GetDefaultFromTime();

        /// <summary>
        /// Gets or sets the ending time that the logs will be retrieved for.
        /// </summary>
        public TimeSpan ToTime { get; set; } = DateTime.UtcNow.TimeOfDay;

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
            return entry.Time.Date >= FromDate.Date;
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
            return entry.Time.Date <= ToDate.Date;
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
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via a starting time value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        public bool ByFromTime(ILogEntry entry)
        {
            ValidateFromTime();
            return FromTime <= entry.Time.TimeOfDay;
        }

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via an ending time value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        public bool ByToTime(ILogEntry entry)
        {
            ValidateToTime();
            return ToTime >= entry.Time.TimeOfDay;
        }

        /// <summary>
        /// Retrieve the default <see cref="FromTime"/> value.
        /// </summary>
        /// <returns>Default <see cref="FromTime"/> value.</returns>
        /// <remarks>Default time is -1 hour from the current time. If the hours property is less than 1,
        /// the time is set to 0:00:00.</remarks>
        private static TimeSpan GetDefaultFromTime()
        {
            var defaultFromTime = new TimeSpan(0, 0, 0);
            if (DateTime.UtcNow.TimeOfDay.Hours > 0)
            {
                defaultFromTime = new TimeSpan(
                    DateTime.UtcNow.Hour - 1,
                    DateTime.UtcNow.Minute,
                    DateTime.UtcNow.Second);
            }

            return defaultFromTime;
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="ToDate"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is lesser than the <see cref="FromDate"/> value.</exception>
        private void ValidateToDate()
        {
            if (ToDate < FromDate)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToDate)} must be equal to or greater than {nameof(FromTime)}",
                    nameof(ToDate));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="FromDate"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is greater than the <see cref="ToDate"/> value.</exception>
        private void ValidateFromDate()
        {
            if (FromDate > ToDate)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToDate)} must be equal to or greater than {nameof(FromTime)}",
                    nameof(FromDate));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="FromTime"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is greater or equal to the <see cref="ToTime"/> property.</exception>
        private void ValidateFromTime()
        {
            if (FromTime >= ToTime)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToTime)} must be greater than {nameof(FromTime)}",
                    nameof(FromTime));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="ToTime"/> value.
        /// </summary>
        /// <exception cref="TimeComparisonException">Thrown when the value is lesser or equal to the <see cref="FromTime"/> property.</exception>
        private void ValidateToTime()
        {
            if (ToTime <= FromTime)
            {
                throw new TimeComparisonException(
                    $"{nameof(ToTime)} must be greater than {nameof(FromTime)}",
                    nameof(ToTime));
            }
        }
    }
}