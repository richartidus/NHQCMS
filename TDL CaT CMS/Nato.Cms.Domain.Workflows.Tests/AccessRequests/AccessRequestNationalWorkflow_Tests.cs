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
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the request access User work flow.
    /// </summary>
    [TestClass]
    public class AccessRequestNationalWorkflow_Tests
    {
        /// <summary>
        /// Ensures that an access request with a rank ID stores the rank in the NatoRankTitle field of the User model.
        /// </summary>
        [TestMethod]
        public void RankIdStoresInRankTitleId_Test()
        {
            const int TEST_RANK_ID = 1;

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.RankId = TEST_RANK_ID;
            accessRequest.TitleId = null;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_RANK_ID, passedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that an access request with a title ID stores the title in the NatoRankTitle field of the User model.
        /// </summary>
        [TestMethod]
        public void TitleIdStoresInRankTitleId_Test()
        {
            const int TEST_TITLE_ID = 1;

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.RankId = null;
            accessRequest.TitleId = TEST_TITLE_ID;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_TITLE_ID, passedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that the organisation stored in the User object is the users form input when a NATO organisation has not been selected.
        /// </summary>
        [TestMethod]
        public void OrganisationOnNonNato_Test()
        {
            const string TEST_ORGANISATION_NAME = "borwell Ltd.";

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = null;
            accessRequest.Organisation = TEST_ORGANISATION_NAME;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_ORGANISATION_NAME, passedUser.Organisation);
        }

        /// <summary>
        /// Ensures that the organisation stored in the User object is the selected support staff when NHQC3S has been selected.
        /// </summary>
        [TestMethod]
        public void OrganisationOnNhqc3s_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            accessRequest.AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id;
            accessRequest.Organisation = null;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(DocumentOwnerModels.GetValidSupportStaff().Name, passedUser.Organisation);
        }

        /// <summary>
        /// Ensures that the associated body is set to null when a NATO organisation has not been selected.
        /// </summary>
        [TestMethod]
        public void AssociatedBodyOnNonNatoOrganisation_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = null;
            accessRequest.AssociatedBodyId = null;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.IsNull(passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensure sub status is retrieved from the request when the status is set to NATO.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNatoStatus_Test()
        {
            const SubStatuses TEST_SUB_STATUSES = SubStatuses.Civilian;

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.NATO;
            accessRequest.SubStatus = TEST_SUB_STATUSES;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_SUB_STATUSES, passedUser.SubStatus);
        }

        /// <summary>
        /// Ensure sub status is retrieved from the request when the status is set to National.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNationalStatus_Test()
        {
            const SubStatuses TEST_SUB_STATUSES = SubStatuses.Civilian;

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.National;
            accessRequest.SubStatus = TEST_SUB_STATUSES;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_SUB_STATUSES, passedUser.SubStatus);
        }

        /// <summary>
        /// Ensure sub status is null when the status is not set to NATO or National.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNonNatoNational_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.Industry;
            accessRequest.SubStatus = null;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.IsNull(passedUser.SubStatus);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the user object.
        /// </summary>
        [TestMethod]
        public void RequestMapsToUser_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(accessRequest.TitleId, passedUser.NatoRankTitle.Id);
            Assert.AreEqual(accessRequest.LastName, passedUser.LastName);
            Assert.AreEqual(accessRequest.FirstName, passedUser.FirstName);
            Assert.AreEqual(accessRequest.NationId, passedUser.Nationality.Id);
            Assert.AreEqual(accessRequest.Status, passedUser.Status);
            Assert.AreEqual(accessRequest.Organisation, passedUser.Organisation);
            Assert.AreEqual(accessRequest.Position, passedUser.Position);
            Assert.AreEqual(accessRequest.AddressLine1, passedUser.AddressLine1);
            Assert.AreEqual(accessRequest.AddressLine2, passedUser.AddressLine2);
            Assert.AreEqual(accessRequest.City, passedUser.City);
            Assert.AreEqual(accessRequest.State, passedUser.State);
            Assert.AreEqual(accessRequest.ZipCode, passedUser.ZipCode);
            Assert.AreEqual(accessRequest.CountryId, passedUser.Country.Id);
            Assert.AreEqual(accessRequest.Email, passedUser.Email);
            Assert.AreEqual(accessRequest.Phone, passedUser.Phone);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the account object.
        /// </summary>
        [TestMethod]
        public void RequestMapsToAccount_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>()))
                .Callback<User>(user => { passedUser = user; });
            var passedAccount = default(Account);
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>()))
                .Callback<Account>(account => { passedAccount = account; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(passedUser, passedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, passedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, passedAccount.Role);
            Assert.AreEqual(false, passedAccount.Approved);
            Assert.AreEqual(false, passedAccount.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Ensures that an invalid Group ID in an access request throws an exception.
        /// </summary>
        [TestMethod]
        public void InvalidGroupIdInAccessRequestThrows_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.National);
            accessRequest.GroupId = null;
            var workflowWithMocks = GetWorkflowWithMocks();

            try
            {
                workflowWithMocks.Workflow.CreateRequest(accessRequest);
                Assert.Fail("Exception not thrown.");
            }
            catch (ArgumentException)
            {
            }
        }

        /// <summary>
        /// Ensures that a nations HoDs in a group are notified of a new access
        /// request when a HoD exists for the nation/group in the access request.
        /// </summary>
        [TestMethod]
        public void NotifyHodsIfExist_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the approving account.
            var approvingAccount = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the workflow/access request.
            var workflowWithMocks = GetWorkflowWithMocks();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.National);

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });
            workflowWithMocks.MockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Keep track of the emails sent.
            var hodNotifiedEmails = new List<string>();
            workflowWithMocks.MockMailHandler.Setup(handler => handler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
               .Returns<string, string>((recepient, secondRecepient) =>
               {
                   hodNotifiedEmails.Add(recepient);
                   return new MailMessage();
               });

            // Create the access request.
            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            // Ensure the Head of Delegation has received an email.
            Assert.IsTrue(hodNotifiedEmails.Where(email => email == approvingAccount.User.Email).Any());
        }

        /// <summary>
        /// Ensures that a groups managers in a group are notified of a new access
        /// request when no HoD exists for the nation/group in the access request.
        /// </summary>
        [TestMethod]
        public void NotifyManagersIfNoHods_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create Group Manager account.
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow/request access.
            var workflowWithMocks = GetWorkflowWithMocks();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.National);

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });
            workflowWithMocks.MockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Keep track of emails.
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(
                    mailMessage => { passedMessage = mailMessage; });

            // Create the request access.
            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            // Ensure the group manager was notified.
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(accountGroupManager.User.Email)));
        }

        /// <summary>
        /// Ensures that the notify method throws an exception if the account is in an invalid status.
        /// </summary>
        [TestMethod]
        public void NotifyThrowsIfInvalidStatus_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var workflowWithMocks = GetWorkflowWithMocks();
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account => { account.Status = AccountStatus.Activated; });

            try
            {
                workflowWithMocks.Workflow.CreateRequest(accessRequest);
                Assert.Fail("Exception not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that approving an account updates the status to awaiting manager activation.
        /// </summary>
        [TestMethod]
        public void ApproveAccountSetsStatus_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-approved account.
            var accountToBeApproved = GetSampleAccountAwaitingApproval(groupMock.Object);

            // Create the approving account.
            var accountApproving = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountToBeApproved);

            // Approve the account.
            workflowWithMocks.Workflow.Approve(accountApproving.User, AccountRole.User);

            // Ensure the status is updated to awaiting activation.
            Assert.AreEqual(AccountStatus.AwaitingActivation, accountToBeApproved.Status);
        }

        /// <summary>
        /// Ensures that approving an account notifies managers that they need to action the account.
        /// </summary>
        [TestMethod]
        public void ApproveAccountNotifiesManagers_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-approved account, but set the status to awaiting activation.
            var accountToBeApproved = GetSampleAccountAwaitingApproval(groupMock.Object);

            // Create the approving account.
            var accountApproving = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the approving account.
            var accountActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountToBeApproved);

            // Keep track of the emails sent.
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(mailMessage => { passedMessage = mailMessage; });

            // Approve the account.
            workflowWithMocks.Workflow.Approve(accountApproving.User, AccountRole.User);

            // Ensure the Group Manager has been notified.
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(accountActivated.User.Email)));
        }

        /// <summary>
        /// Ensures that invalid invokers throw an exception when attempting to approve.
        /// </summary>
        [TestMethod]
        public void ApproveAccountThrowsOnInvalidInvoker_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-approved account, but set the status to awaiting activation.
            var accountToBeApproved = GetSampleAccountAwaitingApproval(groupMock.Object);

            // Create the approving account.
            var accountApproving = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountToBeApproved);

            try
            {
                workflowWithMocks.Workflow.Approve(accountApproving.User, AccountRole.User);
                Assert.Fail("Exception not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Ensures that an exception is thrown if the account is not awaiting approval.
        /// </summary>
        [TestMethod]
        public void ApproveAccountThrowsOnInvalidStatus_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-approved account, but set the status to awaiting activation.
            var accountToBeApproved = GetSampleAccountAwaitingApproval(groupMock.Object);
            accountToBeApproved.Status = AccountStatus.AwaitingActivation;

            // Create the approving account.
            var accountApproving = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountToBeApproved);

            try
            {
                workflowWithMocks.Workflow.Approve(accountApproving.User, AccountRole.User);
                Assert.Fail("Exception not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that activating an account without a membership user updates the status to activated.
        /// </summary>
        [TestMethod]
        public void ActivateAccountSetsStatus_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-activated account.
            var accountAwaitingActivation = GetSampleAccountAwaitingActivation(groupMock.Object);

            // Create the activated account.
            var accountActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountAwaitingActivation);

            // Activate the account.
            workflowWithMocks.Workflow.Activate(accountActivated.User);

            // Ensure the account was activated.
            Assert.AreEqual(AccountStatus.Activated, accountAwaitingActivation.Status);
        }

        /// <summary>
        /// Ensures that activating an account without a membership user sends the creation link to the user.
        /// </summary>
        [TestMethod]
        public void ActivateAccountSendsTokenToUserOnNoMembership_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-activated account.
            var accountAwaitingActivation = GetSampleAccountAwaitingActivation(groupMock.Object);
            accountAwaitingActivation.User.AspNetMembershipId = null;

            // Create the activated account.
            var accountActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountAwaitingActivation);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(handler => handler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(message => { passedMessage = message; });

            // Activate the account.
            workflowWithMocks.Workflow.Activate(accountActivated.User);

            // Ensure the creation token was sent.
            Assert.IsTrue(passedMessage.Body.Contains(accountAwaitingActivation.User.CreationToken));
        }

        /// <summary>
        /// Ensures that activating an account with a membership user sends a notification to the user.
        /// </summary>
        [TestMethod]
        public void ActivateAccountNotifiesUserOnMembership_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-activated account.
            var accountAwaitingActivation = GetSampleAccountAwaitingActivation(groupMock.Object);

            // Create the activated account.
            var accountActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountAwaitingActivation);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(handler => handler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(message => { passedMessage = message; });

            // Activate the account.
            workflowWithMocks.Workflow.Activate(accountActivated.User);

            // Ensure the notification was sent.
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(accountAwaitingActivation.User.Email)));
        }

        /// <summary>
        /// Ensures an exception is thrown if no user type is defined when a HoD was unable to set one.
        /// </summary>
        [TestMethod]
        public void ActivateThrowsOnNullUserTypeIfNoHodApproval_Test()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-activated account.
            var accountAwaitingActivation = GetSampleAccountAwaitingActivation(groupMock.Object);
            accountAwaitingActivation.Approved = false;

            // Create the activated account.
            var accountActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountAwaitingActivation);

            try
            {
                workflowWithMocks.Workflow.Activate(accountActivated.User);
                Assert.Fail("Exception not thrown.");
            }
            catch (ArgumentException)
            {
            }
        }

        /// <summary>
        /// Ensures that a manager can set the user type if required.
        /// </summary>
        [TestMethod]
        public void ActivateSetsUserTypeIfRequired_Test()
        {
            const AccountRole TARGET_ROLE = AccountRole.HeadOfDelegation;

            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the to-be-activated account.
            var accountAwaitingActivation = GetSampleAccountAwaitingActivation(groupMock.Object);
            accountAwaitingActivation.Approved = false;

            // Create the activated account.
            var accountActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountAwaitingActivation);

            // Activate the account.
            workflowWithMocks.Workflow.Activate(accountActivated.User, TARGET_ROLE);

            // Ensure the role was updated.
            Assert.AreEqual(TARGET_ROLE, accountAwaitingActivation.Role);
        }

        /// <summary>
        /// Ensures that retrieving the available roles for the work flow returns only the <see cref="AccountRole.HeadOfDelegation"/>
        /// role when no active Head of Delegations exist for the nation.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenGroupWithNoActiveHod_ReturnsHeadOfDelegation()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var group = GroupModels.GetValidCapabilityTeam();
            var groupRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new Group[] { group });

            var nation = NationModels.GetValidNation();
            var nationRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(new Nation[] { nation });

            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);
            mockUnitOfWork.RegisterMockRepository(nationRepo.Object);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.NationId = nation.Id;
            accessRequest.GroupId = group.Id;

            var roles = AccessRequestNationalWorkflow.GetAvailableRoles(mockUnitOfWork.Object, accessRequest);

            Assert.IsTrue(roles.Count().Equals(1));
            Assert.AreEqual(roles.First(), AccountRole.HeadOfDelegation);
        }

        /// <summary>
        /// Ensures that retrieving the available roles for the work flow returns the <see cref="AccountRole.HeadOfDelegation"/>
        /// and <see cref="AccountRole.User"/> roles when an active Head of Delegation exist for the nation.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenGroupWithActiveHod_ReturnsHeadOfDelegationAndGroupManager()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create HoD account with a different nationality.
            var accountHOD = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the mock unit of work.
            var mockUnitOfWork = new Mock<UnitOfWork>();

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });
            mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Register for the nation repo to return the list of nations.
            var nationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                new Nation[] { NationModels.GetValidNation() });
            mockUnitOfWork.RegisterMockRepository(nationRepo.Object);

            // Create the access request and fetch the available roles.
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var roles = AccessRequestNationalWorkflow.GetAvailableRoles(mockUnitOfWork.Object, accessRequest);

            Assert.IsTrue(roles.Count().Equals(2));
            Assert.IsTrue(roles.Contains(AccountRole.HeadOfDelegation));
            Assert.IsTrue(roles.Contains(AccountRole.User));
        }

        /// <summary>
        /// Ensures that retrieving the available roles for the work flow returns the <see cref="AccountRole.HeadOfDelegation"/>
        /// role when a Head of Delegation exists, but is of a different nation.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenGroupWithDifferentNation_ReturnsHeadOfDelegation()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create HoD account with a different nationality.
            var accountHOD = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);
            accountHOD.User.Nationality = new Nation("Example Nationality", 66);

            // Create the mock unit of work.
            var mockUnitOfWork = new Mock<UnitOfWork>();

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });
            mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Register for the nation repo to return the list of nations.
            var nationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                new Nation[] { NationModels.GetValidNation() });
            mockUnitOfWork.RegisterMockRepository(nationRepo.Object);

            // Create the access request and fetch the available roles.
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var roles = AccessRequestNationalWorkflow.GetAvailableRoles(mockUnitOfWork.Object, accessRequest);

            // Ensure only the Head of Delegation roles is available.
            Assert.IsTrue(roles.Count().Equals(1));
            Assert.IsTrue(roles.Contains(AccountRole.HeadOfDelegation));
        }

        /// <summary>
        /// Ensures that approving a <see cref="AccountRole.HeadOfDelegation"/> user
        /// will update the other accounts, if it is the first to be approved.
        /// </summary>
        [TestMethod]
        public void Activate_GivenGroupWithHods_SetsRemainingAccountsToAwaitingApproval()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the invoker GM account/user and associated to the group.
            var accountInvoker = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create the to-be-activated HoD account and associated to the group.
            var accountBeingActivated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);
            accountBeingActivated.Status = AccountStatus.AwaitingActivation;

            // Create the to-be-updated HpD account and associated to the group.
            var accountBeingUpdated = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 3);
            accountBeingUpdated.Status = AccountStatus.AwaitingActivation;

            // Create the workflow for the account to-be-activated.
            var workflowWithMocks = GetWorkflowWithMocks(accountBeingActivated);

            // Activate the to-be-activated account.
            workflowWithMocks.Workflow.Activate(accountInvoker.User, AccountRole.HeadOfDelegation);

            // Ensure the account to-be-updated has been updated.
            Assert.AreEqual(accountBeingUpdated.Status, AccountStatus.AwaitingApproval);
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestBaseWorkflow.Reject"/> does not notify HoD or managers if the
        /// account is rejected before it is approved.
        /// </summary>
        [TestMethod]
        public void Reject_NotApproved_NoNotifications()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the account that is approved and will be rejected.
            var accountToReject = GetSampleAccountAwaitingApproval(groupMock.Object);
            accountToReject.Approved = false;

            // Create account for user that will be performing the rejection
            // (ensuring it has the same group as the account being rejected).
            var accountRejector = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountToReject);

            // Reject the user.
            workflowWithMocks.Workflow.Reject(accountRejector.User, "Sample reason.");

            // Ensure the mail handler has only been called once (the account being rejected).
            workflowWithMocks.MockMailHandler.Verify(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()), Times.Once);
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestBaseWorkflow.Reject"/> notifies HoD or managers if the
        /// account is rejected after it is approved.
        /// </summary>
        [TestMethod]
        public void Reject_Approved_Notifications()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the account that is approved and will be rejected.
            var accountToReject = GetSampleAccountAwaitingActivation(groupMock.Object);

            // Create account for user that will be performing the rejection
            // (ensuring it has the same group as the account being rejected).
            var accountRejector = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Create a HoD account that should be notified.
            var accountHodToNotify = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create a group manager account that should be notified
            // (using a different user to the manager that is performing the rejection).
            var accountManagerToNotify = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 4);

            // Create the workflow.
            var workflowWithMocks = GetWorkflowWithMocks(accountToReject);

            // Create a callback to store the email addresses that have been notified.
            var notifiedEmailAddresses = new MailAddressCollection();
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(message => notifiedEmailAddresses.Add(message.To.ToString()));

            // Reject the account.
            workflowWithMocks.Workflow.Reject(accountRejector.User, "Sample reason.");

            // Ensure the notified email addresses contains the accounts that should have been notified.
            CollectionAssert.Contains(notifiedEmailAddresses, accountHodToNotify.User.Email);
            CollectionAssert.Contains(notifiedEmailAddresses, accountManagerToNotify.User.Email);
        }

        /// <summary>
        /// Gets an instance of <see cref="AccessRequestNationalWorkflow"/> with mocked repositories.
        /// </summary>
        /// <param name="account">Account to use in the work flow.</param>
        /// <returns>Object containing work flow and the mocked repositories it was created with.</returns>
        private static WorkflowWithMockedRepos GetWorkflowWithMocks(Account account = null)
        {
            var workflowTestObject = AccessRequestTestShared.GetPreparedReposForMockWorkflow();
            workflowTestObject.Workflow = new AccessRequestNationalWorkflow(
                workflowTestObject.MockUnitOfWork.Object,
                workflowTestObject.MockUrlService.Object,
                workflowTestObject.MockMailHandler.Object,
                account);

            return workflowTestObject;
        }

        /// <summary>
        /// Gets a sample account which is waiting for a Head of Delegation to approve it.
        /// </summary>
        /// <param name="group">The group to assign the account to.</param>
        /// <param name="id">The account/user identifier to use.</param>
        /// <returns>Gets a sample account that is awaiting Head of Delegation approval.</returns>
        private Account GetSampleAccountAwaitingApproval(Group group, int id = 3)
        {
            var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.User, id);
            account.Status = AccountStatus.AwaitingApproval;
            account.Approved = false;
            return account;
        }

        /// <summary>
        /// Gets a sample account which is waiting for a Group Manager to activate it.
        /// </summary>
        /// <param name="group">The group to assign the account to.</param>
        /// <param name="id">The account/user identifier to use.</param>
        /// <returns>Sample account awaiting Group Manager activation.</returns>
        private Account GetSampleAccountAwaitingActivation(Group group, int id = 3)
        {
            var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.User, id);
            account.Status = AccountStatus.AwaitingActivation;
            account.Approved = true;
            return account;
        }
    }
}
