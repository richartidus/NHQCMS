using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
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

            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.RankId = TEST_RANK_ID;
            accessRequest.TitleId = null;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(TEST_RANK_ID, passedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that an access request with a title ID stores the title in the NatoRankTitle field of the User model.
        /// </summary>
        [TestMethod]
        public void TitleIdStoresInRankTitleId_Test()
        {
            const int TEST_TITLE_ID = 1;

            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.RankId = null;
            accessRequest.TitleId = TEST_TITLE_ID;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(TEST_TITLE_ID, passedUser.NatoRankTitle.Id);
        }

        /// <summary>
        /// Ensures that the organisation stored in the User object is the users form input when a NATO organisation has not been selected.
        /// </summary>
        [TestMethod]
        public void OrganisationOnNonNato_Test()
        {
            const string TEST_ORGANISATION_NAME = "borwell Ltd.";

            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.OrganisationId = null;
            accessRequest.Organisation = TEST_ORGANISATION_NAME;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(TEST_ORGANISATION_NAME, passedUser.Organisation);
        }

        /// <summary>
        /// Ensures that the organisation stored in the User object is the selected support staff when NHQC3S has been selected.
        /// </summary>
        [TestMethod]
        public void OrganisationOnNhqc3s_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.OrganisationId = (int)User.NatoOrganisations.NHQC3S;
            accessRequest.AssociatedBodyId = GetTestSupportStaff().Id;
            accessRequest.Organisation = null;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(GetTestSupportStaff().Name, passedUser.Organisation);
        }

        /// <summary>
        /// Ensures that the organisation stored in the User object is the selected NATO organisation when a non NHQC3S organisation is selected.
        /// </summary>
        [TestMethod]
        public void OrganisationOnNonNhqc3s_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.OrganisationId = GetTestNatoOrganisation().Id;
            accessRequest.AssociatedBodyId = null;
            accessRequest.Organisation = null;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(GetTestNatoOrganisation().Name, passedUser.Organisation);
        }

        /// <summary>
        /// Ensures that the associated body is set to null when a NATO organisation has not been selected.
        /// </summary>
        [TestMethod]
        public void AssociatedBodyOnNonNatoOrganisation_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.OrganisationId = null;
            accessRequest.AssociatedBodyId = null;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.IsNull(passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensures that the associated body is set to the support staff group when NHQC3S has been selected.
        /// </summary>
        [TestMethod]
        public void AssociatedBodyOnNhqc3sOrganisation_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.OrganisationId = (int)User.NatoOrganisations.NHQC3S;
            accessRequest.AssociatedBodyId = GetTestSupportStaff().Id;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(GetTestSupportStaff(), passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensures that the associated body is set to the selected NATO organisation when a non NHQC3S organisation has been selected.
        /// </summary>
        [TestMethod]
        public void AssociatedBodyOnNonNhqc3sOrganisation_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.OrganisationId = GetTestNatoOrganisation().Id;
            accessRequest.AssociatedBodyId = null;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(GetTestNatoOrganisation(), passedUser.AssociatedBody);
        }

        /// <summary>
        /// Ensure sub status is retrieved from the request when the status is set to NATO.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNatoStatus_Test()
        {
            const User.SubStatuses TEST_SUB_STATUSES = User.SubStatuses.Civilian;

            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.Status = User.Statuses.NATO;
            accessRequest.SubStatus = TEST_SUB_STATUSES;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(TEST_SUB_STATUSES, passedUser.SubStatus);
        }

        /// <summary>
        /// Ensure sub status is retrieved from the request when the status is set to Government.
        /// </summary>
        [TestMethod]
        public void SubStatusOnGovernmentStatus_Test()
        {
            const User.SubStatuses TEST_SUB_STATUSES = User.SubStatuses.Civilian;

            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.Status = User.Statuses.Government;
            accessRequest.SubStatus = TEST_SUB_STATUSES;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(TEST_SUB_STATUSES, passedUser.SubStatus);
        }

        /// <summary>
        /// Ensure sub status is null when the status is not set to NATO or Government.
        /// </summary>
        [TestMethod]
        public void SubStatusOnNonNatoGovernment_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.Status = User.Statuses.Industry;
            accessRequest.SubStatus = null;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();

            Assert.IsNull(passedUser.SubStatus);
        }

        /// <summary>
        /// Ensures that properties correctly map from the access request to the user object.
        /// </summary>
        [TestMethod]
        public void RequestMapsToUser_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedUser = default(User);
            workflowWithMocks.MockUserRepo.Setup(repo => repo.Save(It.IsAny<User>())).Callback<User>(user =>
            {
                passedUser = user;
            });

            workflowWithMocks.Workflow.StoreRequest();
            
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
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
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

            workflowWithMocks.Workflow.StoreRequest();

            Assert.AreEqual(passedUser, passedAccount.User);
            Assert.AreEqual(accessRequest.GroupId, passedAccount.Group.Id);
            Assert.AreEqual(Account.Roles.User, passedAccount.Role);
            Assert.AreEqual(false, passedAccount.ApprovedByHoD);
            Assert.AreEqual(false, passedAccount.ApprovedByManager);
            Assert.IsNull(passedAccount.AccountRejection);
        }

        /// <summary>
        /// Ensures that a nations HoDs in a group are notified of a new access
        /// request when a HoD exists for the nation/group in the access request.
        /// </summary>
        [TestMethod]
        public void NotifyHodsIfExist_Test()
        {
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(
                mailHandler => mailHandler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
                .Returns((string primaryAddress, string additionalAddress) => 
                    new MailMessage("cms-support@borwell.com", primaryAddress));
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(
                mailMessage =>
                {
                    passedMessage = mailMessage;
                });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account =>
                {
                    account.Group = GetSampleGroup();
                });

            workflowWithMocks.Workflow.StoreRequest();
            workflowWithMocks.Workflow.NotifySubmission();

            var expectedUsers = GetTestUsers();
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
            var accessRequest = AccessRequestTestShared.GetValidAccessRequest();
            accessRequest.GroupId = 2;
            var workflowWithMocks = GetWorkflowWithMockedRepositories(accessRequest);
            var passedMessage = default(MailMessage);
            workflowWithMocks.MockMailHandler.Setup(
                mailHandler => mailHandler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
                .Returns((string primaryAddress, string additionalAddress) =>
                    new MailMessage("cms-support@borwell.com", primaryAddress));
            workflowWithMocks.MockMailHandler.Setup(mailHandler => mailHandler.SendMessage(It.IsAny<MailMessage>())).Callback<MailMessage>(
                mailMessage =>
                {
                    passedMessage = mailMessage;
                });
            workflowWithMocks.MockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(
                account =>
                {
                    account.Group = new Group(2, "Test Group Name");
                });

            workflowWithMocks.Workflow.StoreRequest();
            workflowWithMocks.Workflow.NotifySubmission();

            var expectedUsers = GetTestUsers();
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[0].Email)));
            Assert.IsFalse(passedMessage.To.Contains(new MailAddress(expectedUsers[1].Email)));
            Assert.IsTrue(passedMessage.To.Contains(new MailAddress(expectedUsers[2].Email)));
        }

        /// <summary>
        /// Gets a work flow with mocked repositories.
        /// </summary>
        /// <param name="request">Request to construct the work flow with.</param>
        /// <returns>Object containing work flow and the mocked repositories it was created with.</returns>
        private WorkflowWithMockedRepos GetWorkflowWithMockedRepositories(IAccessRequest request)
        {
            var mockRankTitleRepo = GetPreparedMockNatoRankTitleRepository();
            var mockParticipatingEntityRepo = GetPreparedMockParticipatingEntityRepo();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockAccountRepo = GetPreparedMockAccountRepository();
            var mockNotificationRepo = new Mock<INotificationRepository>();
            var mockGroupRepo = GetPreparedMockGroupRepository();
            var mockUrlService = new Mock<IUrlService>();
            var mockMailHandler = new Mock<IMailHandler>();

            var workflow = new AccessRequestUserWorkflow(request, mockRankTitleRepo.Object,
                mockParticipatingEntityRepo.Object, mockUserRepo.Object, mockAccountRepo.Object,
                mockNotificationRepo.Object, mockGroupRepo.Object, mockUrlService.Object, mockMailHandler.Object);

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

        private Mock<IGroupRepository> GetPreparedMockGroupRepository()
        {
            var groupRepository = new Mock<IGroupRepository>();

            groupRepository.Setup(repo => repo.Get(1)).Returns(GetSampleGroup());
            groupRepository.Setup(repo => repo.Get(2)).Returns(new Group(2, "Test Group Name"));

            return groupRepository;
        }

        private Group GetSampleGroup()
        {
            return new Group(1, "Test Group");
        }

        /// <summary>
        /// Gets a mocked account repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked Account repository with test data.</returns>
        private Mock<IAccountRepository> GetPreparedMockAccountRepository()
        {
            var accountRepository = new Mock<IAccountRepository>();

            var users = GetTestUsers();

            var accounts = new List<Account>
            {
                new Account(1)
                {
                    Role = Account.Roles.HeadOfDelegation,
                    Group = GetSampleGroup(),
                    User = users[0],
                    Status = Account.AccountStatus.Activated
                },
                new Account(2)
                {
                    Role = Account.Roles.Manager,
                    Group = GetSampleGroup(),
                    User = users[1],
                    Status = Account.AccountStatus.Activated
                },
                new Account(3)
                {
                    Role = Account.Roles.Manager,
                    Group = new Group(2, "Test Group Name"),
                    User = users[2],
                    Status = Account.AccountStatus.Activated
                }
            };

            accountRepository.Setup(v => v.Get(It.IsAny<Expression<Func<Account, bool>>>(),false))
                .Returns<Expression<Func<Account, bool>>, bool>((expression, b) => accounts.Where(expression.Compile()));

            return accountRepository;
        }

        private List<User> GetTestUsers()
        {
            var users = new List<User>
            {
                new User(1)
                {
                    Email = "TestUser1@borwell.com",
                    Nationality = GetTestNation()
                },
                new User(2)
                {
                    Email = "TestUser2@borwell.com",
                    Nationality = GetTestNation()
                },
                new User(3)
                {
                    Email = "TestUser3@borwell.com",
                    Nationality = GetTestNation()
                }
            };

            return users;
        }

        /// <summary>
        /// Gets a mocked rank/title repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked NatoRankTitle repository with test data.</returns>
        private Mock<INatoRankTitleRepository> GetPreparedMockNatoRankTitleRepository()
        {
            var mockRankTitleRepo = new Mock<INatoRankTitleRepository>();
            
            mockRankTitleRepo.Setup(repo => repo.Get(1)).Returns(new NatoRankTitle("Mr", 1));

            return mockRankTitleRepo;
        }

        /// <summary>
        /// Gets a mocked participating entity repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked Participating Entity repository with test data.</returns>
        private Mock<IParticipatingEntityRepository> GetPreparedMockParticipatingEntityRepo()
        {
            var mockParticipatingEntityRepo = new Mock<IParticipatingEntityRepository>();

            var testSupportStaff = GetTestSupportStaff();
            mockParticipatingEntityRepo.Setup(repo => repo.Get<SupportStaff>(testSupportStaff.Id)).Returns(testSupportStaff);

            var testNatoOrganisation = GetTestNatoOrganisation();
            mockParticipatingEntityRepo.Setup(repo => repo.Get<NatoBody>(testNatoOrganisation.Id)).Returns(testNatoOrganisation);

            var testNation = GetTestNation();
            mockParticipatingEntityRepo.Setup(repo => repo.Get<Nation>(testNation.Id)).Returns(testNation);

            return mockParticipatingEntityRepo;
        }

        /// <summary>
        /// Gets a valid test Nation.
        /// </summary>
        /// <returns>Valid Nation.</returns>
        private Nation GetTestNation()
        {
            var nation = new Nation("United Kingdom", 1)
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "UK"
            };

            return nation;
        }

        /// <summary>
        /// Gets a valid test Support Staff.
        /// </summary>
        /// <returns>Valid Support Staff.</returns>
        private SupportStaff GetTestSupportStaff()
        {
            var supportStaff = new SupportStaff("Data Link Support Staff", 1)
            {
                Abbreviation = "DLSS"
            };

            return supportStaff;
        }

        /// <summary>
        /// Gets a valid test NATO Organisation.
        /// </summary>
        /// <returns>Valid NATO Organisation.</returns>
        private NatoBody GetTestNatoOrganisation()
        {
            var natoOrganisation = new NatoBody("Allied Command Operations", 2)
            {
                Abbreviation = "ACO"
            };

            return natoOrganisation;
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
