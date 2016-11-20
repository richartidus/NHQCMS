using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendeeJson"/> class.
    /// </summary>
    [TestClass]
    public class MeetingAttendeeJsonTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided as a
        /// constructor argument.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenNullUser_ThrowsArgumentNullException()
        {
            try
            {
                var json = new MeetingAttendeeJson(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsProperties()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.AreEqual(user.FullName, json.AttendeeName);
            Assert.AreEqual(user.Email, json.EmailAddress);
            Assert.AreEqual(user.Organisation, json.Organisation);
            Assert.AreEqual(user.Nationality.Name, json.Nation);
            Assert.AreEqual($"{user.Phone} / {user.Fax}", json.PhoneFax);
        }
    }
}
