using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the <see cref="AccessRequestIndustryWorkflow"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestIndustryWorkflow_Tests
    {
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
            var mockWorkflow = GetWorkflowWithMocks();

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(new Mock<Account>().Object).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensures that a new <see cref="User"/> is saved when the <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> method is called.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_SavesUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()));
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            mockWorkflow.MockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()), Times.Once());
        }

        /// <summary>
        /// Ensures that a new <see cref="Account"/> is saved when the <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> method is called.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_SavesNewAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()));
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            mockWorkflow.MockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()), Times.Once());
        }

        /// <summary>
        /// Ensures that if the request's <see cref="IAccessRequest.RankId"/> field is populated, this is used to populate the
        /// saved user's <see cref="User.NatoRankTitle"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequestWithRankId_StoresRankIdInNatoRankTitle()
        {
            const int testRankId = 1;

            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            accessRequest.RankId = testRankId;
            accessRequest.TitleId = null;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(testRankId, mockWorkflow.SavedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that if the request's <see cref="IAccessRequest.TitleId"/> field is populated, this is used to populate
        /// the saved user's <see cref="User.NatoRankTitle"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequestWithTitleId_StoresTitleIdInNatoRankTitle()
        {
            const int testTitleId = 1;

            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            accessRequest.TitleId = testTitleId;
            accessRequest.RankId = null;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(testTitleId, mockWorkflow.SavedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that if the request's <see cref="IAccessRequest.SubStatus"/> field is null, and the status is <see cref="Statuses.Industry"/>,
        /// the saved user's <see cref="User.SubStatus"/> is set to null.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenSubStatusNull_StoresNullSubStatus()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);
            accessRequest.SubStatus = null;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.IsNull(mockWorkflow.SavedUser.SubStatus);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the user object, upon saving by creating
        /// a new request.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_RequestMapsToUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(accessRequest.TitleId, mockWorkflow.SavedUser.NatoRankTitle.Id);
            Assert.AreEqual(accessRequest.LastName, mockWorkflow.SavedUser.LastName);
            Assert.AreEqual(accessRequest.FirstName, mockWorkflow.SavedUser.FirstName);
            Assert.AreEqual(accessRequest.NationId, mockWorkflow.SavedUser.Nationality.Id);
            Assert.AreEqual(accessRequest.Status, mockWorkflow.SavedUser.Status);
            Assert.AreEqual(accessRequest.Organisation, mockWorkflow.SavedUser.Organisation);
            Assert.AreEqual(accessRequest.Position, mockWorkflow.SavedUser.Position);
            Assert.AreEqual(accessRequest.AddressLine1, mockWorkflow.SavedUser.AddressLine1);
            Assert.AreEqual(accessRequest.AddressLine2, mockWorkflow.SavedUser.AddressLine2);
            Assert.AreEqual(accessRequest.City, mockWorkflow.SavedUser.City);
            Assert.AreEqual(accessRequest.State, mockWorkflow.SavedUser.State);
            Assert.AreEqual(accessRequest.ZipCode, mockWorkflow.SavedUser.ZipCode);
            Assert.AreEqual(accessRequest.CountryId, mockWorkflow.SavedUser.Country.Id);
            Assert.AreEqual(accessRequest.Email, mockWorkflow.SavedUser.Email);
            Assert.AreEqual(accessRequest.Phone, mockWorkflow.SavedUser.Phone);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the account object.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenRequest_RequestMapsToAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(mockWorkflow.SavedUser, mockWorkflow.SavedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, mockWorkflow.SavedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, mockWorkflow.SavedAccount.Role);
            Assert.AreEqual(false, mockWorkflow.SavedAccount.Approved);
            Assert.AreEqual(false, mockWorkflow.SavedAccount.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the account object.
        /// </summary>
        [TestMethod]
        public void CreateRequestForExistingUser_GivenRequestAndUser_RequestMapsToAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var user = UserModels.GetValidUser();
            var group = GroupModels.GetValidCapabilityTeam();

            var accessRequest = AccessRequest.CreateAccessRequestForExistingUser(user, group);
            accessRequest.UserType = AccountRole.User;
            accessRequest.Reason = "I wish to have access.";

            // Act.
            mockWorkflow.Workflow.CreateRequestForExistingUser(accessRequest, user);

            // Arrange.
            Assert.AreEqual(user, mockWorkflow.SavedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, mockWorkflow.SavedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, mockWorkflow.SavedAccount.Role);
            Assert.AreEqual(false, mockWorkflow.SavedAccount.Approved);
            Assert.AreEqual(false, mockWorkflow.SavedAccount.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.GroupManager"/> users are notified when <see cref="AccountRole.HeadOfDelegation"/> users
        /// do not exist to notify.
        /// </summary>
        [TestMethod]
        public void NotifySubmission_IfNoHod_NotifyGroupManagers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that the <see cref="AccessRequestBaseWorkflow.NotifySubmission"/> method notifies <see cref="AccountRole.HeadOfDelegation"/>
        /// users that a new access request has been created.
        /// </summary>
        [TestMethod]
        public void NotifySubmission_IfHodUsersExist_NotifyHod()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountHeadOfDelegation.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling the <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> method sets the account to
        /// <see cref="AccountStatus.AwaitingActivation"/>.
        /// </summary>
        [TestMethod]
        public void Approve_UponCall_SetsAccountToAwaitingActivation()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
            Assert.IsTrue(mockWorkflow.SavedAccount.Approved);
        }

        /// <summary>
        /// Ensures that when an account has been approved, the <see cref="AccountRole.GroupManager"/> users within the
        /// group are informed.
        /// </summary>
        [TestMethod]
        public void Approve_UponCall_NotifiesGroupManagers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that if a user with the incorrect permission attempts to approve an account,
        /// an <see cref="UnauthorizedAccessException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Approve_UponIncorrectApprovingUser_ThrowsUnauthorisedException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountGroupManager.User, AccountRole.User);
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
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(accountHeadOfDelegation.User, AccountRole.User);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that when the <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> method
        /// is called, the account is activated.
        /// </summary>
        [TestMethod]
        public void Activate_UponCall_ActivatesAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(AccountStatus.Activated, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that when the <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> method
        /// is called, the user is notified.
        /// </summary>
        [TestMethod]
        public void Activate_UponCall_NotifiesUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.Industry);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(accessRequest.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Gets an instance of <see cref="AccessRequestIndustryWorkflow"/> with mocked repositories.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to use in the work flow.</param>
        /// <returns>Object containing work flow and the mocked repositories it was created with.</returns>
        private WorkflowWithMockedRepos GetWorkflowWithMocks(Account account = null)
        {
            var mockWorkflow = AccessRequestTestShared.GetPreparedReposForMockWorkflow();

            mockWorkflow.Workflow = new AccessRequestIndustryWorkflow(
                mockWorkflow.MockUnitOfWork.Object,
                mockWorkflow.MockUrlService.Object,
                mockWorkflow.MockMailHandler.Object,
                account);

            return mockWorkflow;
        }
    }
}
