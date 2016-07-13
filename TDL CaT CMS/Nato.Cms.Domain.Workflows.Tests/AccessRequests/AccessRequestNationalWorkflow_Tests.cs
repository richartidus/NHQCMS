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
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.National);
            var workflowWithMocks = GetWorkflowWithMocks();
            var sampleExistingHodAccount = GetSampleAccountAwaitingHodApproval();
            sampleExistingHodAccount.Status = AccountStatus.Activated;
            sampleExistingHodAccount.Role = AccountRole.HeadOfDelegation;
            var sampleGroup = new CapabilityTeam("Group Name", 1)
            {
                Accounts = new List<Account> { sampleExistingHodAccount }
            };
            workflowWithMocks.MockGroupRepo.Setup(account => account.Get(It.IsAny<int>())).Returns(sampleGroup);

            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(
                    mailMessage => { passedMessage = mailMessage; });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account => { account.Group = AccessRequestTestShared.GetSampleGroups()[0]; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);
            workflowWithMocks.Workflow.NotifySubmission();

            var expectedUsers = AccessRequestTestShared.GetSampleUsers();
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(expectedUsers[0].Email)));
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[1].Email)));
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[2].Email)));
        }

        /// <summary>
        /// Ensures that a groups managers in a group are notified of a new access
        /// request when no HoD exists for the nation/group in the access request.
        /// </summary>
        [TestMethod]
        public void NotifyManagersIfNoHods_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.National);
            accessRequest.GroupId = 2;
            var workflowWithMocks = GetWorkflowWithMocks();
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(
                    mailMessage => { passedMessage = mailMessage; });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account => { account.Group = AccessRequestTestShared.GetSampleGroups()[1]; });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);
            workflowWithMocks.Workflow.NotifySubmission();

            var expectedUsers = AccessRequestTestShared.GetSampleUsers();
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[0].Email)));
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[1].Email)));
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(expectedUsers[2].Email)));
        }

        /// <summary>
        /// Ensures that the notify method throws an exception if no there are no users to notify.
        /// </summary>
        [TestMethod]
        public void NotifyThrowsIfNoUsers_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var workflowWithMocks = GetWorkflowWithMocks();
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account => { account.Group = AccessRequestTestShared.GetSampleGroups()[0]; });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Get(false))
                .Returns(new List<Account>());

            workflowWithMocks.Workflow.CreateRequest(accessRequest);
            try
            {
                workflowWithMocks.Workflow.NotifySubmission();
                Assert.Fail("Exception not thrown.");
            }
            catch (NoNotificationUsersException)
            {
            }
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

            workflowWithMocks.Workflow.CreateRequest(accessRequest);
            try
            {
                workflowWithMocks.Workflow.NotifySubmission();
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
            var account = GetSampleAccountAwaitingHodApproval();
            var workflowWithMocks = GetWorkflowWithMocks(account);

            workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[0], AccountRole.User);

            Assert.AreEqual(AccountStatus.AwaitingActivation, account.Status);
        }

        /// <summary>
        /// Ensures that approving an account notifies managers that they need to action the account.
        /// </summary>
        [TestMethod]
        public void ApproveAccountNotifiesManagers_Test()
        {
            var account = GetSampleAccountAwaitingHodApproval();
            var workflowWithMocks = GetWorkflowWithMocks(account);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(
                    mailMessage => { passedMessage = mailMessage; });

            workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[0], AccountRole.User);

            var expectedUsers = AccessRequestTestShared.GetSampleUsers();
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[0].Email)));
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(expectedUsers[1].Email)));
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[2].Email)));
        }

        /// <summary>
        /// Ensures that invalid invokers throw an exception when attempting to approve.
        /// </summary>
        [TestMethod]
        public void ApproveAccountThrowsOnInvalidInvoker_Test()
        {
            var account = GetSampleAccountAwaitingHodApproval();
            var workflowWithMocks = GetWorkflowWithMocks(account);

            try
            {
                workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[2], AccountRole.User);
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
            var account = GetSampleAccountAwaitingHodApproval();
            account.Status = AccountStatus.AwaitingActivation;
            var workflowWithMocks = GetWorkflowWithMocks(account);

            try
            {
                workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[0], AccountRole.User);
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
            var account = GetSampleAccountAwaitingActivation();
            var workflowWithMocks = GetWorkflowWithMocks(account);

            workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1]);

            Assert.AreEqual(AccountStatus.Activated, account.Status);
        }

        /// <summary>
        /// Ensures that activating an account without a membership user sends the creation link to the user.
        /// </summary>
        [TestMethod]
        public void ActivateAccountSendsTokenToUserOnNoMembership_Test()
        {
            var account = GetSampleAccountAwaitingActivation();
            account.User.AspNetMembershipId = null;
            var workflowWithMocks = GetWorkflowWithMocks(account);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(handler => handler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(message => { passedMessage = message; });

            workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1]);

            Assert.IsTrue(passedMessage.Body.Contains(account.User.CreationToken));
        }

        /// <summary>
        /// Ensures that activating an account with a membership user sends a notification to the user.
        /// </summary>
        [TestMethod]
        public void ActivateAccountNotifiesUserOnMembership_Test()
        {
            var account = GetSampleAccountAwaitingActivation();
            account.User.AspNetMembershipId = Guid.NewGuid();
            var workflowWithMocks = GetWorkflowWithMocks(account);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(handler => handler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(message => { passedMessage = message; });

            workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1]);

            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(account.User.Email)));
        }

        /// <summary>
        /// Ensures an exception is thrown if no user type is defined when a HoD was unable to set one.
        /// </summary>
        [TestMethod]
        public void ActivateThrowsOnNullUserTypeIfNoHodApproval_Test()
        {
            var account = GetSampleAccountAwaitingActivation();
            account.Approved = false;
            var workflowWithMocks = GetWorkflowWithMocks(account);

            try
            {
                workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1]);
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

            var account = GetSampleAccountAwaitingActivation();
            account.Approved = false;
            var workflowWithMocks = GetWorkflowWithMocks(account);

            workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1], TARGET_ROLE);

            Assert.AreEqual(TARGET_ROLE, account.Role);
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
            var headOfDelegationAccount = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);

            var mockUnitOfWork = new Mock<UnitOfWork>();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();

            var nationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                new Nation[] { NationModels.GetValidNation() });
            var group = GroupModels.GetValidCapabilityTeam();
            group.Accounts = new List<Account> { headOfDelegationAccount };
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new Group[] { group });

            mockUnitOfWork.RegisterMockRepository(nationRepo.Object);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);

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
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();

            var nation = NationModels.GetValidNation();
            var nationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                new Nation[] { nation });

            var headOfDelegationAccount = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation);
            headOfDelegationAccount.Setup(account => account.User.Nationality).Returns(new Nation("Example Nationality", 66));
            var group = GroupModels.GetValidCapabilityTeam();
            group.Accounts = new List<Account> { headOfDelegationAccount.Object };
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new Group[] { group });

            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.RegisterMockRepository(nationRepo.Object);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);

            var roles = AccessRequestNationalWorkflow.GetAvailableRoles(mockUnitOfWork.Object, accessRequest);

            Assert.IsTrue(roles.Count().Equals(1));
            Assert.IsTrue(roles.Contains(AccountRole.HeadOfDelegation));
        }

        /// <summary>
        /// Ensures that approving a <see cref="AccountRole.LimitedHeadOfDelegation"/> or <see cref="AccountRole.HeadOfDelegation"/> user
        /// will update the other accounts, if it is the first to be approved.
        /// </summary>
        [TestMethod]
        public void Activate_GivenGroupWithHods_SetsRemainingAccountsToAwaitingApproval()
        {
            // Create user that is invoking the approval request.
            var invoker = UserModels.GetValidUser();
            var invokerAccount = AccountModels.GetValidAccount(AccountRole.GroupManager);
            invoker.Accounts = new List<Account>()
            {
                invokerAccount
            };

            // Create user being activated and set ASP.NET membership ID to prevent need to create user account / password.
            var userBeingActivated = UserModels.GetValidUser();
            userBeingActivated.AspNetMembershipId = Guid.NewGuid();

            // Account that is being activated.
            var accountBeingActivated = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation);
            accountBeingActivated.Object.Status = AccountStatus.AwaitingActivation;
            accountBeingActivated.SetupGet(account => account.User).Returns(userBeingActivated);

            // Account that will be updated to need HoD approval.
            var accountBeingUpdated = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            accountBeingUpdated.Status = AccountStatus.AwaitingActivation;

            // Place samples in mocked repository.
            var samples = new List<Account>
            {
                invokerAccount,
                accountBeingActivated.Object,
                accountBeingUpdated
            };
            var mockAccountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(samples);

            var workflowWithMocks = GetWorkflowWithMocks(accountBeingActivated.Object);
            workflowWithMocks.MockUnitOfWork.RegisterMockRepository(mockAccountRepository.Object);
            workflowWithMocks.Workflow.Activate(invoker, AccountRole.HeadOfDelegation);

            Assert.AreEqual(accountBeingUpdated.Status, AccountStatus.AwaitingApproval);
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestBaseWorkflow.Reject"/> does not notify HoD or managers if the
        /// account is rejected before it is approved.
        /// </summary>
        [TestMethod]
        public void Reject_NotApproved_NoNotifications()
        {
            var account = GetSampleAccountAwaitingHodApproval();
            var workflowWithMocks = GetWorkflowWithMocks(account);

            var rejector = UserModels.GetValidUser();
            rejector.Accounts = new List<Account>
            {
                AccountModels.GetValidAccount(AccountRole.HeadOfDelegation)
            };

            workflowWithMocks.Workflow.Reject(rejector, "Sample reason.");

            workflowWithMocks.MockMailHandler.Verify(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()), Times.Once);
        }

        /// <summary>
        /// Ensures <see cref="AccessRequestBaseWorkflow.Reject"/> notifies HoD or managers if the
        /// account is rejected after it is approved.
        /// </summary>
        [TestMethod]
        public void Reject_Approved_Notifications()
        {
            // Create the account that is approved and will be rejected.
            var accountToReject = GetSampleAccountAwaitingActivation();

            // Create account for user that will be performing the rejection
            // (ensuring it has the same group as the account being rejected).
            var rejectorAccount = AccountModels.GetValidAccount();
            rejectorAccount.Group = AccessRequestTestShared.GetSampleGroups()[0];

            // Assign the rejector account to the user performing the rejection.
            var rejector = UserModels.GetValidUser();
            rejector.Accounts = new[] { rejectorAccount };

            // Create a HoD account that should be notified.
            var hodToNotify = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);

            // Create a group manager account that should be notified
            // (using a different user to the manager that is performing the rejection).
            var otherManagerUser = UserModels.GetValidUser(2);
            var managerToNotify = AccountModels.GetValidAccount();
            managerToNotify.User = otherManagerUser;

            var workflowWithMocks = GetWorkflowWithMocks(accountToReject);

            // Create an account repository which has the above mocked accounts in it, and assign to workflow.
            var accountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                new[] { accountToReject, rejectorAccount, hodToNotify, managerToNotify });
            workflowWithMocks.MockUnitOfWork.RegisterMockRepository(accountRepository.Object);

            // Create a callback to store the email addresses that have been notified.
            var notifiedEmailAddresses = new MailAddressCollection();
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>(message => notifiedEmailAddresses.Add(message.To.ToString()));

            workflowWithMocks.Workflow.Reject(rejector, "Sample reason.");

            // Ensure the notified email addresses contains the accounts that should have been notified.
            CollectionAssert.Contains(notifiedEmailAddresses, hodToNotify.User.Email);
            CollectionAssert.Contains(notifiedEmailAddresses, managerToNotify.User.Email);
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
        /// Gets a sample account which is waiting for a HoD to approve it.
        /// </summary>
        /// <returns>Gets a sample account that is awaiting approval from a head of delegation.</returns>
        private Account GetSampleAccountAwaitingHodApproval()
        {
            var user = UserModels.GetValidUser();
            user.Nationality = NationModels.GetValidNation();

            var account = new Account(10)
            {
                User = user,
                Group = AccessRequestTestShared.GetSampleGroups()[0],
                Status = AccountStatus.AwaitingApproval,
                Approved = false,
                Role = AccountRole.User
            };

            return account;
        }

        /// <summary>
        /// Gets a sample account which is waiting for a manager to activate it.
        /// </summary>
        /// <returns>Sample account awaiting manager activation.</returns>
        private Account GetSampleAccountAwaitingActivation()
        {
            var account = new Account(10)
            {
                User = new User
                {
                    Nationality = NationModels.GetValidNation(),
                    Email = "test@email.com"
                },
                Group = AccessRequestTestShared.GetSampleGroups()[0],
                Status = AccountStatus.AwaitingActivation,
                Approved = true
            };

            return account;
        }
    }
}
