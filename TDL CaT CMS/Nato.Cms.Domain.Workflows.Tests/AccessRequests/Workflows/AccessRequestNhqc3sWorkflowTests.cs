using System;
using System.Collections.Generic;
using System.Linq;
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

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests.Workflows
{
    /// <summary>
    /// Tests for the <see cref="AccessRequestNhqc3sWorkflow"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestNhqc3sWorkflowTests
    {
        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are no <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestGroupManagerEmpty_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            var actualRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are no valid <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestGroupManagerForDifferentGroupManager_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNhqc3s();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidCapabilityTeam(), AccountRole.GroupManager, 1);

            // Act.
            var actualRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are no activated <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestGroupManagerUnactivated_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNhqc3s();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            accountGroupManager.Status = AccountStatus.AwaitingApproval;

            // Act.
            var actualRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are valid <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestGroupManagerExist_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager, AccountRole.User };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNhqc3s();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            // Act.
            var actualRoles = AccessRequestNhqc3sWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are no <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountGroupManagerEmpty_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are no valid <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountGroupManagerForDifferentGroup_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidCapabilityTeam(), AccountRole.GroupManager, 1);

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are no activated <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountGroupManagerUnactivated_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            accountGroupManager.Status = AccountStatus.AwaitingActivation;

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNhqc3sWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are valid <see cref="AccountRole.GroupManager"/>s.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountGroupManagerExist_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.GroupManager, AccountRole.User };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> calls <see cref="GenericRepository{User}.Save(User)"/>.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequest_SavesUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()));

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            mockWorkflow.MockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()), Times.Once());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> calls <see cref="GenericRepository{Account}.Save(Account)"/>.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequest_SavesNewAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()));

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            mockWorkflow.MockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()), Times.Once());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingActivation"/> when <see cref="AccountRole.GroupManager"/>s is available.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequest_AwaitingActivationAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingActivation"/> when no valid <see cref="AccountRole.GroupManager"/>s is available.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestDifferentGroupManager_AwaitingActivationAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidCapabilityTeam(), AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingActivation"/> when no <see cref="AccountRole.GroupManager"/>s available.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestNoGroupManager_AwaitingActivationAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that if the <see cref="IAccessRequest.RankId"/> field is populated, this populates the <see cref="User.NatoRankTitle"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestWithRank_StoresRankInNatoRankTitle()
        {
            const int testRankId = 1;

            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();
            accessRequest.RankId = testRankId;
            accessRequest.TitleId = null;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(testRankId, mockWorkflow.SavedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that if the <see cref="IAccessRequest.TitleId"/> field is populated, this populates the <see cref="User.NatoRankTitle"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestWithTitle_StoresTitleInNatoRankTitle()
        {
            const int testTitleId = 1;

            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();
            accessRequest.RankId = null;
            accessRequest.TitleId = testTitleId;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(testTitleId, mockWorkflow.SavedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that if the <see cref="IAccessRequest.SubStatus"/> field is null, this does not populate the <see cref="User.SubStatus"/> property.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestWithSubStatusNull_StoresNullInSubStatus()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();
            accessRequest.SubStatus = null;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.IsNull(mockWorkflow.SavedUser.SubStatus);
        }

        /// <summary>
        /// Ensures that all relevant properties correctly map from the <see cref="AccessRequest"/> to the <see cref="User"/> object.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenValidAccessRequest_FieldsMapToUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(accessRequest.TitleId, mockWorkflow.SavedUser.NatoRankTitle.Id);
            Assert.AreEqual(accessRequest.LastName, mockWorkflow.SavedUser.LastName);
            Assert.AreEqual(accessRequest.FirstName, mockWorkflow.SavedUser.FirstName);
            Assert.AreEqual(accessRequest.NationId, mockWorkflow.SavedUser.Nationality.Id);
            Assert.AreEqual(accessRequest.Status, mockWorkflow.SavedUser.Status);
            Assert.AreEqual(mockWorkflow.SupportStaff.Name, mockWorkflow.SavedUser.Organisation);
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
        /// Ensures that all relevant properties correctly map from the <see cref="AccessRequest"/> to the <see cref="Account"/> object.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenValidAccessRequest_FieldsMapToAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(userSaved => { mockWorkflow.SavedUser = userSaved; });
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(mockWorkflow.SavedUser, mockWorkflow.SavedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, mockWorkflow.SavedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, mockWorkflow.SavedAccount.Role);
            Assert.IsFalse(mockWorkflow.SavedAccount.Approved);
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that all relevant properties correctly map from the <see cref="AccessRequest"/> and <see cref="User"/> to the <see cref="Account"/> object.
        /// </summary>
        [TestMethod]
        public void CreateRequestForExistingUser_GivenValidAccessRequestAndUser_FieldsMapToAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var user = UserModels.GetValidUser();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = AccessRequest.CreateAccessRequestForExistingUser(user, mockWorkflow.Group);
            accessRequest.UserType = AccountRole.User;
            accessRequest.Reason = "I wish to have access.";

            // Act.
            mockWorkflow.Workflow.CreateRequestForExistingUser(accessRequest, user);

            // Arrange.
            Assert.AreEqual(user, mockWorkflow.SavedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, mockWorkflow.SavedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, mockWorkflow.SavedAccount.Role);
            Assert.IsFalse(mockWorkflow.SavedAccount.Approved);
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="User.SuperUser"/>s when there are no <see cref="AccountRole.GroupManager"/>s to notify.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GroupManagerEmpty_NotifiesSuperUsers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var superUser = UserModels.GetValidSuperUser();
            mockWorkflow.MockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(new List<User> { superUser }).Object);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(superUser.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="User.SuperUser"/>s when there are no valid <see cref="AccountRole.GroupManager"/> to notify.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GroupManagerForDifferentGroup_NotifiesSuperUsers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var superUser = UserModels.GetValidSuperUser();
            mockWorkflow.MockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(new List<User> { superUser }).Object);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(superUser.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="User.SuperUser"/>s when there are no activated <see cref="AccountRole.GroupManager"/> to notify.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GroupManagerUnactivated_NotifiesSuperUsers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var superUser = UserModels.GetValidSuperUser();
            mockWorkflow.MockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(new List<User> { superUser }).Object);
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();
            accountGroupManager.Status = AccountStatus.AwaitingApproval;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(superUser.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GroupManagerExist_NotifiesGroupManager()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> throws <see cref="NotSupportedException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_Called_ThrowsNotSupportedException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidCapabilityTeam(), AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountGroupManager.User, AccountRole.GroupManager);
                Assert.Fail($"{nameof(NotSupportedException)} not thrown.");
            }
            catch (NotSupportedException exception)
            {
                Assert.AreEqual("Requests to NHQC3S cannot be approved, only activated.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> with invalid approver throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidActivator_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            accountGroupManager.Status = AccountStatus.AwaitingApproval;

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.GroupManager);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> with invalid <see cref="AccountStatus.Activated"/> throws <see cref="InvalidAccountStatusException"/>.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidAccountStatusActivated_ThrowsInvalidAccountStatusException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.SavedAccount.Status = AccountStatus.Activated;
                mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> with invalid <see cref="AccountRole.User"/> throws <see cref="ArgumentException"/>.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidAccountRoleUser_ThrowsArgumentException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var superUser = UserModels.GetValidSuperUser();
            mockWorkflow.MockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(new List<User> { superUser }).Object);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(superUser, AccountRole.User);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("accountRole", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> with missing <see cref="AccountRole"/> throws <see cref="ArgumentException"/>.
        /// </summary>
        [TestMethod]
        public void Activate_MissingAccountRole_ThrowsArgumentException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(accountGroupManager.User);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("accountRole", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.Activated"/>.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivator_ActivatesAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(AccountStatus.Activated, mockWorkflow.SavedAccount.Status);
            Assert.IsFalse(mockWorkflow.SavedAccount.Approved);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.Activated"/>.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivatorWithSuperUser_ActivatesAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var superUser = UserModels.GetValidSuperUser();
            mockWorkflow.MockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(new List<User> { superUser }).Object);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Activate(superUser, AccountRole.GroupManager);

            // Assert.
            Assert.AreEqual(AccountStatus.Activated, mockWorkflow.SavedAccount.Status);
            Assert.IsFalse(mockWorkflow.SavedAccount.Approved);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> notifies the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivator_NotifiesUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.SavedAccount.User.AspNetMembershipId = Guid.NewGuid();
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(null, mockWorkflow.SavedAccount.User.CreationToken);
            Assert.AreEqual(accessRequest.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> notifies the <see cref="User"/> with the creation token.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivator_NotifiesUserCreation()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreNotEqual(null, mockWorkflow.SavedAccount.User.CreationToken);
            Assert.AreEqual(accessRequest.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> updates pending <see cref="AccountRole.GroupManager"/> accounts.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivator_UpdatesPendingGroupManager()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account =>
                {
                    mockWorkflow.SavedAccount = account;
                    if (mockWorkflow.GroupAccounts.Any(groupAccount => groupAccount.Id == account.Id) == false)
                    {
                        mockWorkflow.GroupAccounts.Add(account);

                    }
                });

            var superUser = UserModels.GetValidSuperUser();
            mockWorkflow.MockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(new List<User> { superUser }).Object);

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            accountGroupManager.Status = AccountStatus.AwaitingActivation;

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Activate(superUser, AccountRole.GroupManager);

            // Assert.
            Assert.AreEqual(AccountStatus.AwaitingActivation, accountGroupManager.Status);
            Assert.AreEqual(2, mockWorkflow.MailSentList.Count());
            Assert.IsFalse(mockWorkflow.MailSentList.Contains(accountGroupManager.User.Email));
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CheckIsRejectable"/> with valid <see cref="AccountStatus.Activated"/> throws <see cref="InvalidAccountStatusException"/>.
        /// </summary>
        [TestMethod]
        public void CheckIsRejectable_InvalidAccountStatusActivated_ThrowsInvalidAccountStatusException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);
                mockWorkflow.Workflow.CheckIsRejectable();
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CheckIsRejectable"/> with valid <see cref="AccountStatus.AwaitingActivation"/> does not throw.
        /// </summary>
        [TestMethod]
        public void CheckIsRejectable_ValidAccountStatusAwaitingActivation_DoesNotThrows()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.CheckIsRejectable();
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with invalid rejecter <see cref="AccountRole.GroupManager"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Reject_InvalidRejectorGroupManager_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            accountGroupManager.Status = AccountStatus.AwaitingActivation;

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                var rejectReason = "Reject reason.";
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Reject(accountGroupManager.User, rejectReason);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with invalid rejecter <see cref="AccountRole.GroupManager"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Reject_InvalidRejectorDifferentGroupManager_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidCapabilityTeam(), AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                var rejectReason = "Reject reason.";
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Reject(accountGroupManager.User, rejectReason);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with invalid rejecter <see cref="User.SuperUser"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Reject_InvalidRejectorSuperUser_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountAdministrator = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.Administrator, 5);
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act & Assert.
            try
            {
                var rejectReason = "Reject reason.";
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Reject(accountAdministrator.User, rejectReason);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> deletes associated the <see cref="User"/> and <see cref="Account"/>.
        /// </summary>
        [TestMethod]
        public void Reject_ValidRejector_DeletesUserAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Save(It.IsAny<User>()))
                .Callback<User>(user => { mockWorkflow.SavedUser = user; });
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<User>().Delete(It.IsAny<int>()))
                .Callback(() => mockWorkflow.SavedUser = null);
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Delete(It.IsAny<int>()))
                .Callback(() => mockWorkflow.SavedAccount = null);

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            var rejectReason = "Reject reason.";
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Reject(accountGroupManager.User, rejectReason);

            // Assert.
            Assert.AreEqual(null, mockWorkflow.SavedUser);
            Assert.AreEqual(null, mockWorkflow.SavedAccount);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with <see cref="AccountStatus.AwaitingApproval"/> notifies the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void Reject_ValidRejectorAwaitingApproval_NotifiesUser()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNhqc3s();

            // Act.
            var rejectReason = "Reject reason.";
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Reject(accountGroupManager.User, rejectReason);

            // Assert.
            Assert.AreEqual(mockWorkflow.SavedAccount.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Gets an instance of <see cref="AccessRequestNhqc3sWorkflow"/> with mocked repositories.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to use in the work flow.</param>
        /// <returns>Object containing the <see cref="AccessRequestNhqc3sWorkflow"/> and the mocked repositories it was created with.</returns>
        private WorkflowWithMockedRepos GetWorkflowWithMocks(Account account = null)
        {
            var mockWorkflow = AccessRequestTestShared.GetPreparedReposForMockWorkflow();

            mockWorkflow.Workflow = new AccessRequestNhqc3sWorkflow(
                mockWorkflow.MockUnitOfWork.Object,
                mockWorkflow.MockUrlService.Object,
                mockWorkflow.MockMailHandler.Object,
                account);

            return mockWorkflow;
        }

        /// <summary>
        /// Gets a valid NATO Body <see cref="IAccessRequestViewModel"/> for use in testing.
        /// </summary>
        /// <param name="accountRole">The <see cref="AccountRole"/> to use.</param>
        /// <returns>The valid NATO Body <see cref="IAccessRequestViewModel"/>.</returns>
        private IAccessRequestViewModel GetSampleAccessRequestNhqc3s(AccountRole accountRole = AccountRole.User)
        {
            var mockWorkflow = AccessRequestTestShared.GetPreparedReposForMockWorkflow();

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO, accountRole, mockWorkflow.Group.Id);
            accessRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            accessRequest.AssociatedBodyId = mockWorkflow.SupportStaff.Id;

            return accessRequest;
        }
    }
}
