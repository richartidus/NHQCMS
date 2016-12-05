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
        /// Ensures that the <see cref="MeetingAttendeeJson.AttendeeName"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsFullName()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.IsTrue(json.AttendeeName.Contains(user.LastName));
            Assert.IsTrue(json.AttendeeName.Contains(user.FirstName));
            Assert.IsTrue(json.AttendeeName.Contains(user.Position));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.Nation"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsNation()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.AreEqual(user.Nationality.Abbreviation, json.Nation);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.MilitaryService"/> model is constructed correctly
        /// from the provided <see cref="User"/>, if null is provided.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithNoMilitaryService_SetsNaMilitaryService()
        {
            var user = UserModels.GetValidUser();
            user.MilitaryService = null;

            var json = new MeetingAttendeeJson(user);

            Assert.AreEqual("Civ", json.MilitaryService);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.MilitaryService"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithMilitaryService_SetsMilitaryService()
        {
            var user = UserModels.GetValidUser();
            user.MilitaryService = MilitaryServiceModel.GetValidMilitaryService();

            var json = new MeetingAttendeeJson(user);

            Assert.AreEqual(user.MilitaryService.Abbreviation, json.MilitaryService);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.Organisation"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsOrganisation()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.IsTrue(json.Organisation.Contains(user.Organisation));
            Assert.IsTrue(json.Organisation.Contains(user.AddressLine1));
            Assert.IsTrue(json.Organisation.Contains(user.AddressLine2));
            Assert.IsTrue(json.Organisation.Contains(user.AddressLine3));
            Assert.IsTrue(json.Organisation.Contains(user.City));
            Assert.IsTrue(json.Organisation.Contains(user.Country.Name));
            Assert.IsTrue(json.Organisation.Contains(user.ZipCode));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.EmailAddress"/> model is constructed correctly
        /// from the provided <see cref="User"/>, including <see cref="User.Email"/> and <see cref="User.AdditionalEmail"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsEmail()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.IsTrue(json.EmailAddress.Contains(user.Email));
            Assert.IsTrue(json.EmailAddress.Contains(user.AdditionalEmail));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.RankTitle"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsRankTitle()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.AreEqual(user.NatoRankTitle.Name, json.RankTitle);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsPhoneFax()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.IsTrue(json.PhoneFax.Contains($"Phone {user.Phone}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithNsnDsn_SetsMilNetwork()
        {
            var user = UserModels.GetValidUser();
            user.NsnDsn = "1234567";

            var json = new MeetingAttendeeJson(user);

            Assert.IsTrue(json.PhoneFax.Contains($"Mil Network {user.NsnDsn}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithNONsnDsn_DoesNotSetsMilNetwork()
        {
            var user = UserModels.GetValidUser();
            user.NsnDsn = null;

            var json = new MeetingAttendeeJson(user);

            Assert.IsFalse(json.PhoneFax.Contains($"Mil Network {user.NsnDsn}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUserWithFax_SetsFax()
        {
            var user = UserModels.GetValidUser();
            user.Fax = "123412312";

            var json = new MeetingAttendeeJson(user);

            Assert.IsTrue(json.PhoneFax.Contains($"Fax {user.Fax}"));
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendeeJson.PhoneFax"/> model is constructed correctly
        /// from the provided <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeJson_GivenUser_SetsPartipatingEntity()
        {
            var user = UserModels.GetValidUser();

            var json = new MeetingAttendeeJson(user);

            Assert.AreEqual(user.GetParticipatingEntity().Name, json.ParticipatingEntity);
        }
    }
}
