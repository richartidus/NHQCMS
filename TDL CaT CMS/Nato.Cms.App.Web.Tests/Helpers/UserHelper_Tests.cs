using System;
using System.Linq;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using Moq;
using Nato.Cms.App.Web.Services;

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
        public void GetUniqueUsername_Valid_Test()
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

        /// <summary>
        /// Make sure invalid characters can not be added to username through the last name.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsername_InvalidLastName_Test()
        {
            var invalidNames = new[]
            {
                " ",
                "!!$$!£$*()*$^",
                "形声字",
                "áíúéó"
            };

            var userHelper = GetMockUserHelper();

            foreach (var invalidName in invalidNames)
            {
                try
                {
                    userHelper.GetUniqueUsername(invalidName, "FirstName");
                    Assert.Fail("Exception was not thrown on: " + invalidName);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Make sure invalid characters can not be added to username through the first name.
        /// </summary>
        [TestMethod]
        public void GetUniqueUsername_InvalidFirstName_Test()
        {
            var invalidNames = new[]
            {
                " ",
                "!!$$!£$*()*$^",
                "形声字",
                "áíúéó"
            };

            var userHelper = GetMockUserHelper();

            foreach (var invalidName in invalidNames)
            {
                try
                {
                    userHelper.GetUniqueUsername("LastName", invalidName);
                    Assert.Fail("Exception was not thrown on: " + invalidName);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Tests CreateMembershipUser to make sure it doesn't throw any exceptions.
        /// </summary>
        [TestMethod]
        public void CreateMembershipUser_Test()
        {
            var testValues = new[]
            {
                new{ UserName = "NewmanB01", Password = "TestPassword", Email = "Ben.Newman@borwell.com" },
                new{ UserName = "MaddersonJ01", Password = "TestPassword", Email = "Jack.Madderson@borwell.com" },
                new{ UserName = "GreenS01", Password = "TestPassword", Email = "simon@borwell.com" }
            };

            var helper = GetMockUserHelper();

            foreach (var test in testValues)
            {
                helper.CreateMembershipUser(test.UserName, test.Password, test.Email);
            }
        }

        /// <summary>
        /// Gets a UserHelper using a basic Mock instance as the membership service.
        /// </summary>
        /// <returns>UserHelper initialised with Mock object.</returns>
        private UserHelper GetMockUserHelper()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var userHelper = new UserHelper(mockMembershipService.Object);

            return userHelper;
        }
    }
}
