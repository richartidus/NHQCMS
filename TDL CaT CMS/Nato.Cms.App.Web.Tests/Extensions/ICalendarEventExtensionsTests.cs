using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Models.Calendar;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="ICalendarEvent"/> interface.
    /// </summary>
    [TestClass]
    public class ICalendarEventExtensionsTests
    {
        /// <summary>
        /// Ensures that providing events returns the same number of Json models.
        /// </summary>
        [TestMethod]
        public void ToJson_GivenEvents_ReturnsJsonModels()
        {
            var mockEvent = CalendarEventModels.GetMockValidCalendarEvent().Object;
            var events = new List<ICalendarEvent>()
            {
               mockEvent,
               mockEvent,
               mockEvent
            };

            var jsonEvents = events.ToJson();

            Assert.IsTrue(jsonEvents.Count() == events.Count);
        }

        /// <summary>
        /// Ensures that the <see cref="CalendarEventJsonModel"/> is created successfully.
        /// </summary>
        [TestMethod]
        public void ToJson_GivenEvents_ReturnsJsonModelsWithAssignedProperties()
        {
            var mockEvent = CalendarEventModels.GetMockValidCalendarEvent().Object;
            var events = new List<ICalendarEvent>()
            {
                mockEvent,
                mockEvent,
                mockEvent
            };

            var jsonEvents = events.ToJson();

            foreach (var model in jsonEvents)
            {
                Assert.AreEqual(mockEvent.Title, model.Title);
                Assert.AreEqual(mockEvent.Id, model.Id);
                Assert.AreEqual(mockEvent.Location, model.Location);
                Assert.AreEqual(mockEvent.StartTime, model.StartTime);
                Assert.AreEqual(mockEvent.EndTime, model.EndTime);
                Assert.AreEqual(mockEvent.Description, model.Description);
                Assert.AreEqual(mockEvent.EventScope, model.EventScope);
                Assert.AreEqual(mockEvent.EventType.ToString(), model.EventTypeDisplay);
            }
        }
    }
}
