using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Reflection;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Methods that are used throughout access request tests.
    /// </summary>
    internal static class AccessRequestTestShared
    {
        /// <summary>
        /// Gets a valid access request for use in testing.
        /// </summary>
        /// <returns>Access request containing valid data.</returns>
        /// <param name="status">Status of the access request.</param>
        public static IAccessRequest GetSampleAccessRequest(Statuses status = Statuses.Industry)
        {
            var validRequest = new AccessRequest
            {
                TitleId = GetSampleRankTitles()[0].Id,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = GetSampleNation().Id,
                Status = status,
                Organisation = "borwell Ltd.",
                Position = "Software Engineer",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                CountryId = GetSampleNation().Id,
                UserType = Role.NatoHeadOfDelegation,
                GroupId = GetSampleGroups()[0].Id,
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980",
                Reason = "Sample reason."
            };

            return validRequest;
        }

        /// <summary>
        /// Gets a list of sample groups.
        /// </summary>
        /// <returns>List of sample groups.</returns>
        public static List<Group> GetSampleGroups()
        {
            var groups = new List<Group>
            {
                new CapabilityTeam("Test Group 1", 1) { SupportStaff = DocumentOwnerModels.GetValidSupportStaff() },
                new CapabilityTeam("Test Group 2", 2) { SupportStaff = DocumentOwnerModels.GetValidSupportStaff() }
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
                    Nationality = GetSampleNation()
                },
                new User(2)
                {
                    Email = "SampleUser2@borwell.com",
                    Nationality = GetSampleNation()
                },
                new User(3)
                {
                    Email = "SampleUser3@borwell.com",
                    Nationality = GetSampleNation()
                }
            };

            return users;
        }

        /// <summary>
        /// Gets a mocked accounts repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked account repository with test data.</returns>
        public static Mock<GenericRepository<Account>> GetPreparedMockAccountRepository()
        {
            var mockAccountRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                    GetSampleAccounts());
            return mockAccountRepo;
        }

        /// <summary>
        /// Gets a list of sample accounts using the sample users and groups.
        /// </summary>
        /// <returns>List of sample accounts.</returns>
        public static List<Account> GetSampleAccounts()
        {
            var accounts = new List<Account>
            {
                new Account(1)
                {
                    Role = Role.NatoHeadOfDelegation,
                    Group = GetSampleGroups()[0],
                    User = GetSampleUsers()[0],
                    Status = Account.AccountStatus.Activated,
                    RecieveEmailNotifications = true,
                },
                new Account(2)
                {
                    Role = Role.GroupManager,
                    Group = GetSampleGroups()[0],
                    User = GetSampleUsers()[1],
                    Status = Account.AccountStatus.Activated,
                    RecieveEmailNotifications = true,
                },
                new Account(3)
                {
                    Role = Role.GroupManager,
                    Group = GetSampleGroups()[1],
                    User = GetSampleUsers()[2],
                    Status = Account.AccountStatus.Activated,
                    RecieveEmailNotifications = true,
                }
            };

            return accounts;
        }

        /// <summary>
        /// Gets a valid test Nation.
        /// </summary>
        /// <returns>Valid Nation.</returns>
        public static Nation GetSampleNation()
        {
            var nation = new Nation("United Kingdom", 1)
            {
                Communities = new List<Community>()
                {
                    new Community("North Atlantic Treaty Organisation", "NATO") { IsNatoCommunity = true }
                }
            };
            return nation;
        }

        /// <summary>
        /// Gets a valid test Rank/Title.
        /// </summary>
        /// <returns>Valid Rank/Title.</returns>
        public static List<NatoRankTitle> GetSampleRankTitles()
        {
            return new List<NatoRankTitle>
            {
                NatoRankTitleModels.GetValidTitle()
            };
        }

        /// <summary>
        /// Gets a valid test Support Staff.
        /// </summary>
        /// <returns>Valid Support Staff.</returns>
        public static SupportStaff GetSampleSupportStaff()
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
        public static NatoBody GetSampleNatoOrganisation()
        {
            var natoOrganisation = new NatoBody("Allied Command Operations", 2)
            {
                Abbreviation = "ACO"
            };

            return natoOrganisation;
        }

        /// <summary>
        /// Gets a valid test NATO agency.
        /// </summary>
        /// <returns>Valid NATO agency.</returns>
        public static NatoAgency GetSampleNatoAgency()
        {
            var natoAgency = new NatoAgency("Test Agency", GetSampleNatoOrganisation(), 4);
            return natoAgency;
        }

        /// <summary>
        /// Gets a mocked rank/title repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked NatoRankTitle repository with test data.</returns>
        public static Mock<GenericRepository<NatoRankTitle>> GetPreparedMockNatoRankTitleRepository()
        {
            var mockRankTitleRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoRankTitle>, NatoRankTitle>(
                    GetSampleRankTitles());
            return mockRankTitleRepo;
        }

        /// <summary>
        /// Gets a mocked group repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked Group repository with test data.</returns>
        public static Mock<GenericRepository<Group>> GetPreparedMockGroupRepository()
        {
            var mockGroupRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                    GetSampleGroups());
            return mockGroupRepo;
        }

        /// <summary>
        /// Gets a mocked repository which contains test objects for certain IDs.
        /// Doesn't use GetMockedRepositoryWithSamples because it contains multiple data types.
        /// </summary>
        /// <returns>Mocked repository with test data.</returns>
        public static Mock<GenericRepository<Nation>> GetPreparedMockNationRepo()
        {
            var mockRepo = new Mock<GenericRepository<Nation>>();

            var testNation = GetSampleNation();
            mockRepo.Setup(repo => repo.Get(testNation.Id)).Returns(testNation);

            return mockRepo;
        }

        /// <summary>
        /// Gets a mocked repository which contains test objects for certain IDs.
        /// Doesn't use GetMockedRepositoryWithSamples because it contains multiple data types.
        /// </summary>
        /// <returns>Mocked repository with test data.</returns>
        public static Mock<GenericRepository<SupportStaff>> GetPreparedMockSupportStaffRepo()
        {
            var mockRepo = new Mock<GenericRepository<SupportStaff>>();

            var testSupportStaff = GetSampleSupportStaff();
            mockRepo.Setup(repo => repo.Get(testSupportStaff.Id)).Returns(testSupportStaff);

            return mockRepo;
        }

        /// <summary>
        /// Gets a mocked repository which contains test objects for certain IDs.
        /// Doesn't use GetMockedRepositoryWithSamples because it contains multiple data types.
        /// </summary>
        /// <returns>Mocked repository with test data.</returns>
        public static Mock<GenericRepository<NatoBody>> GetPreparedMockNatoBodyRepo()
        {
            var mockRepo = new Mock<GenericRepository<NatoBody>>();

            var testNatoOrganisation = GetSampleNatoOrganisation();
            mockRepo.Setup(repo => repo.Get(testNatoOrganisation.Id)).Returns(testNatoOrganisation);

            return mockRepo;
        }

        /// <summary>
        /// Gets a mocked repository which contains test objects for certain IDs.
        /// Doesn't use GetMockedRepositoryWithSamples because it contains multiple data types.
        /// </summary>
        /// <returns>Mocked repository with test data.</returns>
        public static Mock<GenericRepository<NatoAgency>> GetPreparedMockNatoAgencyRepo()
        {
            var mockRepo = new Mock<GenericRepository<NatoAgency>>();
            var agency = GetSampleNatoAgency();
            mockRepo.Setup(repo => repo.Get(It.IsAny<int>())).Returns(agency);

            return mockRepo;
        }

        /// <summary>
        /// Gets a mocked mail handler which mocks NewMailMessageFromSystem().
        /// </summary>
        /// <returns>Mocked mail handler.</returns>
        public static Mock<IMailHandler> GetMockedMailHandler()
        {
            const string NO_REPLY_ADDRESS = "cms-support@borwell.com";

            var mockMailHandler = new Mock<IMailHandler>();

            mockMailHandler.Setup(handler => handler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(
                    (string primaryAddress, string additionalAddress) =>
                    {
                        var mailMessage = new MailMessage(NO_REPLY_ADDRESS, primaryAddress);

                        if (additionalAddress != null)
                        {
                            mailMessage.To.Add(additionalAddress);
                        }

                        return mailMessage;
                    });

            return mockMailHandler;
        }

        /// <summary>
        /// Gets a mocked URL service that returns URLs.
        /// </summary>
        /// <returns>Mocked URL service.</returns>
        public static Mock<IUrlService> GetMockedUrlService()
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

                        return string.Format("http://testdomain.local/{0}/{1}?{2}", controller, action, queryValues);
                    });

            return mockUrlService;
        }

        /// <summary>
        /// Gets <see cref="WorkflowWithMockedRepos"/> with the repository properties mocked.
        /// </summary>
        /// <returns>Object containing mocked repositories to use in a work flow.</returns>
        public static WorkflowWithMockedRepos GetPreparedReposForMockWorkflow()
        {
            var mockUrlService = GetMockedUrlService();
            var mockMailHandler = GetMockedMailHandler();

            var mockRankTitleRepo = GetPreparedMockNatoRankTitleRepository();
            var mockNationRepo = GetPreparedMockNationRepo();
            var mockSupportStaffRepo = GetPreparedMockSupportStaffRepo();
            var mockNatoOrganisationRepo = GetPreparedMockNatoBodyRepo();
            var mockNatoAgencyRepo = GetPreparedMockNatoAgencyRepo();
            var mockAccountRepo = GetPreparedMockAccountRepository();
            var mockGroupRepo = GetPreparedMockGroupRepository();
            var mockUserRepo = new Mock<GenericRepository<User>>();
            var mockNotificationRepo = new Mock<GenericRepository<Notification>>();

            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockRankTitleRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockNationRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockSupportStaffRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockNatoOrganisationRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockAccountRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockGroupRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockUserRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockNotificationRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockNatoAgencyRepo.Object);

            var workflowTestObject = new WorkflowWithMockedRepos
            {
                MockUnitOfWork = mockUnitOfWork,
                MockRankTitleRepo = mockRankTitleRepo,
                MockNationRepo = mockNationRepo,
                MockUserRepo = mockUserRepo,
                MockAccountRepo = mockAccountRepo,
                MockGroupRepo = mockGroupRepo,
                MockUrlService = mockUrlService,
                MockMailHandler = mockMailHandler
            };

            return workflowTestObject;
        }
    }
}
