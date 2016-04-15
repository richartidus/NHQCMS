using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.App.Web.Builders.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Builders.BuilderQueries
{
    /// <summary>
    /// Tests for the <see cref="LogEntryQuery"/> class.
    /// </summary>
    [TestClass]
    public class LogEntryQueryTests
    {
        /// <summary>
        /// Ensure that the log entry is included within the filter if it is of the same
        /// <see cref="LogEntryQuery.FromDate"/> specified within the query.
        /// </summary>
        [TestMethod]
        public void ByFromDate_GivenEntrySameAsFromDate_IncludesEntryInFilter()
        {
            var date = DateTime.UtcNow;
            var mockLogEntry = new LogEntry();

            var query = new LogEntryQuery();
            query.ToDate = date.AddHours(10);
            query.FromDate = date.AddHours(-3);
            mockLogEntry.Time = query.FromDate;

            var isIncludedInDataSet = query.ByFromDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataSet);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if it is not of the same
        /// <see cref="LogEntryQuery.FromDate"/> specified within the query.
        /// </summary>
        [TestMethod]
        public void ByFromDate_GivenEntryDifferentToDate_ExcludesEntryInFilter()
        {
            var date = DateTime.UtcNow;
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = date;

            var query = new LogEntryQuery();
            query.ToDate = date.AddDays(10).AddHours(1);
            query.FromDate = date.AddDays(10);

            var isIncludedInDataset = query.ByFromDate(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensures that the log entry is included within the filter if it is of the same
        /// <see cref="LogEntryQuery.ToDate"/> specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToDate_GivenEntrySameAsToDate_IncludesEntryInFilter()
        {
            var date = DateTime.UtcNow;
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = date;
            var query = new LogEntryQuery
            {
                ToDate = date
            };

            var isIncludedInDataset = query.ByToDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensures that the log entry is excluded within the filter if it is after the
        /// <see cref="LogEntryQuery.ToDate"/> value.
        /// </summary>
        [TestMethod]
        public void ByToDate_GivenEntryAfterToDate_ExcludesEntryInFilter()
        {
            var date = DateTime.UtcNow;
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = date.AddDays(3);
            var query = new LogEntryQuery()
            {
                ToDate = date
            };

            var isIncludedInDataset = query.ByToDate(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensures that attempting to change the <see cref="LogEntryQuery.ToDate"/> value to
        /// a value earlier than the <see cref="LogEntryQuery.FromDate"/> value throws an
        /// <see cref="TimeComparisonException"/>
        /// </summary>
        [TestMethod]
        public void ToDate_GivenToDateEarlierThanFromDate_ThrowsArgumentException()
        {
            var logEntry = new LogEntry();
            try
            {
                var query = new LogEntryQuery()
                {
                    ToDate = DateTime.UtcNow.AddDays(-1),
                    FromDate = DateTime.UtcNow.AddDays(1)
                };

                query.ByToDate(logEntry);
                Assert.Fail($"{nameof(TimeComparisonException)} not thrown.");
            }
            catch (TimeComparisonException exception)
            {
                Assert.AreEqual(nameof(LogEntryQuery.ToDate), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that attempting to change the <see cref="LogEntryQuery.FromDate"/> value to
        /// a value later than the <see cref="LogEntryQuery.ToDate"/> value throws an
        /// <see cref="TimeComparisonException"/>
        /// </summary>
        [TestMethod]
        public void FromDate_GivenFromDateLaterThanToDate_ThrowsArgumentException()
        {
            var logEntry = new LogEntry();
            try
            {
                var query = new LogEntryQuery()
                {
                    FromDate = DateTime.UtcNow.AddDays(1)
                };
                query.ByFromDate(logEntry);

                Assert.Fail($"{nameof(TimeComparisonException)} not thrown.");
            }
            catch (TimeComparisonException exception)
            {
                Assert.AreEqual(nameof(LogEntryQuery.FromDate), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if it is included within the list
        /// of <see cref="LogEntryQuery.LogTypes"/> specified in the query.
        /// </summary>
        [TestMethod]
        public void ByErrorType_GivenEntryIncludedWithinErrorTypes_IncludesEntryInFilter()
        {
            var acceptedLogTypes = new List<LogType>
            {
                LogType.Info,
                LogType.Warn,
                LogType.Error
            };

            var mockLogEntry = new LogEntry();
            mockLogEntry.Level = "Info";

            var query = new LogEntryQuery();
            query.LogTypes = acceptedLogTypes;

            var isIncludedInDataset = query.ByErrorType(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if it is not included within
        /// the list of <see cref="LogEntryQuery.LogTypes"/> specified in the query.
        /// </summary>
        [TestMethod]
        public void ByErrorType_GivenEntryNotIncludedWithinErrorTypes_ExcludesEntryInFilter()
        {
            var acceptedLogtypes = new List<LogType>
            {
                LogType.Info,
                LogType.Warn,
                LogType.Error
            };

            var mockLogEntry = new LogEntry();
            mockLogEntry.Level = "Debug";

            var query = new LogEntryQuery();
            query.LogTypes = acceptedLogtypes;

            var isIncludedInDataset = query.ByErrorType(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is before the <see cref="LogEntryQuery.FromDate"/>
        /// value specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_IncludesEntryIfBeforeToTime()
        {
            var queryToTime = DateTime.UtcNow.AddHours(2);
            var entryTime = DateTime.UtcNow.AddHours(1);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = entryTime;

            var query = new LogEntryQuery();
            query.ToDate = queryToTime;

            var isIncludedInDataset = query.ByToDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if its entry time is after the
        /// <see cref="LogEntryQuery.FromDate"/> value specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_ExcludesEntryIfNotBeforeToTime()
        {
            var queryToTime = DateTime.UtcNow.AddHours(1);
            var entryTime = DateTime.UtcNow.AddHours(2);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = entryTime;

            var query = new LogEntryQuery();
            query.ToDate = queryToTime;

            var isIncludedInDataset = query.ByToDate(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is equal to the
        /// <see cref="LogEntryQuery.ToDate"/> value specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_IncludesEntryIfSameTime()
        {
            var queryToTime = DateTime.UtcNow.AddHours(1);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = queryToTime;

            var query = new LogEntryQuery();
            query.ToDate = queryToTime;

            var isIncludedInDataset = query.ByToDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is later than the
        /// <see cref="LogEntryQuery.ToDate"/> value.
        /// </summary>
        [TestMethod]
        public void ByFromTime_GivenEntry_IncludesEntryIfLater()
        {
            var queryFromTime = DateTime.UtcNow.AddHours(-2);
            var logEntryFromTime = DateTime.UtcNow.AddHours(-1);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = logEntryFromTime;

            var query = new LogEntryQuery();
            query.FromDate = queryFromTime;

            var isIncludedInDataset = query.ByFromDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if its entry time is earlier than the
        /// <see cref="LogEntryQuery.FromDate"/> value.
        /// </summary>
        [TestMethod]
        public void ByFromTime_GivenEntry_ExcludesEntryIfNotLater()
        {
            var queryFromTime = DateTime.UtcNow.AddHours(-1);
            var logEntryFromTime = DateTime.UtcNow.AddHours(-2);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = logEntryFromTime;

            var query = new LogEntryQuery();
            query.FromDate = queryFromTime;

            var isIncludedInDataset = query.ByFromDate(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is the same as the
        /// <see cref="LogEntryQuery.FromDate"/> value.
        /// </summary>
        [TestMethod]
        public void ByFromTime_GivenEntry_IncludesEntryIfSameTime()
        {
            var queryFromTime = DateTime.UtcNow.AddHours(-1);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = queryFromTime;

            var query = new LogEntryQuery();
            query.FromDate = queryFromTime;

            var isIncludedInDataset = query.ByFromDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that a <see cref="TimeComparisonException"/> is thrown when the <see cref="LogEntryQuery.FromDate"/> value
        /// provided is greater than the <see cref="LogEntryQuery.ToDate"/> property.
        /// </summary>
        [TestMethod]
        public void ByFromTime_ChangeTimeToBeLargerThanToTime_ThrowsArgumentException()
        {
            var query = new LogEntryQuery();
            var logEntry = new LogEntry();
            var fromTime = DateTime.UtcNow.AddHours(2);
            var toTime = DateTime.UtcNow.AddHours(1);
            try
            {
                query.FromDate = fromTime;
                query.ToDate = toTime;
                query.ByFromDate(logEntry);
                Assert.Fail($"{nameof(TimeComparisonException)} not thrown.");
            }
            catch (TimeComparisonException ex)
            {
                Assert.AreEqual(nameof(LogEntryQuery.FromDate), ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="TimeComparisonException"/> is thrown when the <see cref="LogEntryQuery.FromDate"/> value
        /// provided it is equal to the <see cref="LogEntryQuery.ToDate"/> property.
        /// </summary>
        [TestMethod]
        public void ByFromTime_ChangeTimeToBeTheSameThanToTime_ThrowsArgumentException()
        {
            var query = new LogEntryQuery();
            var logEntry = new LogEntry();
            var time = DateTime.UtcNow.AddHours(2);
            try
            {
                query.ToDate = time;
                query.FromDate = time;
                query.ByFromDate(logEntry);
                Assert.Fail($"{nameof(TimeComparisonException)} not thrown.");
            }
            catch (TimeComparisonException ex)
            {
                Assert.AreEqual(nameof(LogEntryQuery.FromDate), ex.ParamName);
            }
        }
    }
}
