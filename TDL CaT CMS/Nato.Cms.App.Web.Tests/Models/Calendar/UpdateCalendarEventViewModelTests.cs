using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Calendar;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Calendar
{
    /// <summary>
    /// Tests for the <see cref="UpdateCalendarEventViewModel"/> class.
    /// </summary>
    [TestClass]
    public class UpdateCalendarEventViewModelTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided.
        /// </summary>
        [TestMethod]
        public void UpdateCalendarEventViewModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var calendarEventViewModel = new UpdateCalendarEventViewModel(null, false);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarEvent", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that properties are associated correctly when a valid <see cref="ICalendarEvent"/> is provided.
        /// </summary>
        [TestMethod]
        public void UpdateCalendarEventViewModel_GivenEvent_AssociatesProperties()
        {
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent(1).Object;

            var viewModel = new UpdateCalendarEventViewModel(calendarEvent, true);

            Assert.AreEqual(calendarEvent.Id, viewModel.Id);
            Assert.AreEqual(calendarEvent.StartTime, viewModel.StartTime);
            Assert.AreEqual(calendarEvent.EndTime, viewModel.EndTime);
            Assert.AreEqual(calendarEvent.EventType, viewModel.EventType);
            Assert.AreEqual(calendarEvent.Description, viewModel.Description);
            Assert.AreEqual(calendarEvent.Location, viewModel.Location);
            Assert.AreEqual(calendarEvent.Title, viewModel.Title);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided to the
        /// <see cref="UpdateCalendarEventViewModel.ToDomainModel(Domain.Models.User)"/> method.
        /// </summary>
        [TestMethod]
        public void ToDomainModel_GivenNull_ThrowsArgumentNullException()
        {
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent().Object;

            var viewModel = new UpdateCalendarEventViewModel(calendarEvent, false);

            try
            {
                var domainModel = viewModel.ToDomainModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="UpdateCalendarEventViewModel.ToDomainModel(Domain.Models.User)"/>
        /// associates properties correctly.
        /// </summary>
        [TestMethod]
        public void ToDomainModel_GivenUser_AssociatesProperties()
        {
            var user = UserModels.GetValidUser(1);
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent().Object;

            var viewModel = new UpdateCalendarEventViewModel(calendarEvent, true);

            var domainModel = viewModel.ToDomainModel(user);

            Assert.AreEqual(viewModel.Id, domainModel.Id);
            Assert.AreEqual(viewModel.StartTime, domainModel.StartTime);
            Assert.AreEqual(viewModel.EndTime, domainModel.EndTime);
            Assert.AreEqual(viewModel.EventType, domainModel.EventType);
            Assert.AreEqual(viewModel.Description, domainModel.Description);
            Assert.AreEqual(viewModel.Location, domainModel.Location);
            Assert.AreEqual(viewModel.Title, domainModel.Title);
            Assert.AreEqual(viewModel.IsAllDay, domainModel.IsAllDay);
        }
    }
}
