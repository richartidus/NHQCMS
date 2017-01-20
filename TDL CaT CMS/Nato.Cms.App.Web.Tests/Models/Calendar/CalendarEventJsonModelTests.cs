using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Calendar;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Tests.Models.Calendar
{
    /// <summary>
    /// Tests for the <see cref="CalendarEventJsonModel"/> class.
    /// </summary>
    [TestClass]
    public class CalendarEventJsonModelTests
    {
        /// <summary>
        /// Ensures that providing null to the constructor of the <see cref="CalendarEventJsonModel"/> class
        /// throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CalendarEventJsonModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var calendarEventJson = new CalendarEventJsonModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarEvent", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing <see cref="CalendarEventType.Leave"/> events returns the relevent colour
        /// for background and text.
        /// </summary>
        [TestMethod]
        public void CalendarEventJsonModel_GivenLeaveType_AssociatesColours()
        {
            const string expectedBackgroundColourHexValue = "#87cefa";
            const string expectedTextColourHexValue = "#000000";

            var calendarEvent = new Mock<ICalendarEvent>();
            calendarEvent.Setup(mockEvent => mockEvent.EventType).Returns(CalendarEventType.Leave);

            var calendarEventJson = new CalendarEventJsonModel(calendarEvent.Object);

            Assert.AreEqual(expectedBackgroundColourHexValue, calendarEventJson.Color);
            Assert.AreEqual(expectedTextColourHexValue, calendarEventJson.TextColor);
        }

        /// <summary>
        /// Ensures that providing <see cref="CalendarEventType.Sick"/> events returns the relevent colour
        /// for background and text.
        /// </summary>
        [TestMethod]
        public void CalendarEventJsonModel_GivenSickType_AssociatesColours()
        {
            const string expectedBackgroundColourHexValue = "#ff7c7c";
            const string expectedTextColourHexValue = "#000000";

            var calendarEvent = new Mock<ICalendarEvent>();
            calendarEvent.Setup(mockEvent => mockEvent.EventType).Returns(CalendarEventType.Sick);

            var calendarEventJson = new CalendarEventJsonModel(calendarEvent.Object);

            Assert.AreEqual(expectedBackgroundColourHexValue, calendarEventJson.Color);
            Assert.AreEqual(expectedTextColourHexValue, calendarEventJson.TextColor);
        }

        /// <summary>
        /// Ensures that providing <see cref="CalendarEventType.TDY"/> events returns the relevent colour
        /// for background and text.
        /// </summary>
        [TestMethod]
        public void CalendarEventJsonModel_GivenTdyType_AssociatesColours()
        {
            const string expectedBackgroundColourHexValue = "#ffad33";
            const string expectedTextColourHexValue = "#000000";

            var calendarEvent = new Mock<ICalendarEvent>();
            calendarEvent.Setup(mockEvent => mockEvent.EventType).Returns(CalendarEventType.TDY);

            var calendarEventJson = new CalendarEventJsonModel(calendarEvent.Object);

            Assert.AreEqual(expectedBackgroundColourHexValue, calendarEventJson.Color);
            Assert.AreEqual(expectedTextColourHexValue, calendarEventJson.TextColor);
        }

        /// <summary>
        /// Ensures that providing <see cref="CalendarEventType.Meeting"/> events returns the relevent colour
        /// for background and text.
        /// </summary>
        [TestMethod]
        public void CalendarEventJsonModel_GivenMeetingType_AssociatesColours()
        {
            const string expectedBackgroundColourHexValue = "#99e599";
            const string expectedTextColourHexValue = "#000000";

            var calendarEvent = new Mock<ICalendarEvent>();
            calendarEvent.Setup(mockEvent => mockEvent.EventType).Returns(CalendarEventType.Meeting);

            var calendarEventJson = new CalendarEventJsonModel(calendarEvent.Object);

            Assert.AreEqual(expectedBackgroundColourHexValue, calendarEventJson.Color);
            Assert.AreEqual(expectedTextColourHexValue, calendarEventJson.TextColor);
        }
    }
}
