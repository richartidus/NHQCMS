using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the AccessRequestFactory class.
    /// </summary>
    [TestClass]
    public class AccessRequestFactory_Tests
    {
        /// <summary>
        /// Ensures that an access request for a user returns <see cref="AccessRequestNationalWorkflow"/> when passed to GetWorkflowFromAccessRequest().
        /// </summary>
        [TestMethod]
        public void GetWorkflowUserRequestReturnsNationalWorkflow_Test()
        {
            var model = GetValidUserRequest(Statuses.National);

            var workflow = GetAccessRequestWorkflowWithMockedRepos(model);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a user with the <see cref="Statuses.National"/> status returns the <see cref="AccessRequestNationalWorkflow"/> when passed to GetWorkflowFromAccount().
        /// </summary>
        [TestMethod]
        public void GetWorkflowUserAccountReturnsNationalWorkflow_Test()
        {
            var account = GetValidUserAccount(Statuses.National);

            var workflow = GetAccessRequestWorkflowWithMockedRepos(account);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a HoD returns the <see cref="AccessRequestNationalWorkflow"/> when passed to GetWorkflowFromAccessRequest().
        /// </summary>
        [TestMethod]
        public void GetWorkflowHodRequestReturnsNationalWorkflow_Test()
        {
            var model = GetValidUserRequest(Statuses.National);
            model.UserType = AccountRole.HeadOfDelegation;

            var workflow = GetAccessRequestWorkflowWithMockedRepos(model);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a <see cref="Statuses.National"/> status HoD returns <see cref="AccessRequestNationalWorkflow"/> when passed to GetWorkflowFromAccount().
        /// </summary>
        [TestMethod]
        public void GetWorkflowHodAccountReturnsNationalWorkflow_Test()
        {
            var account = GetValidUserAccount(Statuses.National);
            account.Role = AccountRole.HeadOfDelegation;

            var workflow = GetAccessRequestWorkflowWithMockedRepos(account);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a HoD returns the NHQC3S work flow when passed to GetWorkflowFromAccessRequest().
        /// </summary>
        [TestMethod]
        public void GetWorkflowNhqc3sRequestReturnsNhqc3sWorkflow_Test()
        {
            var model = GetValidUserRequest(Statuses.NATO);
            model.UserType = null;
            model.OrganisationId = (int)NatoOrganisations.NHQC3S;

            var workflow = GetAccessRequestWorkflowWithMockedRepos(model);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNhqc3sWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a support staff request returns the NHQC3S work flow when passed to GetWorkflowFromAccount().
        /// </summary>
        [TestMethod]
        public void GetWorkflowNhqc3sAccountReturnsNhqc3sWorkflow_Test()
        {
            var account = GetValidUserAccount(Statuses.National);
            account.Role = AccountRole.GroupManager;
            account.User.Status = Statuses.NATO;

            var workflow = GetAccessRequestWorkflowWithMockedRepos(account);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNhqc3sWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a user returns the <see cref="AccessRequestIndustryWorkflow"/> work flow when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequestViewModel, Repositories.UnitOfWork, IUrlService, IMailHandler)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowFromAccessRequest_GivenIndustryAccessRequest_ReturnsIndustryWorflow()
        {
            var accessRequest = GetValidUserRequest(Statuses.Industry);
            accessRequest.UserType = null;
            accessRequest.OrganisationId = null;

            var workflow = GetAccessRequestWorkflowWithMockedRepos(accessRequest);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestIndustryWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for an <see cref="Statuses.Industry"/> request returns the <see cref="AccessRequestIndustryWorkflow"/> work flow when
        /// passed to <see cref="AccessRequestWorkflowFactory.GetWorkflowForAccount(Account, Repositories.UnitOfWork, IUrlService, IMailHandler)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowForAccount_GivenIndustryAccount_ReturnsIndustryWorfklow()
        {
            var account = GetValidUserAccount(Statuses.Industry);

            var workflow = GetAccessRequestWorkflowWithMockedRepos(account);

            Assert.IsInstanceOfType(workflow, typeof(AccessRequestIndustryWorkflow));
        }

        /// <summary>
        /// Gets a valid account for a pending user.
        /// </summary>
        /// <returns>Account for a pending user.</returns>
        /// <param name="userStatus">Status of the user account.</param>
        private Account GetValidUserAccount(Statuses userStatus)
        {
            var account = new Account
            {
                Role = AccountRole.HeadOfDelegation,
                Group = new CapabilityTeam("Test group") { SupportStaff = new SupportStaff("Test Support Staff", "TSS") },
                User = new User { Status = userStatus }
            };

            return account;
        }

        /// <summary>
        /// Gets an access request work flow for the passed model using mocked repositories and services.
        /// </summary>
        /// <param name="model">The model to pass to the work flow factory.</param>
        /// <returns>Work flow from the factory.</returns>
        private IAccessRequestWorkflow GetAccessRequestWorkflowWithMockedRepos(IAccessRequestViewModel model)
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork().Object;
            var mockUrlService = new Mock<IUrlService>().Object;
            var mailHandler = new Mock<IMailHandler>().Object;
            var workflowFactory = new AccessRequestWorkflowFactory(
                mockUnitOfWork,
                mockUrlService,
                mailHandler);

            return workflowFactory.GetWorkflowFromAccessRequest(model);
        }

        /// <summary>
        /// Gets an access request work flow for the passed account using mocked repositories and services.
        /// </summary>
        /// <param name="account">The account to pass to the work flow factory.</param>
        /// <returns>Work flow from the factory.</returns>
        private IAccessRequestWorkflow GetAccessRequestWorkflowWithMockedRepos(Account account)
        {
            var mockUrlService = new Mock<IUrlService>().Object;
            var mailHandler = new Mock<IMailHandler>().Object;
            var workflowFactory = new AccessRequestWorkflowFactory(
                UnitOfWorkMocker.MockUnitOfWork().Object,
                mockUrlService,
                mailHandler);

            return workflowFactory.GetWorkflowForAccount(account);
        }

        /// <summary>
        /// Gets a valid view model with a request for a standard user.
        /// </summary>
        /// <param name="status">Status of the request.</param>
        /// <returns>A valid request access view model for a standard user request.</returns>
        private AccessRequest GetValidUserRequest(Statuses status)
        {
            var model = GetValidCommonModel();

            model.Status = status;
            model.TitleId = 1;
            model.Organisation = "borwell Ltd.";
            model.GroupId = 1;
            model.UserType = AccountRole.User;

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
