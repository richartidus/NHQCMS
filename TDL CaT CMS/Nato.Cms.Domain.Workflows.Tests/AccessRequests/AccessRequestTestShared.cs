using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Reflection;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Methods that are used throughout access request tests.
    /// </summary>
    internal static class AccessRequestTestShared
    {
        /// <summary>
        /// Gets a valid <see cref="IAccessRequest"/> for use in testing.
        /// </summary>
        /// <param name="status">The <see cref="Statuses"/> to use.</param>
        /// <param name="accountRole">The <see cref="AccountRole"/> to use.</param>
        /// <param name="groupId">The <see cref="Group"/> identifier to use.</param>
        /// <returns>The valid <see cref="IAccessRequest"/>.</returns>
        public static IAccessRequest GetSampleAccessRequest(Statuses status = Statuses.Industry, AccountRole accountRole = AccountRole.User, int groupId = 1)
        ////public static IAccessRequest GetSampleAccessRequest(AccountRole accountRole, int groupId, int? organisationId)
        {
            return new AccessRequest
            {
                Status = status,
                UserType = accountRole,
                GroupId = groupId,
                TitleId = NatoRankTitleModels.GetValidTitle().Id,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = NationModels.GetValidNation().Id,
                Organisation = "borwell Ltd.",
                Position = "Software Engineer",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                CountryId = NationModels.GetValidNation().Id,
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980",
                Reason = "Sample reason."
            };
        }

        /// <summary>
        /// Gets a valid Industry <see cref="IAccessRequest"/> for use in testing.
        /// </summary>
        /// <returns>The valid Industry <see cref="IAccessRequest"/>.</returns>
        public static IAccessRequest GetSampleAccessRequestIndustry()
        {
            var mockWorkflow = GetPreparedReposForMockWorkflow();
            var accessRequest = GetSampleAccessRequest(Statuses.Industry, AccountRole.User, mockWorkflow.Group.Id);
            return accessRequest;
        }

        /// <summary>
        /// Gets a valid NATO Agency <see cref="IAccessRequest"/> for use in testing.
        /// </summary>
        /// <param name="accountRole">The <see cref="AccountRole"/> to use.</param>
        /// <returns>The valid NATO Agency <see cref="IAccessRequest"/>.</returns>
        public static IAccessRequest GetSampleAccessRequestNatoAgency(AccountRole accountRole)
        {
            var mockWorkflow = GetPreparedReposForMockWorkflow();
            var accessRequest = GetSampleAccessRequest(Statuses.NATO, accountRole, mockWorkflow.Group.Id);
            accessRequest.OrganisationId = mockWorkflow.NatoAgency.Id;
            return accessRequest;
        }

        /// <summary>
        /// Gets a list of sample groups.
        /// </summary>
        /// <returns>List of sample groups.</returns>
        public static List<Group> GetSampleGroups()
        {
            var groups = new List<Group>
            {
                new CapabilityTeam("Test Group 1", 1) { SupportStaff = DocumentOwnerModels.GetValidSupportStaff(1) },
                new CapabilityTeam("Test Group 2", 2) { SupportStaff = DocumentOwnerModels.GetValidSupportStaff(2) }
            };

            return groups;
        }

        /// <summary>
        /// Gets a list of sample users.
        /// </summary>
        /// <returns>List of sample users.</returns>
        public static List<User> GetSampleUsers()
        {
            var users = new List<User>
            {
                new User(1)
                {
                    Email = "SampleUser1@borwell.com",
                    Nationality = NationModels.GetValidNation()
                },
                new User(2)
                {
                    Email = "SampleUser2@borwell.com",
                    Nationality = NationModels.GetValidNation()
                },
                new User(3)
                {
                    Email = "SampleUser3@borwell.com",
                    Nationality = NationModels.GetValidNation()
                }
            };

            return users;
        }

        /// <summary>
        /// Gets <see cref="WorkflowWithMockedRepos"/> with the repository properties mocked.
        /// </summary>
        /// <returns>Object containing mocked repositories to use in a work flow.</returns>
        public static WorkflowWithMockedRepos GetPreparedReposForMockWorkflow()
        {
            // Mail handler mock.
            var mailSentList = new List<string>();
            var mockMailHandler = GetMockedMailHandler(mailSentList);

            // Url service mock.
            var mockUrlService = GetMockedUrlService();

            // Unit of Work mock.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            // Unit of Work mock - Group repo mock.
            var groupAccounts = new List<Account>();
            var groupMock = GroupModels.GetValidCapabilityTeamMock(1);
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);
            mockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object }).Object);

            // Unit of Work mock - Nato Body/Agency mocks.
            var natoAgency = NatoAgencyModels.GetValidNatoAgency(20);
            natoAgency.SeniorNatoBody = NatoBodyModels.GetValidNatoBody(21);
            mockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoBody>, NatoBody>(new List<NatoBody> { natoAgency.SeniorNatoBody }).Object);
            mockUnitOfWork.RegisterMockRepository(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(new List<NatoAgency> { natoAgency }).Object);

            // Unit of Work mock - others to be sorted.
            var mockAccountRepo = GetPreparedMockAccountRepository();
            ////var mockGroupRepo = GetPreparedMockGroupRepository();
            var mockNationRepo = UnitOfWorkMocker.MockNationSetup();
            var mockRankTitleRepo = UnitOfWorkMocker.MockNatoRankTitleSetup();
            var mockUserRepo = new Mock<GenericRepository<User>>();
            mockUnitOfWork.RegisterMockRepository(mockAccountRepo.Object);
            //// mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockNationRepo.Object);
            ////mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoAgencySetup().Object);
            ////mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoBodySetup().Object);
            mockUnitOfWork.RegisterMockRepository(mockRankTitleRepo.Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockSupportStaffSetup().Object);
            mockUnitOfWork.RegisterMockRepository(mockUserRepo.Object);

            return new WorkflowWithMockedRepos
            {
                MockMailHandler = mockMailHandler,
                MockUrlService = mockUrlService,
                MockUnitOfWork = mockUnitOfWork,
                MailSentList = mailSentList,
                Group = groupMock.Object,
                GroupAccounts = groupAccounts,
                NatoAgency = natoAgency,

                MockAccountRepo = mockAccountRepo,
                MockUserRepo = mockUserRepo
            };
        }

        /// <summary>
        /// Gets a mock <see cref="UnitOfWork"/> prepared for tests that involve getting available roles.
        /// </summary>
        /// <returns>Mock with sample repositories.</returns>
        public static Mock<UnitOfWork> GetMockUnitOfWorkForAvailableRolesTests()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            // Change sample group to have no accounts in it so we can add them when required.
            var groupModel = GroupModels.GetValidCapabilityTeam();
            groupModel.Accounts = new List<Account>();
            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupModel }).Object;

            var nationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                new[] { NationModels.GetValidNation() }).Object;

            var supportStaffRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(
                new[] { DocumentOwnerModels.GetValidSupportStaff() }).Object;

            mockUnitOfWork.RegisterMockRepository(groupRepository);
            mockUnitOfWork.RegisterMockRepository(nationRepository);
            mockUnitOfWork.RegisterMockRepository(supportStaffRepository);

            return mockUnitOfWork;
        }

        /// <summary>
        /// Gets a mocked URL service that returns URLs.
        /// </summary>
        /// <returns>Mocked URL service.</returns>
        private static Mock<IUrlService> GetMockedUrlService()
        {
            var mockUrlService = new Mock<IUrlService>();
            mockUrlService.Setup(
                service => service.GetAbsoluteUrl(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<object>()))
                .Returns(
                    (string controller, string action, object routeValues) =>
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

                        return $"http://testdomain.local/{controller}/{action}?{queryValues}";
                    });

            return mockUrlService;
        }

        /// <summary>
        /// Gets a mocked accounts repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked account repository with test data.</returns>
        private static Mock<GenericRepository<Account>> GetPreparedMockAccountRepository()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                GetSampleAccounts());
        }

        /// <summary>
        /// Gets a list of sample accounts using the sample users and groups.
        /// </summary>
        /// <returns>List of sample accounts.</returns>
        private static IEnumerable<Account> GetSampleAccounts()
        {
            var accounts = new List<Account>
            {
                new Account(1)
                {
                    Role = AccountRole.HeadOfDelegation,
                    Group = GetSampleGroups()[0],
                    User = GetSampleUsers()[0],
                    Status = AccountStatus.Activated,
                    RecieveEmailNotifications = true,
                },
                new Account(2)
                {
                    Role = AccountRole.GroupManager,
                    Group = GetSampleGroups()[0],
                    User = GetSampleUsers()[1],
                    Status = AccountStatus.Activated,
                    RecieveEmailNotifications = true,
                },
                new Account(3)
                {
                    Role = AccountRole.GroupManager,
                    Group = GetSampleGroups()[1],
                    User = GetSampleUsers()[2],
                    Status = AccountStatus.Activated,
                    RecieveEmailNotifications = true,
                }
            };

            return accounts;
        }

        /// <summary>
        /// Gets a mocked group repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked Group repository with test data.</returns>
        private static Mock<GenericRepository<Group>> GetPreparedMockGroupRepository()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                GetSampleGroups());
        }

        /// <summary>
        /// Gets a mocked mail handler which mocks <see cref="IMailHandler.NewMailMessageFromSystem(string, string)"/>.
        /// </summary>
        /// <param name="mailSentList">The mail sent list to populate.</param>
        /// <returns>Mocked mail handler.</returns>
        private static Mock<IMailHandler> GetMockedMailHandler(List<string> mailSentList)
        {
            const string noReplyAddress = "noreply@nato.systems.ltd";

            var mockMailHandler = new Mock<IMailHandler>();

            mockMailHandler.Setup(handler => handler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(
                    (string primaryAddress, string additionalAddress) =>
                    {
                        mailSentList.Add(primaryAddress);

                        var mailMessage = new MailMessage(noReplyAddress, primaryAddress);

                        if (additionalAddress != null)
                        {
                            mailMessage.To.Add(additionalAddress);
                        }

                        return mailMessage;
                    });

            return mockMailHandler;
        }
    }
}
