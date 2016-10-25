using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices.CalendarServices
{
    /// <summary>
    /// Tests for the <see cref="NatoUserCalendarEvent"/> class.
    /// </summary>
    public class NatoUserCalendarEventTests
    {
        /// <summary>
        /// Ensures that providing null as a constructor argument throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var natoUserCalendarEvent = new NatoUserCalendarEvent(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a <see cref="User"/> as a constructor argument associates it to the
        /// <see cref="NatoUserCalendarEvent.User"/> property.
        /// </summary>
        [TestMethod]
        public void NatoUserCalendarEvent_GivenUser_AssociatesUser()
        {
            var user = UserModels.GetValidUser();
            var natoUserCalendarEvent = new NatoUserCalendarEvent(user);

            Assert.AreEqual(user, natoUserCalendarEvent.User);
        }
    }
}
