using System;
using System.ComponentModel;
using System.Linq;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using Moq;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Tests for the UserHelper helper
    /// </summary>
    [TestClass]
    public class UserHelper_Tests
    {
        /// <summary>
        /// Makes sure that GetUniqueUsername returns a unique, escaped username.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsername_Test()
        {
            //Usernames that we are pretending already exist
            var existingUsernames = new[]
            {
                "NewmanB01",
                "NewmanB02",
                "MaddersonJ01"
            };

            var testData = new[]
            {
                new {FirstName = "Ben", LastName = "Newman", ExpectedUsername = "NewmanB03"},
                new {FirstName = "Simon", LastName = "Green", ExpectedUsername = "GreenS01"},
                new {FirstName = "Jack", LastName = "Madderson", ExpectedUsername = "MaddersonJ02"},
                new {FirstName = "Steve", LastName = "Borwell-Fox", ExpectedUsername = "BorwellFoxS01"}
            };

            var mockMembershipUser = new Mock<MembershipUser> { DefaultValue = DefaultValue.Mock };

            var mockMembershipService = new Mock<IMembershipService>();
            mockMembershipService.Setup(set => set.GetUser(It.IsAny<string>())).Returns((string s) =>
            {
                if (existingUsernames.Contains(s))
                {
                    return mockMembershipUser.Object;
                }
                
                return null;
            });

            var userHelper = new UserHelper(mockMembershipService.Object);

            foreach (var test in testData)
            {
                var username = userHelper.GetUniqueUsername(test.LastName, test.FirstName);
                Assert.AreEqual(test.ExpectedUsername, username);
            }
        }
    }  
}
