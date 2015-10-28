using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Models.Domain.Enums;
using System.Threading.Tasks;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Class for testing the CmsGlobalRoleHelper class
    /// </summary>
    [TestClass]
    public class CmsGlobalRoleHelper_Tests
    {
        /// <summary>
        /// Tests that the iHubPublishing role can have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersIHubPublishing()
        {
            var expectedValue = true;
            Assert.AreEqual(expectedValue, CmsGlobalRoleHelper.IsAllowedMultipleUsers(CmsGlobalRole.iHubPublishing));
        }

        /// <summary>
        /// Tests that the DeputyDirector role cannot have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersDeputyDirector()
        {
            var expectedValue = false;
            Assert.AreEqual(expectedValue, CmsGlobalRoleHelper.IsAllowedMultipleUsers(CmsGlobalRole.DeputyDirector));
        }

        /// <summary>
        /// Tests that the Naitional Co Vice Chairman role cannot have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersViceChairman()
        {
            var expectedValue = false;
            Assert.AreEqual(expectedValue, CmsGlobalRoleHelper.IsAllowedMultipleUsers(CmsGlobalRole.NationalCoViceChairman));
        }

        /// <summary>
        /// Tests that the Director role cannot have multiple users associated to it
        /// </summary>
        [TestMethod]
        public void IsAllowedMultipleUsersDirector()
        {
            var expectedValue = false;
            Assert.AreEqual(expectedValue, CmsGlobalRoleHelper.IsAllowedMultipleUsers(CmsGlobalRole.Director));
        }
    }

}
