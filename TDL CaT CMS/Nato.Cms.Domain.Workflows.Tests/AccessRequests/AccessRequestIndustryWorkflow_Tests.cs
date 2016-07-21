using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the <see cref="AccessRequestIndustryWorkflow"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestIndustryWorkflow_Tests
    {
        /// <summary>
        /// Mock unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Mock URL service for use in tests.
        /// </summary>
        private Mock<IUrlService> _mockUrlService;

        /// <summary>
        /// Mock mail handler for use in tests.
        /// </summary>
        private Mock<IMailHandler> _mockMailHandler;

        /// <summary>
        /// Perform processes at the start of each test.
        /// </summary>
        [TestInitialize]
        public void OnTestInitialize()
        {
            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _mockUrlService = new Mock<IUrlService>();
            _mockMailHandler = new Mock<IMailHandler>();

            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoRankTitleSetup().Object);
            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);
        }

        /// <summary>
        /// Ensure that requesting the available roles for an access request returns the correct roles.
        /// </summary>
        [TestMethod]
        public void GetAvailableRolesForRequest_GivenValidWorkflow_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.User };

            // Act.
            var actualRoles = AccessRequestIndustryWorkflow.GetAvailableRoles().ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that requesting the available roles for an account returns the correct roles when the <see cref="AccessRequestBaseWorkflow.GetAvailableRoles(Account)"/> is called.
        /// </summary>
        [TestMethod]
        public void GetAvailableRolesForAccount_GivenValidWorkflow_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.User };
            var workflow = CreateIndustryWorfklow();

            // Act.
            var actualRoles = workflow.GetAvailableRoles(new Mock<Account>().Object).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensures that a user is saved when the <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> method
        /// is called.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_SavesUser()
        {
            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()));
            var workflow = CreateIndustryWorfklow();

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            _mockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()), Times.Once());
        }

        /// <summary>
        /// Ensures that a new account is saved when the <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> method
        /// is called.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_SavesNewAccount()
        {
            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()));
            var workflow = CreateIndustryWorfklow();

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            _mockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()), Times.Once());
        }

        /// <summary>
        /// Ensures that if the request's <see cref="IAccessRequest.RankId"/> field is populated, this is used to populate the
        /// saved user's <see cref="User.NatoRankTitle"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequestWithRankId_StoresRankIdInNatoRankTitle()
        {
            const int testRankId = 1;

            var workflow = CreateIndustryWorfklow();
            var savedUser = default(User);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            accessRequest.RankId = testRankId;
            accessRequest.TitleId = null;

            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { savedUser = userSaved; });

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            Assert.AreEqual(testRankId, savedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that if the request's <see cref="IAccessRequest.TitleId"/> field is populated, this is used to populate
        /// the saved user's <see cref="User.NatoRankTitle"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequestWithTitleId_StoresTitleIdInNatoRankTitle()
        {
            const int testTitleId = 1;

            var workflow = CreateIndustryWorfklow();
            var savedUser = default(User);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            accessRequest.TitleId = testTitleId;
            accessRequest.RankId = null;

            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { savedUser = userSaved; });

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            Assert.AreEqual(testTitleId, savedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that if the request's <see cref="IAccessRequest.SubStatus"/> field is null, and the status is <see cref="Statuses.Industry"/>,
        /// the saved user's <see cref="User.SubStatus"/> is set to null.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenSubStatusNull_StoresNullSubStatus()
        {
            var workflow = CreateIndustryWorfklow();
            var savedUser = default(User);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = Statuses.Industry;
            accessRequest.SubStatus = null;
            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(user => { savedUser = user; });

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            Assert.IsNull(savedUser.SubStatus);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the user object, upon saving by creating
        /// a new request.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_RequestMapsToUser()
        {
            var savedUser = default(User);
            var workflow = CreateIndustryWorfklow();

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(user => { savedUser = user; });

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            Assert.AreEqual(accessRequest.TitleId, savedUser.NatoRankTitle.Id);
            Assert.AreEqual(accessRequest.LastName, savedUser.LastName);
            Assert.AreEqual(accessRequest.FirstName, savedUser.FirstName);
            Assert.AreEqual(accessRequest.NationId, savedUser.Nationality.Id);
            Assert.AreEqual(accessRequest.Status, savedUser.Status);
            Assert.AreEqual(accessRequest.Organisation, savedUser.Organisation);
            Assert.AreEqual(accessRequest.Position, savedUser.Position);
            Assert.AreEqual(accessRequest.AddressLine1, savedUser.AddressLine1);
            Assert.AreEqual(accessRequest.AddressLine2, savedUser.AddressLine2);
            Assert.AreEqual(accessRequest.City, savedUser.City);
            Assert.AreEqual(accessRequest.State, savedUser.State);
            Assert.AreEqual(accessRequest.ZipCode, savedUser.ZipCode);
            Assert.AreEqual(accessRequest.CountryId, savedUser.Country.Id);
            Assert.AreEqual(accessRequest.Email, savedUser.Email);
            Assert.AreEqual(accessRequest.Phone, savedUser.Phone);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the account object.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_RequestMapsToAccount()
        {
            var savedAccount = default(Account);
            var savedUser = default(User);
            var workflow = CreateIndustryWorfklow();

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(user => { savedUser = user; });
            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { savedAccount = account; });

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequest(accessRequest);

            Assert.AreEqual(savedUser, savedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, savedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, savedAccount.Role);
            Assert.AreEqual(false, savedAccount.Approved);
            Assert.AreEqual(false, savedAccount.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the account object.
        /// </summary>
        [TestMethod]
        public void CreateRequestForExistingUser_GivenRequestAndUser_RequestMapsToAccount()
        {
            var savedAccount = default(Account);
            var user = UserModels.GetValidUser();
            var workflow = CreateIndustryWorfklow();
            var group = GroupModels.GetValidCapabilityTeam();

            var accessRequest = AccessRequest.CreateAccessRequestForExistingUser(user, group);
            accessRequest.UserType = AccountRole.User;
            accessRequest.Reason = "I wish to have access.";

            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { savedAccount = account; });

            AttachToMailSenderEmail(new List<string>());
            workflow.CreateRequestForExistingUser(accessRequest, user);

            Assert.AreEqual(user, savedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, savedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, savedAccount.Role);
            Assert.AreEqual(false, savedAccount.Approved);
            Assert.AreEqual(false, savedAccount.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.GroupManager"/> users are notified when <see cref="AccountRole.HeadOfDelegation"/> users
        /// do not exist to notify.
        /// </summary>
        [TestMethod]
        public void NotifySubmission_IfNoHod_NotifyGroupManagers()
        {
            var group = GroupModels.GetValidCapabilityTeam();
            var groupManagersNotifiedEmails = new List<string>();
            AttachToMailSenderEmail(groupManagersNotifiedEmails);

            var workflow = CreateIndustryWorfklow();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            workflow.CreateRequest(accessRequest);

            if (groupManagersNotifiedEmails.Any() == false)
            {
                Assert.Fail("Group Managers were not sent a notification.");
            }

            foreach (var email in groupManagersNotifiedEmails)
            {
                Assert.IsTrue(group.Accounts.Any(account => account.User.Email == email));
            }
        }

        /// <summary>
        /// Ensures that the <see cref="AccessRequestIndustryWorkflow.NotifySubmission"/> method notifies <see cref="AccountRole.HeadOfDelegation"/>
        /// users that a new access request has been created.
        /// </summary>
        [TestMethod]
        public void NotifySubmission_IfHodUsersExist_NotifyHod()
        {
            var group = GroupModels.GetValidCapabilityTeam();
            group.Accounts = GetHeadOfDelegationAccounts().ToList();

            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new Group[] { group });
            _mockUnitOfWork.RegisterMockRepository(groupRepo.Object);

            var headOfDelegationsNotifiedEmails = new List<string>();
            AttachToMailSenderEmail(headOfDelegationsNotifiedEmails);

            var workflow = CreateIndustryWorfklow();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            workflow.CreateRequest(accessRequest);

            if (headOfDelegationsNotifiedEmails.Any() == false)
            {
                Assert.Fail("Head of Delegations were not sent a notification.");
            }

            foreach (var email in headOfDelegationsNotifiedEmails)
            {
                Assert.IsTrue(group.Accounts.Any(account => account.User.Email == email));
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> method sets the account to
        /// <see cref="AccountStatus.AwaitingActivation"/>.
        /// </summary>
        [TestMethod]
        public void Approve_UponCall_SetsAccountToAwaitingActivation()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });
            _mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Register for the account repo to return the list of group accounts and keep track of the newly created account.
            var savedAccount = default(Account);
            var mockAccountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(groupAccounts);
            mockAccountRepo.Setup(repository => repository.Save(It.IsAny<Account>()))
                .Callback<Account>(account => { savedAccount = account; });
            _mockUnitOfWork.RegisterMockRepository(mockAccountRepo.Object);

            // Create the approving account.
            var approvingAccount = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Keep track of the emails sent.
            AttachToMailSenderEmail(new List<string>());

            // Create the workflow/access request.
            var workflow = CreateIndustryWorfklow();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            workflow.CreateRequest(accessRequest);

            // Approve the account.
            workflow.Approve(approvingAccount.User, AccountRole.User);

            // Ensure the newly created account has been approved.
            Assert.IsTrue(savedAccount.Status == AccountStatus.AwaitingActivation);
            Assert.IsTrue(savedAccount.Approved);
        }

        /// <summary>
        /// Ensures that when an account has been approved, the <see cref="AccountRole.GroupManager"/> users within the
        /// group are informed.
        /// </summary>
        [TestMethod]
        public void Approve_UponCall_NotifiesGroupManagers()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });
            _mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);

            // Create the approving account.
            var approvingAccount = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the group manager to be notified account.
            var accountManagerToNotify = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Keep track of the emails sent.
            var groupManagersNotifiedEmails = new List<string>();
            AttachToMailSenderEmail(groupManagersNotifiedEmails);

            // Create the workflow/access request.
            var workflowMock = CreateIndustryWorfklow();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            workflowMock.CreateRequest(accessRequest);

            // Reset any previous captured emails.
            groupManagersNotifiedEmails.Clear();

            // Approve the account.
            workflowMock.Approve(approvingAccount.User, AccountRole.User);

            // Check the correct emails are sent.
            if (groupManagersNotifiedEmails.Any() == false)
            {
                Assert.Fail("No Group Managers were notified.");
            }

            foreach (var email in groupManagersNotifiedEmails)
            {
                Assert.IsTrue(accountManagerToNotify.User.Email.Equals(email));
            }
        }

        /// <summary>
        /// Ensures that if a user with the incorrect permission attempts to approve an account,
        /// an <see cref="UnauthorizedAccessException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Approve_UponIncorrectApprovingUser_ThrowsUnauthorisedException()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the approving account.
            var approvingAccount = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.GroupManager, 1);

            // Keep track of the emails sent.
            AttachToMailSenderEmail(new List<string>());

            // Create the workflow/access request.
            var workflow = CreateIndustryWorfklow();
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            workflow.CreateRequest(accessRequest);

            try
            {
                workflow.Approve(approvingAccount.User, AccountRole.User);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that if a user with the incorrect permission attempts to activate an account,
        /// an <see cref="UnauthorizedAccessException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Activate_UponIncorrectApprovingUser_ThrowsUnauthorisedException()
        {
            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Create the approving account.
            var approvingAccount = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the access request for an Industry yser.
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Create the workflow/access request.
            AttachToMailSenderEmail(new List<string>());
            var workflow = CreateIndustryWorfklow();
            workflow.CreateRequest(accessRequest);

            try
            {
                workflow.Activate(approvingAccount.User, AccountRole.User);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that when the <see cref="AccessRequestIndustryWorkflow.Activate(User, AccountRole?)"/> method
        /// is called, the account is activated.
        /// </summary>
        [TestMethod]
        public void Activate_UponCall_ActivatesAccount()
        {
            var user = UserModels.GetValidUser();
            user.AspNetMembershipId = Guid.NewGuid();
            var existingAccount = AccountModels.GetValidAccountMock(AccountRole.User);
            existingAccount.Object.Status = AccountStatus.AwaitingActivation;
            existingAccount.Setup(account => account.User).Returns(user);

            AttachToMailSenderEmail(new List<string>());
            var activatedAccount = AccountModels.GetValidAccount(AccountRole.GroupManager);
            var approvingAccounts = GetGroupManagerAccounts();
            var accountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(approvingAccounts);
            accountRepo.Setup(repository => repository.Save(It.IsAny<Account>()))
                .Callback<Account>(account => { activatedAccount = account; });
            _mockUnitOfWork.RegisterMockRepository(accountRepo.Object);

            var workflow = CreateIndustryWorfklow(existingAccount.Object);
            workflow.Activate(activatedAccount.User, AccountRole.User);

            Assert.AreEqual(activatedAccount.Status, AccountStatus.Activated);
        }

        /// <summary>
        /// Ensures that when the <see cref="AccessRequestIndustryWorkflow.Activate(User, AccountRole?)"/> method
        /// is called, the user is notified.
        /// </summary>
        [TestMethod]
        public void Activate_UponCall_NotifiesUser()
        {
            var activatingAccount = AccountModels.GetValidAccount(AccountRole.User);
            var usersEmailed = new List<string>();
            var user = UserModels.GetValidUser();
            user.AspNetMembershipId = Guid.NewGuid();

            var existingAccount = AccountModels.GetValidAccountMock(AccountRole.User);
            existingAccount.Object.Status = AccountStatus.AwaitingActivation;
            existingAccount.Setup(account => account.User).Returns(user);

            AttachToMailSenderEmail(usersEmailed);

            var approvingAccounts = GetGroupManagerAccounts();
            var accountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(approvingAccounts);
            _mockUnitOfWork.RegisterMockRepository(accountRepo.Object);

            var workflow = CreateIndustryWorfklow(existingAccount.Object);
            workflow.Activate(activatingAccount.User, AccountRole.User);

            if (usersEmailed.Any() == false)
            {
                Assert.Fail("User was not notified of account activation.");
            }

            if (usersEmailed.Count > 1)
            {
                Assert.Fail("More than one user was notified.");
            }

            Assert.IsTrue(existingAccount.Object.User.Email.Equals(usersEmailed.First()));
        }

        /// <summary>
        /// Return the users emailed when the <see cref="IMailHandler.SendMessage(MailMessage)"/> method is called.
        /// </summary>
        /// <param name="emailList">Users that were sent emails using the <see cref="IMailHandler.SendMessage(MailMessage)"/>
        /// method. </param>
        private void AttachToMailSenderEmail(List<string> emailList)
        {
            _mockMailHandler.Setup(handler => handler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
               .Returns<string, string>((recepient, secondRecepient) =>
               {
                   emailList.Add(recepient);
                   return new MailMessage();
               });
        }

        /// <summary>
        /// Create a new <see cref="AccessRequestIndustryWorkflow"/> for use in tests.
        /// </summary>
        /// <param name="account">Account the work flow is for. Null if the work flow is for a new access request.</param>
        /// <returns>New <see cref="AccessRequestIndustryWorkflow"/> for use in tests.</returns>
        private AccessRequestIndustryWorkflow CreateIndustryWorfklow(Account account = null)
        {
            return new AccessRequestIndustryWorkflow(
                _mockUnitOfWork.Object,
                _mockUrlService.Object,
                _mockMailHandler.Object,
                account);
        }

        /// <summary>
        /// Return a list of <see cref="AccountRole.GroupManager"/> accounts.
        /// </summary>
        /// <returns>List of <see cref="AccountRole.GroupManager"/> accounts.</returns>
        private IEnumerable<Account> GetGroupManagerAccounts()
        {
            var groupManagers = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.GroupManager),
                AccountModels.GetValidAccount(AccountRole.GroupManager),
                AccountModels.GetValidAccount(AccountRole.GroupManager)
            };

            foreach (var groupManager in groupManagers)
            {
                groupManager.User.Email = $"{Guid.NewGuid()}@example.com";
            }

            return groupManagers;
        }

        /// <summary>
        /// Retrieve a list of <see cref="AccountRole.GroupManager"/> accounts.
        /// </summary>
        /// <returns>Head of delegation accounts</returns>
        private IEnumerable<Account> GetHeadOfDelegationAccounts()
        {
            var headOfDelegations = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.HeadOfDelegation),
                AccountModels.GetValidAccount(AccountRole.HeadOfDelegation)
            };

            foreach (var headOfDelegation in headOfDelegations)
            {
                headOfDelegation.User.Email = $"{Guid.NewGuid()}@example.com";
            }

            return headOfDelegations;
        }
    }
}
