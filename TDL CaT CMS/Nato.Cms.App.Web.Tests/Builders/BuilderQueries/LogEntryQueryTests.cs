using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.App.Web.Builders.Exceptions;

namespace Nato.Cms.App.Web.Tests.Builders.BuilderQueries
{
    /// <summary>
    /// Tests for the <see cref="LogEntryQuery"/> class.
    /// </summary>
    [TestClass]
    public class LogEntryQueryTests
    {
        /// <summary>
        /// Ensures that attempting to change the <see cref="LogEntryQuery.ToDate"/> value to
        /// a value earlier than the <see cref="LogEntryQuery.FromDate"/> value throws an
        /// <see cref="TimeComparisonException"/>
        /// </summary>
        [TestMethod]
        public void ToDate_GivenToDateEarlierThanFromDate_ThrowsArgumentException()
        {
            try
            {
                var query = new LogEntryQuery
                {
                    ToDate = DateTime.UtcNow.AddDays(-1),
                    FromDate = DateTime.UtcNow.AddDays(1)
                };

                query.Validate();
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
            try
            {
                var query = new LogEntryQuery
                {
                    FromDate = DateTime.UtcNow.AddDays(1)
                };

                query.Validate();
                Assert.Fail($"{nameof(TimeComparisonException)} not thrown.");
            }
            catch (TimeComparisonException exception)
            {
                Assert.AreEqual(nameof(LogEntryQuery.ToDate), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="TimeComparisonException"/> is thrown when the <see cref="LogEntryQuery.FromDate"/> value
        /// provided it is equal to the <see cref="LogEntryQuery.ToDate"/> property.
        /// </summary>
        [TestMethod]
        public void ByFromTime_ChangeTimeToBeTheSameThanToTime_ThrowsArgumentException()
        {
            try
            {
                var time = DateTime.UtcNow.AddHours(2);
                var query = new LogEntryQuery
                {
                    ToDate = time,
                    FromDate = time
                };

                query.Validate();
                Assert.Fail($"{nameof(TimeComparisonException)} not thrown.");
            }
            catch (TimeComparisonException ex)
            {
                Assert.AreEqual(nameof(LogEntryQuery.ToDate), ex.ParamName);
            }
        }
    }
}
