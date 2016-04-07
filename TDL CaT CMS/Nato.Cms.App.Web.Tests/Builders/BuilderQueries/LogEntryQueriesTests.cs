using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Builders.BuilderQueries
{
    /// <summary>
    /// Tests for the <see cref="LogEntryQuery"/> class.
    /// </summary>
    [TestClass]
    public class LogEntryQueriesTests
    {
        /// <summary>
        /// Ensure that the log entry is included within the filter if it is of the same
        /// <see cref="LogEntryQuery.Date"/> specified within the query.
        /// </summary>
        [TestMethod]
        public void ByDate_GivenEntrySameAsDate_IncludesEntryInFilter()
        {
            var date = new DateTime(2016, 01, 03);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = date;

            var query = new LogEntryQuery();
            query.Date = date.AddHours(3);

            var isIncludedInDataSet = query.ByDate(mockLogEntry);

            Assert.IsTrue(isIncludedInDataSet);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if it is not of the same
        /// <see cref="LogEntryQuery.Date"/> specified within the query.
        /// </summary>
        [TestMethod]
        public void ByDate_GivenEntryDifferentToDate_ExcludesEntryInFilter()
        {
            var date = new DateTime(2016, 01, 03);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = date;

            var query = new LogEntryQuery();
            query.Date = date.AddDays(10);

            var isIncludedInDataset = query.ByDate(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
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
        /// Ensure that the log entry is included within the filter if it has the same error reference as the
        /// <see cref="LogEntryQuery.ErrorReference"/> specified in the query.
        /// </summary>
        [TestMethod]
        public void ByErrorReference_GivenEntrySameErrorReference_IncludesEntryInFilter()
        {
            var errorReference = Guid.NewGuid().ToString();
            var mockLogEntry = new LogEntry();
            mockLogEntry.ErrorReference = errorReference;

            var query = new LogEntryQuery();
            query.ErrorReference = errorReference;

            var isIncludedInDataset = query.ByErrorReference(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if it does not have the same error reference as the
        /// <see cref="LogEntryQuery.ErrorReference"/> specified in the query.
        /// </summary>
        [TestMethod]
        public void ByErrorReference_GivenEntryDifferentErrorReference_ExcludesEntryInFilter()
        {
            var errorReference = Guid.NewGuid().ToString();
            var mockLogEntry = new LogEntry();
            mockLogEntry.ErrorReference = errorReference;

            var query = new LogEntryQuery();
            query.ErrorReference = Guid.NewGuid().ToString();

            var isIncludedInDataset = query.ByErrorReference(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if the query contains a partial error reference value.
        /// </summary>
        [TestMethod]
        public void ByErrorReference_GivenEntrySubSearchString_IncludesEntryIfReferenceContains()
        {
            var errorReference = Guid.NewGuid().ToString();
            var mockLogEntry = new LogEntry();
            mockLogEntry.ErrorReference = errorReference;

            var query = new LogEntryQuery();
            query.ErrorReference = errorReference.Substring(1, 8);

            var isIncludedInDataset = query.ByErrorReference(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is before the <see cref="LogEntryQuery.FromTime"/>
        /// value specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_IncludesEntryIfBeforeToTime()
        {
            var queryToTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var entryTime = new DateTime(2016, 03, 01, 8, 30, 0);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = entryTime;

            var query = new LogEntryQuery();
            query.ToTime = queryToTime.TimeOfDay;

            var isIncludedInDataset = query.ByToTime(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if its entry time is after the
        /// <see cref="LogEntryQuery.FromTime"/> value specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_ExcludesEntryIfNotBeforeToTime()
        {
            var queryToTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var entryTime = new DateTime(2016, 03, 01, 12, 30, 0);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = entryTime;

            var query = new LogEntryQuery();
            query.ToTime = queryToTime.TimeOfDay;

            var isIncludedInDataset = query.ByToTime(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is equal to the
        /// <see cref="LogEntryQuery.ToTime"/> value specified within the query.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_IncludesEntryIfSameTime()
        {
            var queryToTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = queryToTime;

            var query = new LogEntryQuery();
            query.ToTime = queryToTime.TimeOfDay;

            var isIncludedInDataset = query.ByToTime(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is later than the
        /// <see cref="LogEntryQuery.FromTime"/> value.
        /// </summary>
        [TestMethod]
        public void ByFromTime_GivenEntry_IncludesEntryIfLater()
        {
            var queryFromTime = new DateTime(2016, 03, 01, 8, 10, 0);
            var logEntryFromTime = new DateTime(2016, 03, 01, 10, 10, 0);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = logEntryFromTime;

            var query = new LogEntryQuery();
            query.FromTime = queryFromTime.TimeOfDay;

            var isIncludedInDataset = query.ByFromTime(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if its entry time is earlier than the
        /// <see cref="LogEntryQuery.FromTime"/> value.
        /// </summary>
        [TestMethod]
        public void ByFromTime_GivenEntry_ExcludesEntryIfNotLater()
        {
            var queryFromTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var logEntryFromTime = new DateTime(2016, 03, 01, 8, 30, 0);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = logEntryFromTime;

            var query = new LogEntryQuery();
            query.FromTime = queryFromTime.TimeOfDay;

            var isIncludedInDataset = query.ByFromTime(mockLogEntry);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is the same as the
        /// <see cref="LogEntryQuery.FromTime"/> value.
        /// </summary>
        [TestMethod]
        public void ByFromTime_GivenEntry_IncludesEntryIfSameTime()
        {
            var queryFromTime = new DateTime(2016, 03, 01, 10, 0, 0);
            var mockLogEntry = new LogEntry();
            mockLogEntry.Time = queryFromTime;

            var query = new LogEntryQuery();
            query.FromTime = queryFromTime.TimeOfDay;

            var isIncludedInDataset = query.ByFromTime(mockLogEntry);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that a <see cref="ArgumentException"/> is thrown when the <see cref="LogEntryQuery.FromTime"/> value
        /// provided is greater than the <see cref="LogEntryQuery.ToTime"/> property.
        /// </summary>
        [TestMethod]
        public void ByFromTime_ChangeTimeToBeLargerThanToTime_ThrowsArgumentException()
        {
            var query = new LogEntryQuery();
            var fromTime = DateTime.UtcNow.AddHours(2);
            var toTime = DateTime.UtcNow.AddHours(1);
            try
            {
                query.FromTime = fromTime.TimeOfDay;
                query.ToTime = toTime.TimeOfDay;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual(nameof(LogEntryQuery.FromTime), ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="ArgumentException"/> is thrown when the <see cref="LogEntryQuery.FromTime"/> value
        /// provided it is equal to the <see cref="LogEntryQuery.ToTime"/> property.
        /// </summary>
        [TestMethod]
        public void ByFromTime_ChangeTimeToBeTheSameThanToTime_ThrowsArgumentException()
        {
            var query = new LogEntryQuery();
            var time = DateTime.UtcNow.AddHours(2);
            try
            {
                query.ToTime = time.TimeOfDay;
                query.FromTime = time.TimeOfDay;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual(nameof(LogEntryQuery.FromTime), ex.ParamName);
            }
        }
    }
}
