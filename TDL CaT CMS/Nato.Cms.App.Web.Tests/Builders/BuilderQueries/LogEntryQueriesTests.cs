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
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.Time).Returns(date);

            var query = new LogEntryQuery();
            query.Date = date.AddHours(3);

            var isIncludedInDataSet = query.ByDate(mockLogEntry.Object);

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
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.Time).Returns(date);

            var query = new LogEntryQuery();
            query.Date = date.AddDays(10);

            var isIncludedInDataset = query.ByDate(mockLogEntry.Object);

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

            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.LogType).Returns(LogType.Info);

            var query = new LogEntryQuery();
            query.LogTypes = acceptedLogTypes;

            var isIncludedInDataset = query.ByErrorType(mockLogEntry.Object);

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

            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.LogType).Returns(LogType.Debug);

            var query = new LogEntryQuery();
            query.LogTypes = acceptedLogtypes;

            var isIncludedInDataset = query.ByErrorType(mockLogEntry.Object);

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
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.ErrorReference).Returns(errorReference);

            var query = new LogEntryQuery();
            query.ErrorReference = errorReference;

            var isIncludedInDataset = query.ByErrorReference(mockLogEntry.Object);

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
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.ErrorReference).Returns(errorReference);

            var query = new LogEntryQuery();
            query.ErrorReference = Guid.NewGuid().ToString();

            var isIncludedInDataset = query.ByErrorReference(mockLogEntry.Object);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if the query contains a partial error reference value.
        /// </summary>
        [TestMethod]
        public void ByErrorReference_GivenEntrySubSearchString_IncludesEntryIfReferenceContains()
        {
            var errorReference = Guid.NewGuid().ToString();
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.ErrorReference).Returns(errorReference);

            var query = new LogEntryQuery();
            query.ErrorReference = errorReference.Substring(1, 8);

            var isIncludedInDataset = query.ByErrorReference(mockLogEntry.Object);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is before the <see cref="LogEntryQuery.FromTime"/>
        /// value.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_IncludesEntryIfBeforeToTime()
        {
            var queryToTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var entryTime = new DateTime(2016, 03, 01, 8, 30, 0);
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.Time).Returns(entryTime);

            var query = new LogEntryQuery();
            query.ToTime = queryToTime.TimeOfDay;

            var isIncludedInDataset = query.ByToTime(mockLogEntry.Object);

            Assert.IsTrue(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is not included within the filter if its entry time is after the
        /// <see cref="LogEntryQuery.FromTime"/> value.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_ExcludesEntryIfNotBeforeToTime()
        {
            var queryToTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var entryTime = new DateTime(2016, 03, 01, 12, 30, 0);
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.Time).Returns(entryTime);

            var query = new LogEntryQuery();
            query.ToTime = queryToTime.TimeOfDay;

            var isIncludedInDataset = query.ByToTime(mockLogEntry.Object);

            Assert.IsFalse(isIncludedInDataset);
        }

        /// <summary>
        /// Ensure that the log entry is included within the filter if its entry time is equal to the
        /// <see cref="LogEntryQuery.ToTime"/> value.
        /// </summary>
        [TestMethod]
        public void ByToTime_GivenEntry_IncludesEntryIfSameTime()
        {
            var queryToTime = new DateTime(2016, 03, 01, 10, 30, 0);
            var mockLogEntry = new Mock<ILogEntry>();
            mockLogEntry.Setup(entry => entry.Time).Returns(queryToTime);

            var query = new LogEntryQuery();
            query.ToTime = queryToTime.TimeOfDay;

            var isIncludedInDataset = query.ByToTime(mockLogEntry.Object);

            Assert.IsTrue(isIncludedInDataset);
        }
    }
}
