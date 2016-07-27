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
        /// Ensures that <see cref="DateTimeOffsetExtensions.GetEndOfDay"/> returns the end of the day, regardless of
        /// the time in the object being extended.
        /// </summary>
        [TestMethod]
        public void GetEndOfDay_WithTime_ReturnsEndOfDay()
        {
            DateTimeOffset startOfDay = DateTimeOffset.UtcNow.Date;
            var expectedEndOfDayTime = startOfDay.AddDays(1).AddTicks(-1);
            var dateTimes = new[]
            {
                startOfDay.AddHours(6),
                startOfDay.AddHours(10).AddMinutes(30),
                startOfDay.AddHours(20).AddMinutes(45).AddSeconds(45)
            };

            foreach (var dateTime in dateTimes)
            {
                var endOfDay = dateTime.GetEndOfDay();
                Assert.AreEqual(expectedEndOfDayTime, endOfDay);
            }
        }
    }
}
