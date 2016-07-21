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
            var allowedRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(
                AccessRequestTestShared.GetMockUnitOfWorkForAvailableRolesTests().Object,
                GetValidNhqc3sAccessRequest());

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(AccountRole.GroupManager, singleRole);
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles"/> returns the
        /// Group Manager and User roles if the request is for an NHQC3S team that has existing managers.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_Nhqc3sRequestWithExistingManager_ManagerAndUser()
        {
            var expectedRoles = new List<AccountRole>
            {
                AccountRole.GroupManager,
                AccountRole.User
            };
            var mockUnitOfWork = AccessRequestTestShared.GetMockUnitOfWorkForAvailableRolesTests();
            mockUnitOfWork.RegisterMockRepository(GetGroupRepositoryWithManagerAccount());

            var allowedRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(
                mockUnitOfWork.Object,
                GetValidNhqc3sAccessRequest());

            CollectionAssert.AreEquivalent(expectedRoles, allowedRoles.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.CreateRequest"/> throws
        /// if an invalid role is specified for a support staff request.
        /// </summary>
        [TestMethod]
        public void CreateRequest_InvalidRoleForSupportStaff_Throws()
        {
            const AccountRole invalidNhqc3sRole = AccountRole.HeadOfDelegation;

            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;
            var nhqc3sRequest = GetValidNhqc3sAccessRequest();
            nhqc3sRequest.UserType = invalidNhqc3sRole;

            try
            {
                workflow.CreateRequest(nhqc3sRequest);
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
            const AccountRole validNhqc3sRole = AccountRole.User;

            var workflowMocks = GetNhqc3sWorkflowWithMocks();

            var createdAccount = default(Account);
            workflowMocks
                .MockAccountRepo
                .Setup(accountRepository => accountRepository.Save(It.IsAny<Account>()))
                .Callback<Account>(account => createdAccount = account);

            var nhqc3sRequest = GetValidNhqc3sAccessRequest();
            nhqc3sRequest.UserType = validNhqc3sRole;

            workflowMocks.Workflow.CreateRequest(nhqc3sRequest);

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

            workflowMocks.Workflow.CreateRequest(GetValidNhqc3sAccessRequest());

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

            var managerAccount = AccountModels.GetValidAccountMock(AccountRole.GroupManager);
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

            workflowMocks.Workflow.CreateRequest(GetValidNhqc3sAccessRequest());

            CollectionAssert.Contains(notifiedEmails, managerUser.Email);
        }

        /// <summary>
        /// Ensure that <see cref="AccessRequestNhqc3sWorkflow.Approve"/> throws.
        /// </summary>
        /// <remarks>
        /// NHQC3S requests cannot be approved, so the method should throw <see cref="NotSupportedException"/>.
        /// </remarks>
        [TestMethod]
        public void Approve_Nhqc3sRequest_Throws()
        {
            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;

            try
            {
                workflow.Approve(UserModels.GetValidUser(), AccountRole.GroupManager);
                Assert.Fail($"{nameof(NotSupportedException)} not thrown.");
            }
            catch (NotSupportedException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestNhqc3sWorkflow.Activate"/> throws if the invoker
        /// is not allowed to perform the action.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidInvoker_Throws()
        {
            var invalidInvoker = UserModels.GetValidUser();
            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;

            try
            {
                workflow.CreateRequest(GetValidNhqc3sAccessRequest());
                workflow.Activate(invalidInvoker);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensure <see cref="AccessRequestNhqc3sWorkflow.Activate"/> throws if an account
        /// does not have the correct status.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidStatus_Throws()
        {
            var accountToActivate = AccountModels.GetValidAccount(AccountRole.GroupManager);
            accountToActivate.Status = AccountStatus.Activated;

            var workflowMocks = GetNhqc3sWorkflowWithMocks(accountToActivate);

            try
            {
                workflowMocks.Workflow.Activate(UserModels.GetValidUser());
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensure <see cref="AccessRequestNhqc3sWorkflow.Activate"/> throws if actual role
        /// is null.
        /// </summary>
        [TestMethod]
        public void Activate_NullActualRole_Throws()
        {
            var account = AccountModels.GetValidAccount(AccountRole.GroupManager);
            account.Status = AccountStatus.AwaitingActivation;
            var workflowMocks = GetNhqc3sWorkflowWithMocks(account);

            try
            {
                workflowMocks.Workflow.Activate(UserModels.GetValidUser(), null);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException argumentException)
            {
                Assert.AreEqual("accountRole", argumentException.ParamName);
            }
        }

        /// <summary>
        /// Ensure <see cref="AccessRequestNhqc3sWorkflow.Activate"/> throws if actual role
        /// is invalid for an NHQC3S request.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidActualRole_Throws()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the invoker GM account/user and associated to the group.
            var accountInvoker = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the to-be-activated GM account/user and associated to the group.
            var accountToActivate = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 2);
            accountToActivate.Status = AccountStatus.AwaitingActivation;

            // Create the workflow.
            var workflowMocks = GetNhqc3sWorkflowWithMocks(accountToActivate);

            try
            {
                // Activate the account.
                workflowMocks.Workflow.Activate(accountInvoker.User, AccountRole.HeadOfDelegation);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException argumentException)
            {
                Assert.AreEqual("accountRole", argumentException.ParamName);
            }
        }

        /// <summary>
        /// Ensure <see cref="AccessRequestNhqc3sWorkflow.Activate"/> updates the account role.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActualRole_UpdatesAccount()
        {
            var nhqc3sUser = UserModels.GetValidUser();
            nhqc3sUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();

            var requestedAccount = AccountModels.GetValidAccountMock(AccountRole.GroupManager);
            requestedAccount.Setup(account => account.User).Returns(nhqc3sUser);
            requestedAccount.Object.Status = AccountStatus.AwaitingActivation;

            var workflowMocks = GetNhqc3sWorkflowWithMocks(requestedAccount.Object);

            workflowMocks.Workflow.Activate(UserModels.GetValidUser(), AccountRole.GroupManager);

            Assert.AreEqual(AccountRole.GroupManager, requestedAccount.Object.Role);
        }

        /// <summary>
        /// Ensure <see cref="AccessRequestNhqc3sWorkflow.Activate"/> updates existing requests to
        /// notify the activated account.
        /// </summary>
        [TestMethod]
        public void Activate_ExistingRequests_RedirectToNewManager()
        {
            // Create an existing account which will be redirected to the newly activated manager later on.
            var existingRequestedAccount = AccountModels.GetValidAccount(AccountRole.GroupManager);
            existingRequestedAccount.Status = AccountStatus.AwaitingActivation;

            // Create a group and add the account above to it.
            var targetGroup = GroupModels.GetValidCapabilityTeam();
            targetGroup.Accounts = new List<Account> { existingRequestedAccount };
            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { targetGroup });

            // Create the user who will be activated and will receive notification to activate the account above.
            var nhqc3sUser = UserModels.GetValidUser();
            nhqc3sUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            nhqc3sUser.Email = "test.email.address@example.com";

            // Create an account awaiting activation for the user above.
            var requestedAccount = AccountModels.GetValidAccountMock(AccountRole.GroupManager);
            requestedAccount.Setup(account => account.User).Returns(nhqc3sUser);
            requestedAccount.Setup(account => account.Group).Returns(targetGroup);
            requestedAccount.Object.Status = AccountStatus.AwaitingActivation;

            // Create the super user that will activate the account.
            var invoker = UserModels.GetValidUser();
            invoker.SuperUser = true;
            var userRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new[] { invoker });

            // Assign repositories created above to work flow.
            var workflowMocks = GetNhqc3sWorkflowWithMocks(requestedAccount.Object);
            workflowMocks.MockUnitOfWork.RegisterMockRepository(groupRepository.Object);
            workflowMocks.MockUnitOfWork.RegisterMockRepository(userRepository.Object);

            // Setup callback to capture email addresses notifications are sent to.
            var notifiedEmails = default(MailAddressCollection);
            workflowMocks.MockMailHandler
                .Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(sentMessage => notifiedEmails = sentMessage.To);

            // Activate the created user.
            workflowMocks.Workflow.Activate(invoker, AccountRole.GroupManager);

            // Ensure newly activated user is notified about the pending account at the start of the test.
            CollectionAssert.Contains(notifiedEmails, nhqc3sUser.Email);
        }

        /// <summary>
        /// Gets an access request which is considered a valid NHQC3S request.
        /// </summary>
        /// <returns>Access request for an NHQC3S work flow.</returns>
        private static IAccessRequest GetValidNhqc3sAccessRequest()
        {
            var nhqc3sRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            nhqc3sRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            nhqc3sRequest.AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id;

            return nhqc3sRequest;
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
                    Role = AccountRole.GroupManager,
                    Status = AccountStatus.Activated,
                    User = managerUser
                }
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupWithManager });

            return mockGroupRepository.Object;
        }
    }
}
