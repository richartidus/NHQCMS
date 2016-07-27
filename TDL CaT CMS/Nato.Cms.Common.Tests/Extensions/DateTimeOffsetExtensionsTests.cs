using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Extensions;

namespace Nato.Cms.Common.Tests.Extensions
{
    /// <summary>
    /// Unit tests for <see cref="DateTimeOffsetExtensions"/>.
    /// </summary>
    [TestClass]
    public class DateTimeOffsetExtensionsTests
    {
        /// <summary>
        /// Ensures that <see cref="DateTimeOffsetExtensions.GetUtcEndOfDay"/> returns the end of the day, regardless
        /// of the time in the object being extended.
        /// </summary>
        [TestMethod]
        public void GetUtcEndOfDay_WithTime_EndOfDay()
        {
            DateTimeOffset startOfDay = new DateTimeOffset(2016, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var expectedEndOfDayTime = startOfDay.AddDays(1).AddSeconds(-1);
            var dateTimes = new[]
            {
                startOfDay.AddHours(6),
                startOfDay.AddHours(10).AddMinutes(30),
                startOfDay.AddHours(20).AddMinutes(45).AddSeconds(45)
            };

            foreach (var dateTime in dateTimes)
            {
                var endOfDay = dateTime.GetUtcEndOfDay();
                Assert.AreEqual(expectedEndOfDayTime, endOfDay);
            }
        }

        /// <summary>
        /// Ensures that <see cref="DateTimeOffsetExtensions.GetUtcEndOfDay"/> returns the end of the day, regardless
        /// of the time zone of the time being provided (ensures that UTC is used in the method).
        /// </summary>
        [TestMethod]
        public void GetUtcEndOfDay_DifferentTimeZones_UtcEndOfDay()
        {
            var expectedTime = new DateTimeOffset(2016, 1, 1, 23, 59, 59, TimeZoneInfo.Utc.BaseUtcOffset);

            // Create local times. All these times should be the same as the time above when converted to UTC.
            var localTimes = new[]
            {
                // Los Angeles
                new DateTimeOffset(
                    2016,
                    1,
                    1,
                    15,
                    59,
                    59,
                    TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time").BaseUtcOffset),

                // New York
                new DateTimeOffset(
                    2016,
                    1,
                    1,
                    18,
                    59,
                    59,
                    TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time").BaseUtcOffset),

                // London
                new DateTimeOffset(
                    2016,
                    1,
                    1,
                    23,
                    59,
                    59,
                    TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time").BaseUtcOffset),

                // Paris
                new DateTimeOffset(
                    2016,
                    1,
                    2,
                    0,
                    59,
                    59,
                    TimeZoneInfo.FindSystemTimeZoneById("Romance Standard Time").BaseUtcOffset),

                // Tokyo
                new DateTimeOffset(
                    2016,
                    1,
                    2,
                    8,
                    59,
                    59,
                    TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time").BaseUtcOffset),

                // Melbourne
                new DateTimeOffset(
                    2016,
                    1,
                    2,
                    9,
                    59,
                    59,
                    TimeZoneInfo.FindSystemTimeZoneById("AUS Eastern Standard Time").BaseUtcOffset)
            };

            foreach (var localTime in localTimes)
            {
                Assert.AreEqual(expectedTime, localTime.GetUtcEndOfDay());
            }
        }
    }
}
