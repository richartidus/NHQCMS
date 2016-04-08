using System;
using System.Collections.Generic;
using System.Linq;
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
        /// The default <see cref="FromDate"/> value for the query.
        /// </summary>
        private DateTime _fromDate = DateTime.UtcNow.Date;

        /// <summary>
        /// The default <see cref="ToDate"/> value for the query.
        /// </summary>
        private DateTime _toDate = DateTime.UtcNow.Date;

        /// <summary>
        /// The default <see cref="FromTime"/> value for the query.
        /// </summary>
        private TimeSpan _fromTime = GetDefaultFromTime();

        /// <summary>
        /// The default <see cref="ToTime"/> value for the query.
        /// </summary>
        private TimeSpan _toTime = DateTime.UtcNow.TimeOfDay;

        /// <summary>
        /// Gets or sets the starting date that the logs will be retrieved for.
        /// </summary>
        public DateTime FromDate
        {
            get
            {
                return _fromDate;
            }

            set
            {
                ValidateFromDate(value.Date);
                _fromDate = value.Date;
            }
        }

        /// <summary>
        /// Gets or sets the ending date that the logs will be retrieved for.
        /// </summary>
        public DateTime ToDate
        {
            get
            {
                return _toDate;
            }

            set
            {
                ValidateToDate(value.Date);
                _toDate = value.Date;
            }
        }

        /// <summary>
        /// Gets or sets the starting time that the logs will be retrieved for.
        /// </summary>
        public TimeSpan FromTime
        {
            get
            {
                return _fromTime;
            }

            set
            {
                ValidateFromTime(value);
                _fromTime = value;
            }
        }

        /// <summary>
        /// Gets or sets the ending time that the logs will be retrieved for.
        /// </summary>
        public TimeSpan ToTime
        {
            get
            {
                return _toTime;
            }

            set
            {
                ValidateToTime(value);
                _toTime = value;
            }
        }

        /// <summary>
        /// Gets or sets the types of log that the logs will be retrieved for.
        /// </summary>
        public IEnumerable<LogType> LogTypes { get; set; } = new List<LogType>();

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via a starting date value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        public bool ByFromDate(ILogEntry entry)
        {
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
            var filterBooking = false;
            if (FromTime != null)
            {
                var entryTime = entry.Time.TimeOfDay;
                filterBooking = FromTime <= entryTime;
            }

            return filterBooking;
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
        /// <param name="toDateValue">Value that has been provided as a new <see cref="ToDate"/> value.</param>
        /// <exception cref="ArgumentException">Thrown when the value is lesser than the <see cref="FromDate"/> value.</exception>
        private void ValidateToDate(DateTime toDateValue)
        {
            if (toDateValue < FromDate)
            {
                throw new ArgumentException(
                    $"{nameof(ToDate)} must be equal to or greater than {nameof(FromTime)}",
                    nameof(ToDate));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="FromDate"/> value.
        /// </summary>
        /// <param name="fromDateValue">Value that has been provided as a new <see cref="FromDate"/> value.</param>
        /// <exception cref="ArgumentException">Thrown when the value is greater than the <see cref="ToDate"/> value.</exception>
        private void ValidateFromDate(DateTime fromDateValue)
        {
            if (fromDateValue > ToDate)
            {
                throw new ArgumentException(
                    $"{nameof(ToDate)} must be equal to or greater than {nameof(FromTime)}",
                    nameof(FromDate));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="FromTime"/> value.
        /// </summary>
        /// <param name="fromTimeValue">Value that has been provided as a new <see cref="FromTime"/> value.</param>
        /// <exception cref="ArgumentException">Thrown when the value is greater or equal to the <see cref="ToTime"/> property.</exception>
        private void ValidateFromTime(TimeSpan fromTimeValue)
        {
            if (fromTimeValue >= ToTime)
            {
                throw new ArgumentException(
                    $"{nameof(ToTime)} must be greater than {nameof(FromTime)}",
                    nameof(FromTime));
            }
        }

        /// <summary>
        /// Validate a value that is being provided as a new <see cref="ToTime"/> value.
        /// </summary>
        /// <param name="toTimeValue">Value that has been provided as a new <see cref="ToTime"/> value.</param>
        /// <exception cref="ArgumentException">Thrown when the value is lesser or equal to the <see cref="FromTime"/> property.</exception>
        private void ValidateToTime(TimeSpan toTimeValue)
        {
            if (toTimeValue <= FromTime)
            {
                throw new ArgumentException(
                    $"{nameof(ToTime)} must be greater than {nameof(FromTime)}",
                    nameof(ToTime));
            }
        }
    }
}