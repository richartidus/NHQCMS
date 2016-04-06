using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders.BuilderQueries;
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
        /// Ensure that the log entry is included within the filter if it is of the same date
        /// specified within the query.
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
        /// date specified within the query.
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
    }
}
