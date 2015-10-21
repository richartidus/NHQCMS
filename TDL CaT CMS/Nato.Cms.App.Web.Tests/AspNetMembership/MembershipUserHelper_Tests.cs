using System;
using System.Linq;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.AspNetMembership
{
    /// <summary>
    /// Tests for the UserHelper helper
    /// </summary>
    [TestClass]
    public class MembershipUserHelper_Tests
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

            foreach (var test in testData)
            {
                var username = MembershipUserHelper.GetUniqueUsername(test.LastName, test.FirstName, mockMembershipService.Object);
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

            foreach (var invalidName in invalidNames)
            {
                try
                {
                    MembershipUserHelper.GetUniqueUsername(invalidName, "FirstName", GetMembershipService().Object);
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

            foreach (var invalidName in invalidNames)
            {
                try
                {
                    MembershipUserHelper.GetUniqueUsername("LastName", invalidName, GetMembershipService().Object);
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
                new{UserName = "NewmanB01", Password = "TestPassword", User = new User{Email = "Ben.Newman@borwell.com", FirstName = "Ben", LastName = "Newman", Organisation = "borwell Ltd.", Position = "Junior Software Engineer"}},
                new{UserName = "MaddersonJ01", Password = "TestPassword", User = new User{Email = "Jack.Madderson@borwell.com", FirstName = "Jack", LastName = "Madderson", Organisation = "borwell Ltd.", Position = "Software Engineer"}},
                new{UserName = "GreenS01", Password = "TestPassword", User = new User{Email = "simon@borwell.com", FirstName = "Simon", LastName = "Green", Organisation = "borwell Ltd.", Position = "Software Engineer"}}
            };

            foreach (var test in testValues)
            {
                MembershipUserHelper.CreateMembershipUser(test.UserName, test.Password, test.User, GetMembershipService().Object, GetProfileService().Object);
            }
        }

        /// <summary>
        /// Gets a mock membership service.
        /// </summary>
        /// <returns>The new mock.</returns>
        private Mock<IMembershipService> GetMembershipService()
        {
            return new Mock<IMembershipService>{DefaultValue = DefaultValue.Mock};
        }

        /// <summary>
        /// Gets a mock profile service.
        /// </summary>
        /// <returns>The new mock.</returns>
        private Mock<IProfileService> GetProfileService()
        {
            return new Mock<IProfileService>{ DefaultValue = DefaultValue.Mock };
        }

        ///// <summary>
        ///// Gets a UserHelper using a basic Mock instance as the membership service.
        ///// </summary>
        ///// <returns>UserHelper initialised with Mock object.</returns>
        //private MembershipUserHelper GetMockUserHelper()
        //{
        //    var mockMembershipService = new Mock<IMembershipService>();
        //    var mockProfileService = new Mock<IProfileService> { DefaultValue = DefaultValue.Mock };
        //    var mockUserRepository = new Mock<IUserRepository>();

        //    var userHelper = new MembershipUserHelper(mockMembershipService.Object, mockProfileService.Object, mockUserRepository.Object);

        //    return userHelper;
        //}
    }
}
