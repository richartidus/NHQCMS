using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendeeJson"/> class.
    /// </summary>
    [TestClass]
    public class MeetingAttendeeJsonTests
    {
        private MeetingAttendee _attendee;

        /// <summary>
        /// Creates a new attendee for use in tests.
        /// </summary>
        [TestInitialize]
        public void CreateAttendee()
        {
            _attendee = new MeetingAttendee()
            {
                Id = It.IsAny<int>(),
                User = UserModels.GetValidUser(),
                Meeting = new Meeting(
                    It.IsAny<int>(),
                    DateTime.UtcNow,
                    DateTime.UtcNow.AddDays(1),
                    new Group("defaultGroup"),
                    It.IsAny<int>())
            };
        }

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
                Assert.AreEqual("meetingAttendee", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.AttendeeName"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsFullName()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsTrue(json.AttendeeName.Contains(_attendee.User.LastName));
            Assert.IsTrue(json.AttendeeName.Contains(_attendee.User.FirstName));
            Assert.IsTrue(json.AttendeeName.Contains(_attendee.User.Position));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.Nation"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsNation()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.AreEqual(_attendee.User.Nationality.Abbreviation, json.Nation);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.MilitaryService"/> model is constructed correctly
        /// from the provided <see cref="User"/>, if null is provided.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithNoMilitaryService_SetsNaMilitaryService()
        {
            _attendee.User.MilitaryService = null;

            var json = new MeetingAttendeeJson(_attendee);

            Assert.AreEqual("Civ", json.MilitaryService);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.MilitaryService"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithMilitaryService_SetsMilitaryService()
        {
            _attendee.User.MilitaryService = MilitaryServiceModel.GetValidMilitaryService();

            var json = new MeetingAttendeeJson(_attendee);

            Assert.AreEqual(_attendee.User.MilitaryService.Abbreviation, json.MilitaryService);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.Organisation"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsOrganisation()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsTrue(json.Organisation.Contains(_attendee.User.Organisation));
            Assert.IsTrue(json.Organisation.Contains(_attendee.User.AddressLine1));
            Assert.IsTrue(json.Organisation.Contains(_attendee.User.AddressLine2));
            Assert.IsTrue(json.Organisation.Contains(_attendee.User.AddressLine3));
            Assert.IsTrue(json.Organisation.Contains(_attendee.User.City));
            Assert.IsTrue(json.Organisation.Contains(_attendee.User.Country.Name));
            Assert.IsTrue(json.Organisation.Contains(_attendee.User.ZipCode));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.EmailAddress"/> model is constructed correctly
        /// from the provided <see cref="User"/>, including <see cref="User.Email"/> and <see cref="User.AdditionalEmail"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsEmail()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsTrue(json.EmailAddress.Contains(_attendee.User.Email));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.RankTitle"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsRankTitle()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.AreEqual(_attendee.User.NatoRankTitle.Name, json.RankTitle);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsPhoneFax()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsTrue(json.PhoneFax.Contains($"Phone {_attendee.User.Phone}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithNsnDsn_SetsMilNetwork()
        {
            _attendee.User.NsnDsn = "1234567";

            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsTrue(json.PhoneFax.Contains($"Mil Network {_attendee.User.NsnDsn}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithNONsnDsn_DoesNotSetsMilNetwork()
        {
            _attendee.User.NsnDsn = null;

            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsFalse(json.PhoneFax.Contains($"Mil Network {_attendee.User.NsnDsn}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithFax_SetsFax()
        {
            _attendee.User.Fax = "123412312";

            var json = new MeetingAttendeeJson(_attendee);

            Assert.IsTrue(json.PhoneFax.Contains($"Fax {_attendee.User.Fax}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsPartipatingEntity()
        {
            var json = new MeetingAttendeeJson(_attendee);

            Assert.AreEqual(_attendee.User.GetUserOwner().Name, json.ParticipatingEntity);
        }
    }
}
