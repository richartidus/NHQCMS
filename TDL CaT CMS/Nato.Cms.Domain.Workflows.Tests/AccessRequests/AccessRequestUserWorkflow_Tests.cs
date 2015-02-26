using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net.Mail;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the request access User work flow.
    /// </summary>
    [TestClass]
    public class AccessRequestUserWorkflow_Tests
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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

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
            accessRequest.OrganisationId = (int)User.NatoOrganisations.NHQC3S;
            accessRequest.AssociatedBodyId = AccessRequestTestShared.GetSampleSupportStaff().Id;
            accessRequest.Organisation = null;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(AccessRequestTestShared.GetSampleSupportStaff().Name, passedUser.Organisation);
        }

        /// <summary>
        /// Ensures that the organisation stored in the User object is the selected NATO organisation when a non NHQC3S organisation is selected.
        /// </summary>
        [TestMethod]
        public void OrganisationOnNonNhqc3s_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = AccessRequestTestShared.GetSampleNatoOrganisation().Id;
            accessRequest.AssociatedBodyId = null;
            accessRequest.Organisation = null;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(AccessRequestTestShared.GetSampleNatoOrganisation().Name, passedUser.Organisation);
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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.IsNull(passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensures that the associated body is set to the support staff group when NHQC3S has been selected.
        /// </summary>
        [TestMethod]
        public void AssociatedBodyOnNhqc3sOrganisation_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = (int)User.NatoOrganisations.NHQC3S;
            accessRequest.AssociatedBodyId = AccessRequestTestShared.GetSampleSupportStaff().Id;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(AccessRequestTestShared.GetSampleSupportStaff(), passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensures that the associated body is set to the selected NATO organisation when a non NHQC3S organisation has been selected.
        /// </summary>
        [TestMethod]
        public void AssociatedBodyOnNonNhqc3sOrganisation_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.OrganisationId = AccessRequestTestShared.GetSampleNatoOrganisation().Id;
            accessRequest.AssociatedBodyId = null;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(AccessRequestTestShared.GetSampleNatoOrganisation(), passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensure sub status is retrieved from the request when the status is set to NATO.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNatoStatus_Test()
        {
            const User.SubStatuses TEST_SUB_STATUSES = User.SubStatuses.Civilian;

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = User.Statuses.NATO;
            accessRequest.SubStatus = TEST_SUB_STATUSES;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_SUB_STATUSES, passedUser.SubStatus);
        }

        /// <summary>
        /// Ensure sub status is retrieved from the request when the status is set to Government.
        /// </summary>
        [TestMethod]
        public void SubStatusOnGovernmentStatus_Test()
        {
            const User.SubStatuses TEST_SUB_STATUSES = User.SubStatuses.Civilian;

            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = User.Statuses.Government;
            accessRequest.SubStatus = TEST_SUB_STATUSES;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(TEST_SUB_STATUSES, passedUser.SubStatus);
        }

        /// <summary>
        /// Ensure sub status is null when the status is not set to NATO or Government.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNonNatoGovernment_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.Status = User.Statuses.Industry;
            accessRequest.SubStatus = null;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });
            var passedAccount = default(Account);
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(account =>
            {
                passedAccount = account;
            });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);

            Assert.AreEqual(passedUser, passedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, passedAccount.Group.Id);
            Assert.AreEqual(Account.Roles.User, passedAccount.Role);
            Assert.AreEqual(false, passedAccount.Approved);
            Assert.AreEqual(false, passedAccount.Activated);
            Assert.IsNull(passedAccount.AccountRejection);
        }

        /// <summary>
        /// Ensures that an invalid Group ID in an access request throws an exception.
        /// </summary>
        [TestMethod]
        public void InvalidGroupIdInAccessRequestThrows_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.GroupId = null;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();

            try
            {
                workflowWithMocks.Workflow.CreateRequest(accessRequest);
                Assert.Fail("Exception not thrown.");
            }
            catch (ArgumentException) { }
        }

        /// <summary>
        /// Ensures that a nations HoDs in a group are notified of a new access
        /// request when a HoD exists for the nation/group in the access request.
        /// </summary>
        [TestMethod]
        public void NotifyHodsIfExist_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(
                mailMessage =>
                {
                    passedMessage = mailMessage;
                });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account =>
                {
                    account.Group = AccessRequestTestShared.GetSampleGroups()[0];
                });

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
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            accessRequest.GroupId = 2;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(
                mailMessage =>
                {
                    passedMessage = mailMessage;
                });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account =>
                {
                    account.Group = AccessRequestTestShared.GetSampleGroups()[1];
                });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account =>
                {
                    account.Group = AccessRequestTestShared.GetSampleGroups()[0];
                });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Get(It.IsAny<Expression<Func<Account, bool>>>(), false))
                .Returns(new List<Account>());

            workflowWithMocks.Workflow.CreateRequest(accessRequest);
            try
            {
                workflowWithMocks.Workflow.NotifySubmission();
                Assert.Fail("Exception not thrown.");
            }
            catch (NoNotificationUsersException) { }
        }

        /// <summary>
        /// Ensures that the notify method throws an exception if the account is in an invalid status.
        /// </summary>
        [TestMethod]
        public void NotifyThrowsIfInvalidStatus_Test()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest();
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories();
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account =>
                {
                    account.Status = Account.AccountStatus.Deactivated;
                });

            workflowWithMocks.Workflow.CreateRequest(accessRequest);
            try
            {
                workflowWithMocks.Workflow.NotifySubmission();
                Assert.Fail("Exception not thrown.");
            }
            catch (InvalidAccountStatusException) { }
        }

        /// <summary>
        /// Ensures that approving an account updates the status to awaiting manager activation.
        /// </summary>
        [TestMethod]
        public void ApproveAccountSetsStatus_Test()
        {
            var account = GetSampleAccountAwaitingHodApproval();
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);

            workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[0], Account.Roles.User);

            Assert.AreEqual(Account.AccountStatus.AwaitingActivation, account.Status);
        }

        /// <summary>
        /// Ensures that approving an account notifies managers that they need to action the account.
        /// </summary>
        [TestMethod]
        public void ApproveAccountNotifiesManagers_Test()
        {
            var account = GetSampleAccountAwaitingHodApproval();
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(
                mailMessage =>
                {
                    passedMessage = mailMessage;
                });

            workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[0], Account.Roles.User);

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);

            try
            {
                workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[2], Account.Roles.User);
                Assert.Fail("Exception not thrown.");
            }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>
        /// Ensures that an exception is thrown if the account is not awaiting approval.
        /// </summary>
        [TestMethod]
        public void ApproveAccountThrowsOnInvalidStatus_Test()
        {
            var account = GetSampleAccountAwaitingHodApproval();
            account.Status = Account.AccountStatus.AwaitingActivation;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);

            try
            {
                workflowWithMocks.Workflow.Approve(AccessRequestTestShared.GetSampleUsers()[0], Account.Roles.User);
                Assert.Fail("Exception not thrown.");
            }
            catch (InvalidAccountStatusException) { }
        }

        /// <summary>
        /// Ensures that activating an account without a membership user updates the status to awaiting user creation.
        /// </summary>
        [TestMethod]
        public void ActivateAccountSetsStatus_Test()
        {
            var account = GetSampleAccountAwaitingActivation();
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);

            workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1]);

            Assert.AreEqual(Account.AccountStatus.AwaitingUserCreation, account.Status);
        }

        /// <summary>
        /// Ensures that activating an account without a membership user sends the creation link to the user.
        /// </summary>
        [TestMethod]
        public void ActivateAccountSendsTokenToUserOnNoMembership_Test()
        {
            var account = GetSampleAccountAwaitingActivation();
            account.User.AspNetMembershipId = null;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(handler => handler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(message =>
            {
                passedMessage = message;
            });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(handler => handler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(message =>
            {
                passedMessage = message;
            });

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
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);

            try
            {
                workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1]);
                Assert.Fail("Exception not thrown.");
            }
            catch (ArgumentException) { }
        }

        /// <summary>
        /// Ensures that a manager can set the user type if required.
        /// </summary>
        [TestMethod]
        public void ActivateSetsUserTypeIfRequired_Test()
        {
            const Account.Roles TARGET_ROLE = Account.Roles.HeadOfDelegation;

            var account = GetSampleAccountAwaitingActivation();
            account.Approved = false;
            var workflowWithMocks = GetWorkflowForNewRequestWithMockedRepositories(account);

            workflowWithMocks.Workflow.Activate(AccessRequestTestShared.GetSampleUsers()[1], TARGET_ROLE);

            Assert.AreEqual(TARGET_ROLE, account.Role);
        }

        /// <summary>
        /// Gets a sample account which is waiting for a HoD to approve it.
        /// </summary>
        /// <returns>Gets a sample account that is awaiting approval from a head of delegation.</returns>
        private Account GetSampleAccountAwaitingHodApproval()
        {
            var account = new Account(10)
            {
                User = new User { Nationality = AccessRequestTestShared.GetSampleNation() },
                Group = AccessRequestTestShared.GetSampleGroups()[0],
                Status = Account.AccountStatus.AwaitingApproval,
                Approved = false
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
                    Nationality = AccessRequestTestShared.GetSampleNation(),
                    Email = "test@email.com"
                },
                Group = AccessRequestTestShared.GetSampleGroups()[0],
                Status = Account.AccountStatus.AwaitingActivation,
                Approved = true
            };

            return account;
        }

        /// <summary>
        /// Gets a work flow with mocked repositories.
        /// </summary>
        /// <returns>Object containing work flow and the mocked repositories it was created with.</returns>
        private WorkflowWithMockedRepos GetWorkflowForNewRequestWithMockedRepositories(Account account = null)
        {
            var mockUrlService = GetMockedUrlService();
            var mockMailHandler = AccessRequestTestShared.GetMockedMailHandler();
            var mockRankTitleRepo = AccessRequestTestShared.GetPreparedMockNatoRankTitleRepository();
            var mockParticipatingEntityRepo = AccessRequestTestShared.GetPreparedMockParticipatingEntityRepo();
            var mockAccountRepo = AccessRequestTestShared.GetPreparedMockAccountRepository();
            var mockGroupRepo = AccessRequestTestShared.GetPreparedMockGroupRepository();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockNotificationRepo = new Mock<INotificationRepository>();

            var workflow = new AccessRequestUserWorkflow(mockRankTitleRepo.Object,
                mockParticipatingEntityRepo.Object, mockUserRepo.Object, mockAccountRepo.Object,
                mockNotificationRepo.Object, mockGroupRepo.Object,
                mockUrlService.Object, mockMailHandler.Object, account);

            var workflowTestObject = new WorkflowWithMockedRepos
            {
                MockRankTitleRepo = mockRankTitleRepo,
                MockParticipatingEntityRepo = mockParticipatingEntityRepo,
                MockUserRepo = mockUserRepo,
                MockAccountRepo = mockAccountRepo,
                MockMailHandler = mockMailHandler,
                Workflow = workflow
            };

            return workflowTestObject;
        }

        /// <summary>
        /// Gets a mocked URL service that returns URLs.
        /// </summary>
        /// <returns>Mocked URL service.</returns>
        private Mock<IUrlService> GetMockedUrlService()
        {
            var mockUrlService = new Mock<IUrlService>();
            mockUrlService.Setup(
                service => service.GetAbsoluteUrl(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()))
                .Returns((string controller, string action, object routeValues) =>
                {
                    var queryValues = string.Empty;

                    var routeValuesType = routeValues.GetType();
                    var routeValueProperties = new List<PropertyInfo>(routeValuesType.GetProperties());

                    foreach (var property in routeValueProperties)
                    {
                        var value = Convert.ToString(property.GetValue(routeValues, null));
                        queryValues += property.Name + "=" + value + "&";
                    }

                    queryValues = queryValues.TrimEnd('&');

                    return string.Format("http://testdomain.local/{0}/{1}?{2}", controller, action, queryValues);
                });

            return mockUrlService;
        }

        /// <summary>
        /// Holds a work flow and the mocked repositories it was created with.
        /// </summary>
        private struct WorkflowWithMockedRepos
        {
            /// <summary>
            /// The NatoRankTitle repository used in the work flow.
            /// </summary>
            public Mock<INatoRankTitleRepository> MockRankTitleRepo { get; set; }

            /// <summary>
            /// The ParticipatingEntity repository used in the work flow.
            /// </summary>
            public Mock<IParticipatingEntityRepository> MockParticipatingEntityRepo { get; set; }

            /// <summary>
            /// The user repository used in the work flow.
            /// </summary>
            public Mock<IUserRepository> MockUserRepo { get; set; }

            /// <summary>
            /// The account repository used in the work flow.
            /// </summary>
            public Mock<IAccountRepository> MockAccountRepo { get; set; }

            /// <summary>
            /// The mail handler used in the work flow.
            /// </summary>
            public Mock<IMailHandler> MockMailHandler { get; set; }

            /// <summary>
            /// The work flow that has been created with mock repositories.
            /// </summary>
            public AccessRequestUserWorkflow Workflow { get; set; }
        }
    }
}
