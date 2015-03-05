using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Mail;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Methods that are used throughout access request tests.
    /// </summary>
    static class AccessRequestTestShared
    {
        /// <summary>
        /// Gets a valid access request for use in testing.
        /// </summary>
        /// <returns>Access request containing valid data.</returns>
        public static IAccessRequest GetSampleAccessRequest()
        {
            var validRequest = new AccessRequest
            {
                TitleId = GetSampleRankTitles()[0].Id,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = GetSampleNation().Id,
                Status = User.Statuses.Industry,
                Organisation = "borwell Ltd.",
                Position = "Software Engineer",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                CountryId = GetSampleNation().Id,
                UserType = Account.Roles.User,
                GroupId = GetSampleGroups()[0].Id,
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980"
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
                new Group(1, "Test Group 1"),
                new Group(2, "Test Group 2")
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
        public static Mock<IAccountRepository> GetPreparedMockAccountRepository()
        {
            var mockAccountRepo = GetMockedRepositoryWithSamples<IAccountRepository, Account>(GetSampleAccounts());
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
                    Role = Account.Roles.HeadOfDelegation,
                    Group = GetSampleGroups()[0],
                    User = GetSampleUsers()[0],
                    Status = Account.AccountStatus.Activated
                },
                new Account(2)
                {
                    Role = Account.Roles.Manager,
                    Group = GetSampleGroups()[0],
                    User = GetSampleUsers()[1],
                    Status = Account.AccountStatus.Activated
                },
                new Account(3)
                {
                    Role = Account.Roles.Manager,
                    Group = GetSampleGroups()[1],
                    User = GetSampleUsers()[2],
                    Status = Account.AccountStatus.Activated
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
            var nation = new Nation("United Kingdom", 1);
            return nation;
        }

        /// <summary>
        /// Gets a valid test Rank/Title.
        /// </summary>
        /// <returns>Valid Rank/Title.</returns>
        public static List<NatoRankTitle> GetSampleRankTitles()
        {
            var rankTitles = new List<NatoRankTitle>
            {
                new NatoRankTitle("Mr", 1)
            };

            return rankTitles;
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
        /// Gets a mocked rank/title repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked NatoRankTitle repository with test data.</returns>
        public static Mock<INatoRankTitleRepository> GetPreparedMockNatoRankTitleRepository()
        {
            var mockRankTitleRepo = GetMockedRepositoryWithSamples<INatoRankTitleRepository, NatoRankTitle>(GetSampleRankTitles());
            return mockRankTitleRepo;
        }

        /// <summary>
        /// Gets a mocked group repository which contains test objects for certain IDs.
        /// </summary>
        /// <returns>Mocked Group repository with test data.</returns>
        public static Mock<IGroupRepository> GetPreparedMockGroupRepository()
        {
            var mockGroupRepo = GetMockedRepositoryWithSamples<IGroupRepository, Group>(GetSampleGroups());
            return mockGroupRepo;
        }

        /// <summary>
        /// Gets a mocked participating entity repository which contains test objects for certain IDs.
        /// Doesn't use GetMockedRepositoryWithSamples because it contains multiple data types.
        /// </summary>
        /// <returns>Mocked Participating Entity repository with test data.</returns>
        public static Mock<IParticipatingEntityRepository> GetPreparedMockParticipatingEntityRepo()
        {
            var mockParticipatingEntityRepo = new Mock<IParticipatingEntityRepository>();

            var testSupportStaff = GetSampleSupportStaff();
            mockParticipatingEntityRepo.Setup(repo => repo.Get<SupportStaff>(testSupportStaff.Id)).Returns(testSupportStaff);

            var testNatoOrganisation = GetSampleNatoOrganisation();
            mockParticipatingEntityRepo.Setup(repo => repo.Get<NatoBody>(testNatoOrganisation.Id)).Returns(testNatoOrganisation);

            var testNation = GetSampleNation();
            mockParticipatingEntityRepo.Setup(repo => repo.Get<Nation>(testNation.Id)).Returns(testNation);

            return mockParticipatingEntityRepo;
        }

        /// <summary>
        /// Gets a mocked repository and sets it up to return the provided sample models.
        /// </summary>
        /// <typeparam name="TRepository">The type of repository to mock.</typeparam>
        /// <typeparam name="TModel">The model to use in the mock repository.</typeparam>
        /// <param name="samples">List of sample models that the repository will return.</param>
        /// <returns>Mocked repository containing passed samples.</returns>
        private static Mock<TRepository> GetMockedRepositoryWithSamples<TRepository, TModel>(List<TModel> samples)
            where TRepository : class, IBasicRepository<TModel, int>
            where TModel : DataStoreEntityBase<TModel, int>
        {
            var repository = new Mock<TRepository>();

            repository.Setup(repo => repo.Get(false)).Returns(samples);
            repository.Setup(repo => repo.Get(It.IsAny<Expression<Func<TModel, bool>>>(), false))
                .Returns<Expression<Func<TModel, bool>>, bool>((expression, includeArchived) => samples.Where(expression.Compile()));

            foreach (var sample in samples)
            {
                repository.Setup(repo => repo.Get(sample.Id)).Returns(sample);
            }

            return repository;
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
                .Returns((string primaryAddress, string additionalAddress) =>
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
    }
}
