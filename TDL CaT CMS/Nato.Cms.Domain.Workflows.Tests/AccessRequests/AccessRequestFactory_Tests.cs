using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the AccessRequestFactory class.
    /// </summary>
    [TestClass]
    public class AccessRequestFactory_Tests
    {
        /// <summary>
        /// Ensures that an access request for a user returns the user work flow when passed Build().
        /// </summary>
        [TestMethod]
        public void GetWorkflowUserRequestReturnsUserWorkflow_Test()
        {
            var mockRankTitleRepo = new Mock<INatoRankTitleRepository>().Object;
            var participatingEntityRepo = new Mock<IParticipatingEntityRepository>().Object;
            var userRepo = new Mock<IUserRepository>().Object;
            var accountRepo = new Mock<IAccountRepository>().Object;
            var notificationRepo = new Mock<INotificationRepository>().Object;
            var mockMembershipService = new Mock<IMembershipService>().Object;
            var mockUrlService = new Mock<IUrlService>().Object;
            var mailHandler = new Mock<IMailHandler>().Object;
            var mockGroupRepo = new Mock<IGroupRepository>().Object;
            var model = GetValidRequest();

            var workflow = AccessRequestFactory.GetWorkflowForUserType(model.UserType, mockRankTitleRepo, participatingEntityRepo, userRepo, accountRepo, notificationRepo, mockGroupRepo, mockMembershipService, mockUrlService, mailHandler);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestUserWorkflow));
        }

        /// <summary>
        /// Ensures the GetWorkflow method throws an exception if the UserType is not set to a valid option.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNoUserTypeThrows_Test()
        {
            var mockRankTitleRepo = new Mock<INatoRankTitleRepository>().Object;
            var participatingEntityRepo = new Mock<IParticipatingEntityRepository>().Object;
            var userRepo = new Mock<IUserRepository>().Object;
            var accountRepo = new Mock<IAccountRepository>().Object;
            var notificationRepo = new Mock<INotificationRepository>().Object;
            var mailHandler = new Mock<IMailHandler>().Object;
            var mockMembershipSerivce = new Mock<IMembershipService>().Object;
            var mockUrlService = new Mock<IUrlService>().Object;
            var mockGroupRepo = new Mock<IGroupRepository>().Object;
            var model = GetValidCommonModel();

            try
            {
                AccessRequestFactory.GetWorkflowForUserType(model.UserType, mockRankTitleRepo, participatingEntityRepo, userRepo, accountRepo, notificationRepo, mockGroupRepo, mockMembershipSerivce, mockUrlService, mailHandler);
                Assert.Fail("Exception was not thrown.");
            }
            catch (NoUserTypeException) { }
        }

        /// <summary>
        /// Gets a valid view model with a request for a standard user.
        /// </summary>
        /// <returns>A valid request access view model for a standard user request.</returns>
        private AccessRequest GetValidRequest()
        {
            var model = GetValidCommonModel();

            model.Status = User.Statuses.Industry;
            model.TitleId = 1;
            model.Organisation = "borwell Ltd.";
            model.GroupId = 1;
            model.UserType = Account.Roles.User;

            return model;
        }

        /// <summary>
        /// Gets a request access view model with common fields already set.
        /// </summary>
        /// <returns>AccessRequestViewModel with common fields set.</returns>
        private AccessRequest GetValidCommonModel()
        {
            var model = new AccessRequest
            {
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Position = "Software Engineer",
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                ZipCode = "WR14 3SZ",
                CountryId = 1
            };

            return model;
        }
    }
}
