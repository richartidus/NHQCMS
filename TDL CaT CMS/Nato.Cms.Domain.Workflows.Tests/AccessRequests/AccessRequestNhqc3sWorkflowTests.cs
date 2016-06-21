using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Unit tests for <see cref="AccessRequestNhqc3sWorkflow"/>.
    /// </summary>
    [TestClass]
    public class AccessRequestNhqc3sWorkflowTests
    {
        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles"/> returns the
        /// Group Manager role if the request is for an NHQC3S team that has no existing managers.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_Nhqc3sRequestWithNoManager_OnlyManager()
        {
            var request = new AccessRequest
            {
                Status = Statuses.NATO,
                OrganisationId = (int)NatoOrganisations.NHQC3S,
                AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id
            };

            var allowedRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(
                AccessRequestTestShared.GetMockUnitOfWorkForAvailableRolesTests().Object,
                request);

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(Role.GroupManager, singleRole);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles"/> returns the
        /// Group Manager and User roles if the request is for an NHQC3S team that has existing managers.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_Nhqc3sRequestWithExistingManager_ManagerAndUser()
        {
            var expectedRoles = new List<Role>
            {
                Role.GroupManager,
                Role.NatoUser
            };
            var request = new AccessRequest
            {
                Status = Statuses.NATO,
                OrganisationId = (int)NatoOrganisations.NHQC3S,
                AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id
            };
            var mockUnitOfWork = AccessRequestTestShared.GetMockUnitOfWorkForAvailableRolesTests();
            mockUnitOfWork.RegisterMockRepository(GetGroupRepositoryWithManagerAccount());

            var allowedRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(
                mockUnitOfWork.Object,
                request);

            CollectionAssert.AreEquivalent(expectedRoles, allowedRoles.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.CreateRequest"/> throws
        /// if an invalid role is specified for a support staff request.
        /// </summary>
        [TestMethod]
        public void CreateRequest_InvalidRoleForSupportStaff_Throws()
        {
            const Role invalidNhqc3sRole = Role.NatoHeadOfDelegation;

            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;
            var supportStaffRequest = AccessRequestTestShared.GetSampleAccessRequest();
            supportStaffRequest.Status = Statuses.NATO;
            supportStaffRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            supportStaffRequest.AssociatedBodyId = 1;
            supportStaffRequest.UserType = invalidNhqc3sRole;

            try
            {
                workflow.CreateRequest(supportStaffRequest);
                Assert.Fail("Argument exception not thrown.");
            }
            catch (InvalidRoleException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.CreateRequest"/> stores
        /// the role if valid.
        /// </summary>
        [TestMethod]
        public void CreateRequest_ValidRoleForSupportStaff_UsesRole()
        {
            const Role validNhqc3sRole = Role.NatoUser;

            var workflowMocks = GetNhqc3sWorkflowWithMocks();

            var createdAccount = default(Account);
            workflowMocks
                .MockAccountRepo
                .Setup(accountRepository => accountRepository.Save(It.IsAny<Account>()))
                .Callback<Account>(account => createdAccount = account);

            var supportStaffRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            supportStaffRequest.Status = Statuses.NATO;
            supportStaffRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            supportStaffRequest.AssociatedBodyId = 1;
            supportStaffRequest.UserType = validNhqc3sRole;

            workflowMocks.Workflow.CreateRequest(supportStaffRequest);

            Assert.AreEqual(validNhqc3sRole, createdAccount.Role);
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestNhqc3sWorkflow.NotifySubmission"/> notifies super users
        /// if there are no group managers in the target group.
        /// </summary>
        [TestMethod]
        public void NotifySubmission_NoGroupManagers_NotifiesSuperUsers()
        {
            var workflowMocks = GetNhqc3sWorkflowWithMocks();

            var superUser = UserModels.GetValidUser();
            superUser.SuperUser = true;

            var userRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new[] { superUser });
            workflowMocks.MockUnitOfWork.RegisterMockRepository(userRepository.Object);

            var groupWithNoManagers = GroupModels.GetValidCapabilityTeam();
            groupWithNoManagers.Accounts = new List<Account>();
            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupWithNoManagers });
            workflowMocks.MockUnitOfWork.RegisterMockRepository(groupRepository.Object);

            var notifiedEmails = default(MailAddressCollection);
            workflowMocks.MockMailHandler
                .Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(sentMessage => notifiedEmails = sentMessage.To);

            var nhqc3sRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            nhqc3sRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            nhqc3sRequest.AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id;

            workflowMocks.Workflow.CreateRequest(nhqc3sRequest);
            workflowMocks.Workflow.NotifySubmission();

            CollectionAssert.Contains(notifiedEmails, superUser.Email);
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestNhqc3sWorkflow.NotifySubmission"/> notifies group managers
        /// if there are group managers in the target group.
        /// </summary>
        [TestMethod]
        public void NotifySubmission_GroupManagers_Notifies()
        {
            var workflowMocks = GetNhqc3sWorkflowWithMocks();

            var managerUser = UserModels.GetValidUser();
            var userRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new[] { managerUser });
            workflowMocks.MockUnitOfWork.RegisterMockRepository(userRepository.Object);

            var managerAccount = AccountModels.GetValidAccountMock(Role.GroupManager);
            managerAccount.Setup(account => account.User).Returns(managerUser);

            var groupWithManager = GroupModels.GetValidCapabilityTeam();
            groupWithManager.Accounts = new[] { managerAccount.Object };
            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupWithManager });
            workflowMocks.MockUnitOfWork.RegisterMockRepository(groupRepository.Object);

            var notifiedEmails = default(MailAddressCollection);
            workflowMocks.MockMailHandler
                .Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(sentMessage => notifiedEmails = sentMessage.To);

            var nhqc3sRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            nhqc3sRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            nhqc3sRequest.AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id;

            workflowMocks.Workflow.CreateRequest(nhqc3sRequest);
            workflowMocks.Workflow.NotifySubmission();

            CollectionAssert.Contains(notifiedEmails, managerUser.Email);
        }

        /// <summary>
        /// Ensure that <see cref="AccessRequestNhqc3sWorkflow.Approve"/> throws.
        /// </summary>
        /// <remarks>
        /// NHQC3S requests cannot be approved, so the method should throw <see cref="InvalidOperationException"/>.
        /// </remarks>
        [TestMethod]
        public void Approve_Nhqc3sRequest_Throws()
        {
            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;

            try
            {
                workflow.Approve(UserModels.GetValidUser(), Role.GroupManager);
                Assert.Fail($"{nameof(InvalidOperationException)} not thrown.");
            }
            catch (InvalidOperationException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Gets an instance of <see cref="AccessRequestNhqc3sWorkflow"/> with mocked repositories.
        /// </summary>
        /// <param name="account">Account to use in the work flow.</param>
        /// <returns>Object containing work flow and the mocked repositories it was created with.</returns>
        private static WorkflowWithMockedRepos GetNhqc3sWorkflowWithMocks(Account account = null)
        {
            var workflowTestObject = AccessRequestTestShared.GetPreparedReposForMockWorkflow();
            workflowTestObject.Workflow = new AccessRequestNhqc3sWorkflow(
                workflowTestObject.MockUnitOfWork.Object,
                workflowTestObject.MockUrlService.Object,
                workflowTestObject.MockMailHandler.Object,
                account);

            return workflowTestObject;
        }

        /// <summary>
        /// Gets a repository with a support staff associated with a group containing a Group
        /// Manager user account in it.
        /// </summary>
        /// <returns>Support Staff repository.</returns>
        private static GenericRepository<Group> GetGroupRepositoryWithManagerAccount()
        {
            var groupWithManager = GroupModels.GetValidCapabilityTeam();
            var managerUser = UserModels.GetValidUser();
            managerUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            groupWithManager.Accounts = new List<Account>
            {
                new Account
                {
                    Role = Role.GroupManager,
                    Status = Account.AccountStatus.Activated,
                    User = managerUser
                }
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupWithManager });

            return mockGroupRepository.Object;
        }
    }
}
