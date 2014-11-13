using System;
using System.Linq;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.AspNetMembership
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

            var mockProfileService = new Mock<IProfileService>();
            var mockUserRepository = new Mock<IUserRepository>();

            var userHelper = new MembershipUserHelper(mockMembershipService.Object, mockProfileService.Object, mockUserRepository.Object);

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
                new{UserName = "NewmanB01", Password = "TestPassword", User = new User{Email = "Ben.Newman@borwell.com", FirstName = "Ben", LastName = "Newman", Organisation = "borwell Ltd.", Position = "Junior Software Engineer"}},
                new{UserName = "MaddersonJ01", Password = "TestPassword", User = new User{Email = "Jack.Madderson@borwell.com", FirstName = "Jack", LastName = "Madderson", Organisation = "borwell Ltd.", Position = "Software Engineer"}},
                new{UserName = "GreenS01", Password = "TestPassword", User = new User{Email = "simon@borwell.com", FirstName = "Simon", LastName = "Green", Organisation = "borwell Ltd.", Position = "Software Engineer"}}
            };

            var helper = GetMockUserHelper();

            foreach (var test in testValues)
            {
                helper.CreateMembershipUser(test.UserName, test.Password, test.User);
            }
        }

        /// <summary>
        /// Make sure that CreateUser runs correctly.
        /// </summary>
        [TestMethod]
        public void CreateUser_Test()
        {
            var userModels = new[]
            {
                new User {FirstName = "Ben", LastName = "Newman", Email = "Ben.Newman@borwell.com"},
                new User {FirstName = "Jack", LastName = "Madderson", Email = "Jack.Madderson@borwell.com"},
                new User {FirstName = "Simon", LastName = "Green", Email = "simon@borwell.com"}
            };

            var mockMembershipService = new Mock<IMembershipService>{DefaultValue = DefaultValue.Mock};
            mockMembershipService.Setup(m => m.GetUser(It.IsAny<String>())).Returns(() => null);
            mockMembershipService.Setup(m => m.CreateUser(It.IsAny<String>(), It.IsAny<String>(), It.IsAny<String>()).ProviderUserKey).Returns(new Guid());

            var mockProfileService = new Mock<IProfileService>{DefaultValue = DefaultValue.Mock};
            var mockUserRepository = new Mock<IUserRepository>();
            var helper = new MembershipUserHelper(mockMembershipService.Object, mockProfileService.Object, mockUserRepository.Object);

            foreach (var user in userModels)
            {
                Assert.AreEqual(user, helper.CreateUser(user));
            }
        }

        /// <summary>
        /// Gets a UserHelper using a basic Mock instance as the membership service.
        /// </summary>
        /// <returns>UserHelper initialised with Mock object.</returns>
        private MembershipUserHelper GetMockUserHelper()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService> { DefaultValue = DefaultValue.Mock };
            var mockUserRepository = new Mock<IUserRepository>();

            var userHelper = new MembershipUserHelper(mockMembershipService.Object, mockProfileService.Object, mockUserRepository.Object);

            return userHelper;
        }
    }
}
