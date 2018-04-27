using System.ComponentModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="UserExtensions"/>.
    /// </summary>
    [TestClass]
    public class UserExtensionTests
    {
        /// <summary>
        /// Ensures that a valid status is returned.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithValidStatus_ReturnStatus()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.Industry;

            const string expectedOutput = "Nation(GBR)";

            Assert.AreEqual(expectedOutput, mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that null is returned when given null status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithInvalidStatus_ThrowsInvalidEnumArgumentException()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = 0;
            try
            {
                mockUser.GetUserStatus();
                Assert.Fail($"{nameof(InvalidEnumArgumentException)} not thrown.");
            }
            catch (InvalidEnumArgumentException ex)
            {
                Assert.AreEqual("status", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsNational_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.National;
            Assert.AreEqual($"Nation({mockUser.Nationality.Abbreviation})", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsNATO_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.NATO;
            Assert.AreEqual("NATO", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsIndustry_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.Industry;
            Assert.AreEqual($"Nation({mockUser.Nationality.Abbreviation})", mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that the appropriate string/abbreviation is returned when given a valid status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithStatusAsMultinationalOrganisation_ReturnsStatusString()
        {
            var mockUser = UserModels.GetValidUser(395);
            var multiNationalOrganisation = MultinationalOrganisationModels.GetValidMultinationalOrganisation();
            mockUser.MultinationalOrganisation = multiNationalOrganisation;
            mockUser.Status = Enums.Statuses.MultinationalOrganisation;
            Assert.AreEqual($"Multi-National({mockUser.MultinationalOrganisation.Abbreviation})", mockUser.GetUserStatus());
        }
    }
}
