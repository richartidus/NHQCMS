using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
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
        /// Tests CreateMembershipUser to make sure it doesn't throw any exceptions.
        /// </summary>
        [TestMethod]
        public void CreateMembershipUser_Test()
        {
            var testValues = new[]
            {
                new
                {
                    Password = "TestPassword", 
                    User =
                        new User
                        {
                            Email = "Ben.Newman@borwell.com", 
                            FirstName = "Ben", 
                            LastName = "Newman", 
                            Organisation = "borwell Ltd.", 
                            Position = "Junior Software Engineer"
                        }
                }, 
                new
                {
                    Password = "TestPassword", 
                    User =
                        new User
                        {
                            Email = "Jack.Madderson@borwell.com", 
                            FirstName = "Jack", 
                            LastName = "Madderson", 
                            Organisation = "borwell Ltd.", 
                            Position = "Software Engineer"
                        }
                }, 
                new
                {
                    Password = "TestPassword", 
                    User =
                        new User
                        {
                            Email = "simon@borwell.com", 
                            FirstName = "Simon", 
                            LastName = "Green", 
                            Organisation = "borwell Ltd.", 
                            Position = "Software Engineer"
                        }
                }
            };

            foreach (var test in testValues)
            {
                MembershipUserHelper.CreateMembershipUser(
                    test.Password, 
                    test.User, 
                    GetMembershipService().Object, 
                    GetProfileService().Object);
            }
        }

        /// <summary>
        /// Gets a mock membership service.
        /// </summary>
        /// <returns>The new mock.</returns>
        private Mock<IMembershipService> GetMembershipService()
        {
            return new Mock<IMembershipService> { DefaultValue = DefaultValue.Mock };
        }

        /// <summary>
        /// Gets a mock profile service.
        /// </summary>
        /// <returns>The new mock.</returns>
        private Mock<IProfileService> GetProfileService()
        {
            return new Mock<IProfileService> { DefaultValue = DefaultValue.Mock };
        }
    }
}
