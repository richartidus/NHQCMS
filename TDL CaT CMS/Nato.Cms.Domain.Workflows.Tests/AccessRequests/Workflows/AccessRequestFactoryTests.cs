using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests.Workflows
{
    /// <summary>
    /// Tests for the <see cref="AccessRequestWorkflowFactory"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestFactoryTests
    {
        /// <summary>
        /// Ensures that an access request for a user returns the <see cref="AccessRequestIndustryWorkflow"/> work flow when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowFromAccessRequest_GivenIndustryAccessRequest_ReturnsIndustryWorflow()
        {
            // Arrange.
            var accessRequest = GetValidAccessRequest(Statuses.Industry);

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowFromAccessRequest(accessRequest);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestIndustryWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for an <see cref="Statuses.Industry"/> request returns the <see cref="AccessRequestIndustryWorkflow"/> work flow when
        /// passed to <see cref="AccessRequestWorkflowFactory.GetWorkflowForAccount(Account)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowForAccount_GivenIndustryAccount_ReturnsIndustryWorfklow()
        {
            // Arrange.
            var account = GetValidPendingAccount(Statuses.Industry);

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowForAccount(account);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestIndustryWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a <see cref="Statuses.National"/> <see cref="AccountRole.User"/> returns <see cref="AccessRequestNationalWorkflow"/> when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowUserRequestReturnsNationalWorkflow_Test()
        {
            // Arrange.
            var accessRequest = GetValidAccessRequest(Statuses.National);

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowFromAccessRequest(accessRequest);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for <see cref="Statuses.National"/> <see cref="AccountRole.User"/> returns the <see cref="AccessRequestNationalWorkflow"/> when
        /// passed to <see cref="AccessRequestWorkflowFactory.GetWorkflowForAccount(Account)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowUserAccountReturnsNationalWorkflow_Test()
        {
            // Arrange.
            var account = GetValidPendingAccount(Statuses.National);

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowForAccount(account);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a <see cref="Statuses.National"/> <see cref="AccountRole.HeadOfDelegation"/> returns the <see cref="AccessRequestNationalWorkflow"/> when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowHodRequestReturnsNationalWorkflow_Test()
        {
            // Arrange.
            var accessRequest = GetValidAccessRequest(Statuses.National);
            accessRequest.UserType = AccountRole.HeadOfDelegation;

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowFromAccessRequest(accessRequest);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a <see cref="Statuses.National"/> <see cref="AccountRole.HeadOfDelegation"/> returns <see cref="AccessRequestNationalWorkflow"/> when
        /// passed to <see cref="AccessRequestWorkflowFactory.GetWorkflowForAccount(Account)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowHodAccountReturnsNationalWorkflow_Test()
        {
            // Arrange.
            var account = GetValidPendingAccount(Statuses.National);
            account.Role = AccountRole.HeadOfDelegation;

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowForAccount(account);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNationalWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a <see cref="Statuses.NATO"/> <see cref="AccountRole.GroupManager"/> returns the <see cref="AccessRequestNhqc3sWorkflow"/> when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNhqc3sRequestReturnsNhqc3sWorkflow_Test()
        {
            // Arrange.
            var accessRequest = GetValidAccessRequest(Statuses.NATO);
            accessRequest.UserType = AccountRole.GroupManager;
            accessRequest.OrganisationId = (int)NatoOrganisationType.NHQC3S;

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowFromAccessRequest(accessRequest);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNhqc3sWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a <see cref="Statuses.NATO"/> <see cref="AccountRole.GroupManager"/> request returns the <see cref="AccessRequestNhqc3sWorkflow"/> when
        /// passed to <see cref="AccessRequestWorkflowFactory.GetWorkflowForAccount(Account)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNhqc3sAccountReturnsNhqc3sWorkflow_Test()
        {
            // Arrange.
            var account = GetValidPendingAccount(Statuses.NATO);
            account.Role = AccountRole.GroupManager;

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowForAccount(account);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNhqc3sWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a <see cref="Statuses.NATO"/> <see cref="AccountRole.User"/> returns the <see cref="AccessRequestNatoBodyWorkflow"/> when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNatoBodyRequestReturnsNatoBodyWorkflow_Test()
        {
            // Arrange.
            var accessRequest = GetValidAccessRequest(Statuses.NATO);
            accessRequest.OrganisationId = NatoBodyModels.GetValidNatoBody().Id;

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowFromAccessRequest(accessRequest);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNatoBodyWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a <see cref="Statuses.NATO"/> <see cref="AccountRole.User"/> request returns the <see cref="AccessRequestNatoBodyWorkflow"/> when
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNatoBodyAccountReturnsNatoBodyWorkflow_Test()
        {
            // Arrange.
            var account = GetValidPendingAccount(Statuses.NATO);
            account.User.AssociatedBody = NatoBodyModels.GetValidNatoBody();

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowForAccount(account);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNatoBodyWorkflow));
        }

        /// <summary>
        /// Ensures that an access request for a <see cref="Statuses.NATO"/> <see cref="AccountRole.User"/> returns the <see cref="AccessRequestNatoAgencyWorkflow"/> when passed to
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNatoAgencyRequestReturnsNatoAgencyWorkflow_Test()
        {
            // Arrange.
            var accessRequest = GetValidAccessRequest(Statuses.NATO);
            accessRequest.OrganisationId = NatoAgencyModels.GetValidNatoAgency(2).Id;

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowFromAccessRequest(accessRequest);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNatoAgencyWorkflow));
        }

        /// <summary>
        /// Ensures that a pending account for a <see cref="Statuses.NATO"/> <see cref="AccountRole.User"/> request returns the <see cref="AccessRequestNatoAgencyWorkflow"/> when
        /// <see cref="AccessRequestWorkflowFactory.GetWorkflowFromAccessRequest(IAccessRequest)"/>.
        /// </summary>
        [TestMethod]
        public void GetWorkflowNatoAgencyAccountReturnsNatoAgencyWorkflow_Test()
        {
            // Arrange.
            var account = GetValidPendingAccount(Statuses.NATO);
            account.User.NatoAgency = NatoAgencyModels.GetValidNatoAgency(2);

            // Act.
            var workflow = GetAccessRequestWorkflowWithMockedRepos().GetWorkflowForAccount(account);

            // Assert.
            Assert.IsInstanceOfType(workflow, typeof(AccessRequestNatoAgencyWorkflow));
        }

        /// <summary>
        /// Gets an access request work flow factory using mocked repositories and services.
        /// </summary>
        /// <returns>The access request work flow factory.</returns>
        private AccessRequestWorkflowFactory GetAccessRequestWorkflowWithMockedRepos()
        {
            // Setup the mocks.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockUrlService = new Mock<IUrlService>().Object;
            var mailHandler = new Mock<IMailHandler>().Object;

            // Register for the NatoAgency repo to return the list of NatoAgencies.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(new List<NatoAgency> { NatoAgencyModels.GetValidNatoAgency(2) });
            mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Return an access request work factory.
            return new AccessRequestWorkflowFactory(
                mockUnitOfWork.Object,
                mockUrlService,
                mailHandler);
        }

        /// <summary>
        /// Gets a valid view model with a request for a standard user.
        /// </summary>
        /// <param name="status">Status of the request.</param>
        /// <returns>A valid request access view model for a standard user request.</returns>
        private AccessRequest GetValidAccessRequest(Statuses status)
        {
            return new AccessRequest
            {
                TitleId = 1,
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
                CountryId = 1,
                Organisation = "borwell Ltd.",
                GroupId = 1,
                Status = status,
                UserType = AccountRole.User
            };
        }

        /// <summary>
        /// Gets a valid account for a pending user.
        /// </summary>
        /// <returns>Account for a pending user.</returns>
        /// <param name="userStatus">Status of the user account.</param>
        private Account GetValidPendingAccount(Statuses userStatus)
        {
            return new Account
            {
                Role = AccountRole.User,
                Group = new Group("Test group") { SupportStaff = new SupportStaff("Test Support Staff", "TSS") },
                User = new User { Status = userStatus }
            };
        }
    }
}
