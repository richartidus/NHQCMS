using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Extensions;

namespace Nato.Cms.Common.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="DateTimeOffsetExtensions"/> class.
    /// </summary>
    [TestClass]
    public class DateTimeOffsetExtensionsTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentException"/> is thrown if the maximum minutes
        /// range is exceeded.
        /// </summary>
        [TestMethod]
        public void RoundDownMinutes_GivenLargeNumber_ThrowsArgumentException()
        {
            var dateTimeOffset = DateTimeOffset.UtcNow;
            try
            {
                dateTimeOffset.RoundDownMinutes(62);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("minutesRound", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentException"/> is thrown if the maximum minutes
        /// range is exceeded.
        /// </summary>
        [TestMethod]
        public void RoundDownMinutes_GivenSixty_ThrowsArgumentException()
        {
            var dateTimeOffset = DateTimeOffset.UtcNow;
            try
            {
                dateTimeOffset.RoundDownMinutes(60);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("minutesRound", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing 30 minutes returns the correct date time.
        /// </summary>
        [TestMethod]
        public void RoundDownMinutes_GivenDateTime_RoundsDown()
        {
            // Round down to the latest 30 minutes.
            const int minutesToRoundDownTo = 30;
            const int expectedMinutes = 30;
            const int expectedHours = 14;

            var dateTime = new DateTime(2016, 10, 30, 14, 34, 0, 0);
            var dateTimeOffset = new DateTimeOffset(dateTime);

            dateTimeOffset = dateTimeOffset.RoundDownMinutes(minutesToRoundDownTo);

            Assert.AreEqual(expectedMinutes, dateTimeOffset.Minute);
            Assert.AreEqual(expectedHours, dateTimeOffset.Hour);
        }

        /// <summary>
        /// Ensures that providing 1 minute returns the correct date time.
        /// </summary>
        [TestMethod]
        public void RoundDownMinutes_GivenDateTime1Minute_RoundsDown()
        {
            // Round down to the latest 5 minutes.
            const int minutesToRoundDownTo = 5;
            const int expectedMinutes = 30;
            const int expectedHours = 14;

            var dateTime = new DateTime(2016, 10, 30, 14, 34, 0, 0);
            var dateTimeOffset = new DateTimeOffset(dateTime);

            dateTimeOffset = dateTimeOffset.RoundDownMinutes(minutesToRoundDownTo);

            Assert.AreEqual(expectedMinutes, dateTimeOffset.Minute);
            Assert.AreEqual(expectedHours, dateTimeOffset.Hour);
        }

        /// <summary>
        /// Ensures that providing 30 minutes, with the current time minutes set to 0, returns the correct date time.
        /// </summary>
        [TestMethod]
        public void RoundDownMinutes_GivenDateTimeNoMinutes_RoundsDown()
        {
            // Round down to the latest 30 minutes.
            const int minutesToRoundDownTo = 30;
            const int expectedMinutes = 0;
            const int expectedHours = 14;

            var dateTime = new DateTime(2016, 10, 30, 14, 0, 0, 0);
            var dateTimeOffset = new DateTimeOffset(dateTime);

            dateTimeOffset = dateTimeOffset.RoundDownMinutes(minutesToRoundDownTo);

            Assert.AreEqual(expectedMinutes, dateTimeOffset.Minute);
            Assert.AreEqual(expectedHours, dateTimeOffset.Hour);
        }

        /// <summary>
        /// Ensures that providing 60 minutes returns the correct date time.
        /// </summary>
        [TestMethod]
        public void RoundDownMinutes_GivenHour_RoundsDown()
        {
            // Round down to the latest hour.
            const int minutesToRoundDownTo = 59;
            const int expectedMinutes = 59;
            const int expectedHours = 14;

            var dateTime = new DateTime(2016, 10, 30, 14, 59, 0, 0);
            var dateTimeOffset = new DateTimeOffset(dateTime);

            dateTimeOffset = dateTimeOffset.RoundDownMinutes(minutesToRoundDownTo);

            Assert.AreEqual(expectedMinutes, dateTimeOffset.Minute);
            Assert.AreEqual(expectedHours, dateTimeOffset.Hour);
        }
    }
}
