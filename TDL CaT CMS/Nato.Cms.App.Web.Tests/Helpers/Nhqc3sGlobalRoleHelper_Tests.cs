using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Class for testing the Nhqc3sGlobalRoleHelper class
    /// </summary>
    [TestClass]
    public class Nhqc3sGlobalRoleHelper_Tests
    {
        /// <summary>
        /// Tests that the iHubPublishing role can have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersIHubPublishing()
        {
            var expectedValue = true;
            Assert.AreEqual(expectedValue, Nhqc3sGlobalRoleHelper.IsAllowedMultipleUsers(GlobalRole.iHubPublishing));
        }

        /// <summary>
        /// Tests that the DeputyDirector role cannot have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersDeputyDirector()
        {
            var expectedValue = false;
            Assert.AreEqual(expectedValue, Nhqc3sGlobalRoleHelper.IsAllowedMultipleUsers(GlobalRole.DeputyDirector));
        }

        /// <summary>
        /// Tests that the Naitional Co Vice Chairman role cannot have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersViceChairman()
        {
            var expectedValue = false;
            Assert.AreEqual(
                expectedValue,
                Nhqc3sGlobalRoleHelper.IsAllowedMultipleUsers(GlobalRole.NationalCoViceChairman));
        }

        /// <summary>
        /// Tests that the Director role cannot have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersDirector()
        {
            var expectedValue = false;
            Assert.AreEqual(expectedValue, Nhqc3sGlobalRoleHelper.IsAllowedMultipleUsers(GlobalRole.Director));
        }
    }
}
