using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Tests for the <see cref="SharePointCalendarEvent"/> class.
    /// </summary>
    [TestClass]
    public class SharePointCalendarEventTests
    {
        /// <summary>
        /// Ensures that providing null as a constructor argument throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var natoUserCalendarEvent = new SharePointCalendarEvent(null, CalendarEventType.Sick);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a <see cref="User"/> as a constructor argument associates it to the
        /// <see cref="SharePointCalendarEvent.User"/> property.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenUser_AssociatesUser()
        {
            var user = UserModels.GetValidUser();
            var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Leave);

            Assert.AreEqual(user, natoUserCalendarEvent.User);
        }

        /// <summary>
        /// Ensures that providing a <see cref="CalendarEventType.Meeting"/> status throws a
        /// <see cref="ArgumentException"/>.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenUserAndMeetingType_ThrowsArgumentException()
        {
            var user = UserModels.GetValidUser();
            try
            {
                var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Meeting);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("eventType", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a <see cref="CalendarEventType"/> associates it to the
        /// <see cref="BaseCalendarEvent.EventType"/> property.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenUserAndMeetingType_AssociatesCalendarEventType()
        {
            var user = UserModels.GetValidUser();
            var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Sick);

            Assert.AreEqual(CalendarEventType.Sick, natoUserCalendarEvent.EventType);
        }

        /// <summary>
        /// Ensures that the <see cref="ICalendarEvent.Author"/> is set from the <see cref="User.FullName"/> property.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenUser_AssociatesAuthorName()
        {
            var user = UserModels.GetValidUser();
            var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Leave);

            Assert.AreEqual(user.DisplayName, natoUserCalendarEvent.Author);
        }

        /// <summary>
        /// Ensures that the <see cref="SharePointCalendarEvent.UserCanModify(User)"/> returns false
        /// if the provided <see cref="User"/> is not of the status <see cref="Statuses.NATO"/>.
        /// </summary>
        [TestMethod]
        public void UserCanEdit_GivenUserNotNato_ReturnsFalse()
        {
            var user = UserModels.GetValidUser();
            user.Status = Statuses.Industry;

            var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Sick);

            Assert.IsFalse(natoUserCalendarEvent.UserCanModify(user));
        }

        /// <summary>
        /// Ensures that the <see cref="SharePointCalendarEvent.UserCanModify(User)"/> returns false
        /// if the provided <see cref="User"/> is not the same user that created the event.
        /// </summary>
        [TestMethod]
        public void UserCanEdit_GivenUserNatoDifferentUser_ReturnsFalse()
        {
            var user = UserModels.GetValidUser();
            var userToCheck = UserModels.GetValidUser(2);
            userToCheck.Status = Statuses.NATO;

            var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Sick);

            Assert.IsFalse(natoUserCalendarEvent.UserCanModify(user));
        }

        /// <summary>
        /// Ensures that the <see cref="SharePointCalendarEvent.UserCanModify(User)"/> returns true
        /// if the provided <see cref="User"/> is in a valid state.
        /// </summary>
        [TestMethod]
        public void UserCanEdit_GivenUserNatoAndSameUser_ReturnsTrue()
        {
            var user = UserModels.GetValidUser();
            user.Status = Statuses.NATO;

            var natoUserCalendarEvent = new SharePointCalendarEvent(user, CalendarEventType.Sick);

            Assert.IsTrue(natoUserCalendarEvent.UserCanModify(user));
        }
    }
}
