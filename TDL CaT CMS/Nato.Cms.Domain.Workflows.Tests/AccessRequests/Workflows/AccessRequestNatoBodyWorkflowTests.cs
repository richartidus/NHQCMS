using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests.Workflows
{
    /// <summary>
    /// Tests for the <see cref="AccessRequestNatoBodyWorkflow"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestNatoBodyWorkflowTests
    {
        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are no <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestHeadsOfDelegationEmpty_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            var actualRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are no valid <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestHeadsOfDelegationForDifferentNatoBody_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNatoBody();
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = new NatoBody("Example Nato Body", 66);

            // Act.
            var actualRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are no activated <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestHeadsOfDelegationUnactivated_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNatoBody();
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            accountHeadOfDelegation.Status = AccountStatus.AwaitingApproval;

            // Act.
            var actualRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="IAccessRequest"/> returns the correct <see cref="AccountRole"/>s when there are valid <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccessRequestHeadsOfDelegationExist_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation, AccountRole.User };
            var mockWorkflow = GetWorkflowWithMocks();
            var accessRequest = GetSampleAccessRequestNatoBody();
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            // Act.
            var actualRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(mockWorkflow.MockUnitOfWork.Object, accessRequest).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are no <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountHeadsOfDelegationEmpty_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            accountUser.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are no valid <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountHeadsOfDelegationForDifferentNatoBody_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            accountUser.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = new NatoBody("Example Nato Body", 66);

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are no activated <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountHeadsOfDelegationUnactivated_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            accountUser.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            accountHeadOfDelegation.Status = AccountStatus.AwaitingActivation;

            // Act.
            var actualRoles = mockWorkflow.Workflow.GetAvailableRoles(accountUser).ToList();

            // Assert.
            CollectionAssert.AreEqual(expectedRoles, actualRoles);
        }

        /// <summary>
        /// Ensure that calling <see cref="AccessRequestNatoBodyWorkflow.GetAvailableRoles(UnitOfWork, IAccessRequest)"/> for an <see cref="Account"/> returns the correct <see cref="AccountRole"/>s when there are valid <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenAccountHeadsOfDelegationExist_ReturnsAvailableRoles()
        {
            // Arrange.
            var expectedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation, AccountRole.User };
            var mockWorkflow = GetWorkflowWithMocks();
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 1);
            accountUser.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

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
            var accessRequest = GetSampleAccessRequestNatoBody();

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
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            mockWorkflow.MockUnitOfWork.Verify(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()), Times.Once());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingApproval"/> when <see cref="AccountRole.HeadOfDelegation"/> is available.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequest_AwaitingApprovalAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(AccountStatus.AwaitingApproval, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingApproval"/> when no valid <see cref="AccountRole.HeadOfDelegation"/> is available.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestDifferentHeadOfDelegation_AwaitingActivationAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            var accessRequest = GetSampleAccessRequestNatoBody();
            accountHeadOfDelegation.User.AssociatedBody = new NatoBody("Example Nato Body", 66);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingActivation"/> when no <see cref="AccountRole.HeadOfDelegation"/> available.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenAccessRequestNoHeadOfDelegation_AwaitingActivationAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNatoBody();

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

            var accessRequest = GetSampleAccessRequestNatoBody();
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

            var accessRequest = GetSampleAccessRequestNatoBody();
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

            var accessRequest = GetSampleAccessRequestNatoBody();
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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(accessRequest.TitleId, mockWorkflow.SavedUser.NatoRankTitle.Id);
            Assert.AreEqual(accessRequest.LastName, mockWorkflow.SavedUser.LastName);
            Assert.AreEqual(accessRequest.FirstName, mockWorkflow.SavedUser.FirstName);
            Assert.AreEqual(accessRequest.NationId, mockWorkflow.SavedUser.Nationality.Id);
            Assert.AreEqual(accessRequest.Status, mockWorkflow.SavedUser.Status);
            Assert.AreEqual(mockWorkflow.NatoAgency.SeniorNatoBody.Name, mockWorkflow.SavedUser.Organisation);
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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Arrange.
            Assert.AreEqual(mockWorkflow.SavedUser, mockWorkflow.SavedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, mockWorkflow.SavedAccount.Group.Id);
            Assert.AreEqual(AccountRole.User, mockWorkflow.SavedAccount.Role);
            Assert.IsFalse(mockWorkflow.SavedAccount.Approved);
            Assert.AreEqual(AccountStatus.AwaitingApproval, mockWorkflow.SavedAccount.Status);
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
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="AccountRole.GroupManager"/>s when there are no <see cref="AccountRole.HeadOfDelegation"/> to notify.
        /// </summary>
        [TestMethod]
        public void CreateRequest_HeadsOfDelegationEmpty_NotifiesGroupManagers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="AccountRole.GroupManager"/>s when there are no valid <see cref="AccountRole.HeadOfDelegation"/> to notify.
        /// </summary>
        [TestMethod]
        public void CreateRequest_HeadsOfDelegationForDifferentNatoBody_NotifiesGroupManagers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            var accessRequest = GetSampleAccessRequestNatoBody();
            accountHeadOfDelegation.User.AssociatedBody = new NatoBody("Example Nato Body", 66);

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="AccountRole.GroupManager"/>s when there are no activated <see cref="AccountRole.HeadOfDelegation"/> to notify.
        /// </summary>
        [TestMethod]
        public void CreateRequest_HeadsOfDelegationUnactivated_NotifiesGroupManagers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accessRequest = GetSampleAccessRequestNatoBody();
            accountHeadOfDelegation.Status = AccountStatus.AwaitingApproval;

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CreateRequest(IAccessRequest)"/> notifies the <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void CreateRequest_HeadsOfDelegationExist_NotifiesHeadsOfDelegation()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);

            // Assert.
            Assert.AreEqual(accountHeadOfDelegation.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid approver <see cref="AccountRole.HeadOfDelegation"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidApproverDifferentHeadOfDelegation_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = new NatoBody("Example Nato Body", 66);

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid unactivated approver <see cref="AccountRole.HeadOfDelegation"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidApproverUnactivatedHeadOfDelegation_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            accountHeadOfDelegation.Status = AccountStatus.AwaitingApproval;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid approver <see cref="AccountRole.GroupManager"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidApproverGroupManager_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNatoBody();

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
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid <see cref="AccountStatus.AwaitingActivation"/> throws <see cref="InvalidAccountStatusException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidAccountStatusAwaitingActivation_ThrowsInvalidAccountStatusException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.SavedAccount.Status = AccountStatus.AwaitingActivation;
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid <see cref="AccountStatus.Activated"/> throws <see cref="InvalidAccountStatusException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidAccountStatusActivated_ThrowsInvalidAccountStatusException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.SavedAccount.Status = AccountStatus.Activated;
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid <see cref="AccountRole.GroupManager"/> throws <see cref="ArgumentException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidAccountRoleGroupManager_ThrowsArgumentException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.GroupManager);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("accountRole", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> with invalid <see cref="AccountRole.Administrator"/> throws <see cref="ArgumentException"/>.
        /// </summary>
        [TestMethod]
        public void Approve_InvalidAccountRoleAdministrator_ThrowsArgumentException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.Administrator);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("accountRole", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> sets the <see cref="Account.Status"/> to <see cref="AccountStatus.AwaitingActivation"/>.
        /// </summary>
        [TestMethod]
        public void Approve_ValidApprover_ApprovesAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);

            // Assert.
            Assert.IsTrue(mockWorkflow.SavedAccount.Approved);
            Assert.AreEqual(AccountStatus.AwaitingActivation, mockWorkflow.SavedAccount.Status);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> notifies the <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        [TestMethod]
        public void Approve_ValidApprover_NotifiesGroupManagers()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(accountGroupManager.User.Email, mockWorkflow.MailSentList.Single());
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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                mockWorkflow.Workflow.Activate(accountHeadOfDelegation.User, AccountRole.User);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Assert.AreEqual("Invoker does not have the required role.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> with invalid <see cref="AccountStatus.AwaitingActivation"/> throws <see cref="InvalidAccountStatusException"/>.
        /// </summary>
        [TestMethod]
        public void Activate_InvalidAccountStatusAwaitingApproval_ThrowsInvalidAccountStatusException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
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
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);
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
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNatoBody();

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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreEqual(AccountStatus.Activated, mockWorkflow.SavedAccount.Status);
            Assert.IsTrue(mockWorkflow.SavedAccount.Approved);
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Activate(User, AccountRole?)"/> skipping approval sets the <see cref="Account.Status"/> to <see cref="AccountStatus.Activated"/>.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivatorWithSkipApproval_ActivatesAccount()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.HeadOfDelegation);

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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);

            // Assert.
            Assert.AreNotEqual(null, mockWorkflow.SavedAccount.User.CreationToken);
            Assert.AreEqual(accessRequest.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Approve(User, AccountRole)"/> updates pending <see cref="AccountRole.User"/> and <see cref="AccountRole.HeadOfDelegation"/> accounts.
        /// </summary>
        [TestMethod]
        public void Activate_ValidActivator_UpdatesPendingUsersHeadOfDelegation()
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

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            accountHeadOfDelegation.Status = AccountStatus.AwaitingActivation;
            var accountUser = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.User, 3);
            accountUser.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;
            accountUser.Status = AccountStatus.AwaitingApproval;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.HeadOfDelegation);

            // Assert.
            Assert.AreEqual(AccountStatus.AwaitingApproval, accountHeadOfDelegation.Status);
            Assert.AreEqual(AccountStatus.AwaitingApproval, accountUser.Status);
            Assert.AreEqual(3, mockWorkflow.MailSentList.Count());
            Assert.IsFalse(mockWorkflow.MailSentList.Contains(accountHeadOfDelegation.User.Email));
            Assert.IsFalse(mockWorkflow.MailSentList.Contains(accountGroupManager.User.Email));
            Assert.IsFalse(mockWorkflow.MailSentList.Contains(accountUser.User.Email));
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CheckIsRejectable"/> with invalid <see cref="AccountStatus.Activated"/> throws <see cref="InvalidAccountStatusException"/>.
        /// </summary>
        [TestMethod]
        public void CheckIsRejectable_InvalidAccountStatusActivated_ThrowsInvalidAccountStatusException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                mockWorkflow.Workflow.Activate(accountGroupManager.User, AccountRole.User);
                mockWorkflow.Workflow.CheckIsRejectable();
                Assert.Fail($"{nameof(InvalidAccountStatusException)} not thrown.");
            }
            catch (InvalidAccountStatusException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CheckIsRejectable"/> with invalid <see cref="AccountStatus.AwaitingActivation"/> does not throw.
        /// </summary>
        [TestMethod]
        public void CheckIsRejectable_ValidAccountStatusAwaitingActivation_DoesNotThrows()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
            mockWorkflow.Workflow.CheckIsRejectable();
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.CheckIsRejectable"/> with invalid <see cref="AccountStatus.AwaitingApproval"/> does not throw.
        /// </summary>
        [TestMethod]
        public void CheckIsRejectable_ValidAccountStatusAwaitingApproval_DoesNotThrows()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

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
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with invalid rejecter <see cref="AccountRole.HeadOfDelegation"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Reject_InvalidRejectorDifferentHeadOfDelegation_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);

            var accessRequest = GetSampleAccessRequestNatoBody();
            accountHeadOfDelegation.User.AssociatedBody = new NatoBody("Example Nato Body", 66);

            // Act & Assert.
            try
            {
                var rejectReason = "Reject reason.";
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Reject(accountHeadOfDelegation.User, rejectReason);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with invalid rejecter <see cref="AccountRole.HeadOfDelegation"/> throws <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [TestMethod]
        public void Reject_InvalidRejectorHeadOfDelegation_ThrowsUnauthorizedAccessException()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act & Assert.
            try
            {
                var rejectReason = "Reject reason.";
                mockWorkflow.Workflow.CreateRequest(accessRequest);
                mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
                mockWorkflow.Workflow.Reject(accountHeadOfDelegation.User, rejectReason);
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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            var rejectReason = "Reject reason.";
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Reject(accountHeadOfDelegation.User, rejectReason);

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
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            var rejectReason = "Reject reason.";
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Reject(accountHeadOfDelegation.User, rejectReason);

            // Assert.
            Assert.AreEqual(mockWorkflow.SavedAccount.User.Email, mockWorkflow.MailSentList.Single());
        }

        /// <summary>
        /// Ensures that calling <see cref="AccessRequestBaseWorkflow.Reject(User, string)"/> with <see cref="AccountStatus.AwaitingActivation"/> notifies the <see cref="User"/> and the <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void Reject_ValidRejectorAwaitingApproval_NotifiesUserAndHeadOfDelegation()
        {
            // Arrange.
            var mockWorkflow = GetWorkflowWithMocks();
            mockWorkflow.MockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>(account => { mockWorkflow.SavedAccount = account; });

            var accountGroupManager = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.GroupManager, 1);
            var accountHeadOfDelegation = AccountModels.CreateUserAccountLinkedToGroup(mockWorkflow.Group, AccountRole.HeadOfDelegation, 2);
            accountHeadOfDelegation.User.AssociatedBody = mockWorkflow.NatoAgency.SeniorNatoBody;

            var accessRequest = GetSampleAccessRequestNatoBody();

            // Act.
            var rejectReason = "Reject reason.";
            mockWorkflow.Workflow.CreateRequest(accessRequest);
            mockWorkflow.Workflow.Approve(accountHeadOfDelegation.User, AccountRole.User);
            mockWorkflow.MailSentList.Clear();
            mockWorkflow.Workflow.Reject(accountGroupManager.User, rejectReason);

            // Assert.
            Assert.AreEqual(2, mockWorkflow.MailSentList.Count());
            Assert.IsTrue(mockWorkflow.MailSentList.Contains(mockWorkflow.SavedAccount.User.Email));
            Assert.IsTrue(mockWorkflow.MailSentList.Contains(accountHeadOfDelegation.User.Email));
            Assert.IsFalse(mockWorkflow.MailSentList.Contains(accountGroupManager.User.Email));
        }

        /// <summary>
        /// Gets an instance of <see cref="AccessRequestNatoBodyWorkflow"/> with mocked repositories.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to use in the work flow.</param>
        /// <returns>Object containing the <see cref="AccessRequestNatoBodyWorkflow"/> and the mocked repositories it was created with.</returns>
        private WorkflowWithMockedRepos GetWorkflowWithMocks(Account account = null)
        {
            var mockWorkflow = AccessRequestTestShared.GetPreparedReposForMockWorkflow();

            mockWorkflow.Workflow = new AccessRequestNatoBodyWorkflow(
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
        private IAccessRequestViewModel GetSampleAccessRequestNatoBody(AccountRole accountRole = AccountRole.User)
        {
            var mockWorkflow = AccessRequestTestShared.GetPreparedReposForMockWorkflow();

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO, accountRole, mockWorkflow.Group.Id);
            accessRequest.OrganisationId = mockWorkflow.NatoAgency.SeniorNatoBody.Id;

            return accessRequest;
        }
    }
}
