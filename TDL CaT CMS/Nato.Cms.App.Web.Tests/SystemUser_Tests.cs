using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the SystemUser class.
    /// </summary>
    [TestClass]
    public class SystemUser_Tests
    {
        /// <summary>
        /// Sample first name to use in tests.
        /// </summary>
        private const string SAMPLE_FIRST_NAME = "Bob";

        /// <summary>
        /// Sample last name to use in tests.
        /// </summary>
        private const string SAMPLE_LAST_NAME = "Bobbington";

        /// <summary>
        /// Sample business name to use in tests.
        /// </summary>
        private const string SAMPLE_ORGANISATION = "Bobs Business Ltd.";

        /// <summary>
        /// Sample job position to use in tests.
        /// </summary>
        private const string SAMPLE_POSITION = "Director";

        /// <summary>
        /// Sample phone number to use in tests.
        /// </summary>
        private const string SAMPLE_PHONE = "448001443929";

        /// <summary>
        /// Make sure the accounts sync if the data is inconsistent.
        /// </summary>
        [TestMethod]
        public void SyncOnMismatch_Test()
        {
            const string FIRST_NAME_A = "Bob";
            const string FIRST_NAME_B = "Bill";

            var membershipUser = new Mock<MembershipUser>();

            var cmsUser = GetMockUser();
            cmsUser.Object.FirstName = FIRST_NAME_A;

            var userProfile = GetMockProfile();
            userProfile.Object.FirstName = FIRST_NAME_B;

            var mockRepository = RepositoryFacadeMocker.MockFacade();

            var mockUser = new SystemUser(membershipUser.Object, userProfile.Object, cmsUser.Object, mockRepository.Object.UserRepository, mockRepository.Object.AccountRepository);
            Assert.IsNotNull(mockUser);
            Assert.AreEqual(cmsUser.Object.FirstName, userProfile.Object.FirstName);
        }

        /// <summary>
        /// Makes sure the constructor can still be called if one of the account types is null.
        /// </summary>
        [TestMethod]
        public void ConstructorWithOnlyCmsUser_Test()
        {
            var cmsUser = GetMockUser();
            var mockRepository = RepositoryFacadeMocker.MockFacade();

            var systemUser = new SystemUser(null, null, cmsUser.Object, mockRepository.Object.UserRepository, mockRepository.Object.AccountRepository);
            Assert.IsNotNull(systemUser);
        }

        /// <summary>
        /// Makes sure that the ASP.NET profile value is used if the CMS value is null when syncing.
        /// </summary>
        [TestMethod]
        public void UseProfilePropertyIfCmsIsNull_Test()
        {
            var membershipUser = GetMockMembershipUser();
            var userProfile = GetMockProfile();
            var cmsUser = new Mock<User>();
            var mockRepository = RepositoryFacadeMocker.MockFacade();

            var mockUser = new SystemUser(membershipUser.Object, userProfile.Object, cmsUser.Object, mockRepository.Object.UserRepository, mockRepository.Object.AccountRepository);

            Assert.IsNotNull(mockUser.FirstName);
        }

        /// <summary>
        /// Makes sure the GetCurrentUser method works correctly using a mocked user.
        /// </summary>
        [TestMethod]
        public void GetCurrentUser_Test()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            var mockRepositories = RepositoryFacadeMocker.MockFacade();

            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.SetupGet(x => x.ProviderUserKey).Returns("12341234-1234-1234-1234-123412341234");

            mockMembershipService.Setup(set => set.GetUser()).Returns(mockMembershipUser.Object);

            var mockUser = SystemUser.GetCurrentUser(mockMembershipService.Object, mockProfileService.Object,
                mockRepositories.Object.UserRepository, mockRepositories.Object.AccountRepository);

            Assert.IsNotNull(mockUser);
        }

        /// <summary>
        /// Makes sure the GetCurrentUser method throws an exception if there isn't a currently logged in user.
        /// </summary>
        [TestMethod]
        public void GetCurrentUserExceptionOnNoLogin_Test()
        {
            try
            {
                var mockMembershipService = new Mock<IMembershipService>();
                var mockProfileService = new Mock<IProfileService>();
                var mockRepositories = RepositoryFacadeMocker.MockFacade();

                SystemUser.GetCurrentUser(mockMembershipService.Object, mockProfileService.Object, mockRepositories.Object.UserRepository, mockRepositories.Object.AccountRepository);

                Assert.Fail("Exception was not thrown!");
            }
            catch (UserNotLoggedInException) { }
        }

        /// <summary>
        /// Ensures the LastName property can be correctly set.
        /// </summary>
        [TestMethod]
        public void LastNameSet_Test()
        {
            const string TEST_VALUE = "TestValue";

            var systemUser = GetMockSystemUser();
            systemUser.LastName = TEST_VALUE;

            Assert.AreEqual(TEST_VALUE, systemUser.LastName);
        }

        /// <summary>
        /// Ensures the FirstName property can be correctly set.
        /// </summary>
        [TestMethod]
        public void FirstNameSet_Test()
        {
            const string TEST_VALUE = "TestValue";

            var systemUser = GetMockSystemUser();
            systemUser.FirstName = TEST_VALUE;

            Assert.AreEqual(TEST_VALUE, systemUser.FirstName);
        }

        /// <summary>
        /// Ensures the Organisation property can be correctly set.
        /// </summary>
        [TestMethod]
        public void OrganisationSet_Test()
        {
            const string TEST_VALUE = "TestValue";

            var systemUser = GetMockSystemUser();
            systemUser.Organisation = TEST_VALUE;

            Assert.AreEqual(TEST_VALUE, systemUser.Organisation);
        }

        /// <summary>
        /// Ensures the Position property can be correctly set.
        /// </summary>
        [TestMethod]
        public void PositionSet_Test()
        {
            const string TEST_VALUE = "TestValue";

            var systemUser = GetMockSystemUser();
            systemUser.Position = TEST_VALUE;

            Assert.AreEqual(TEST_VALUE, systemUser.Position);
        }

        /// <summary>
        /// Ensures the Phone property can be correctly set.
        /// </summary>
        [TestMethod]
        public void PhoneSet_Test()
        {
            const string TEST_VALUE = "441234567890";

            var systemUser = GetMockSystemUser();
            systemUser.Phone = TEST_VALUE;

            Assert.AreEqual(TEST_VALUE, systemUser.Phone);
        }

        /// <summary>
        /// Gets a mock SystemUser for testing.
        /// </summary>
        /// <returns>Mock SystemUser for testing.</returns>
        private static SystemUser GetMockSystemUser()
        {
            var membershipUser = GetMockMembershipUser();
            var userProfile = GetMockProfile();
            var cmsUser = GetMockUser();
            var mockRepository = RepositoryFacadeMocker.MockFacade();

            var mockUser = new SystemUser(membershipUser.Object, userProfile.Object, cmsUser.Object, mockRepository.Object.UserRepository, mockRepository.Object.AccountRepository);

            return mockUser;
        }

        /// <summary>
        /// Gets a new mock ASP.NET membership user.
        /// </summary>
        /// <returns>Mock of a MembershipUser.</returns>
        private static Mock<MembershipUser> GetMockMembershipUser()
        {
            var membershipUser = new Mock<MembershipUser>();
            return membershipUser;
        }

        /// <summary>
        /// Gets a new mock ASP.NET profile using sample data.
        /// </summary>
        /// <returns>Mock using type IUserProfile containing sample data.</returns>
        private static Mock<IUserProfile> GetMockProfile()
        {
            var profile = new Mock<IUserProfile>();
            profile.SetupAllProperties();

            profile.Object.FirstName = SAMPLE_FIRST_NAME;
            profile.Object.LastName = SAMPLE_LAST_NAME;
            profile.Object.CompanyName = SAMPLE_ORGANISATION;
            profile.Object.JobTitle = SAMPLE_POSITION;
            profile.Object.PhoneNumber = SAMPLE_PHONE;

            return profile;
        }

        /// <summary>
        /// Gets a new mock CMS user using sample data.
        /// </summary>
        /// <returns>Mock using type User containing sample data.</returns>
        private static Mock<User> GetMockUser()
        {
            var user = new Mock<User>();

            user.Object.FirstName = SAMPLE_FIRST_NAME;
            user.Object.LastName = SAMPLE_LAST_NAME;
            user.Object.Organisation = SAMPLE_ORGANISATION;
            user.Object.Position = SAMPLE_POSITION;
            user.Object.Phone = SAMPLE_PHONE;

            return user;
        }
    }
}
