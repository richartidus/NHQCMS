using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;

namespace Nato.Cms.Domain.Workflows.Tests.Mocks
{
    /// <summary>
    /// Creates and populates mock <see cref="UnitOfWork"/> objects for use in tests.
    /// </summary>
    public class UnitOfWorkMocker
    {
        /// <summary>
        /// Mock unit of work facade
        /// </summary>
        /// <returns>Mock <see cref="UnitOfWork"/> object with un-configured repositories.</returns>
        public static Mock<UnitOfWork> MockUnitOfWork()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Platform>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Service>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DataLinkCategory>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DataLinkImplementationPriority>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DataLink>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentOwner>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<PlatformRole>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<CapabilityTeam>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Meeting>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Document>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Classification>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentNumberComponentOrdering>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ConfigurationItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentType>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Releasability>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<User>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Movement>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Section>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<NatoRankTitle>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentOwner>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Community>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ConfigurationItemEdition>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<FileType>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Account>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Notification>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<VotingPeriod>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<RevisionVotingPeriodLink>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<VotingHistory>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<File>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<SectionHeader>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaAction>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaReferences>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ReportSectionHeader>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ReportAgendaItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ReportReference>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ReportAction>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Report>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Agenda>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Nation>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<SupportStaff>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<NatoAgency>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<NatoBody>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<GlobalPermission>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AccountPermission>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Group>>().Object);
            return mockUnitOfWork;
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Group}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Group>> MockGroupSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new List<Group> { GroupModels.GetValidCapabilityTeam() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{CapabilityTeam}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<CapabilityTeam>> MockCapabilityTeamSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CapabilityTeam>, CapabilityTeam>(
                new List<CapabilityTeam> { GroupModels.GetValidCapabilityTeam() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Account}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Account>> MockAccountSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                new List<Account> { AccountModels.GetValidAccount() });
        }

        /// <summary>
        /// Returns a new Mock <see cref="Nation"/> repository with test data.
        /// </summary>
        /// <returns>New Mock Nation repository with test data.</returns>
        public static Mock<GenericRepository<Nation>> MockNationSetup()
        {
            Nation nation = new Nation("United Kingdom", 1)
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB",
                Communities = new List<Community>()
                {
                    MockCommunitySetup().Object.Get().First()
                }
            };

            var nationRepo = new Mock<GenericRepository<Nation>>();

            nationRepo.Setup(n => n.Get(nation.Id)).Returns(nation);

            nationRepo.Setup(n => n.Get(false)).Returns(new List<Nation> { nation });

            return nationRepo;
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{SupportStaff}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<SupportStaff>> MockSupportStaffSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(
                new[] { DocumentOwnerModels.GetValidSupportStaff() });
        }

        public static Mock<GenericRepository<NatoRankTitle>> MockNatoRankTitleSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoRankTitle>, NatoRankTitle>(
                new List<NatoRankTitle>
                {
                    NatoRankTitleModels.GetValidRank(),
                    NatoRankTitleModels.GetValidTitle(),
                    NatoRankTitleModels.GetValidNatoGrade()
                });
        }

        public static Mock<GenericRepository<User>> MockUserSetup(Account associatedAccount = null)
        {
            // Guid of the user created in unit tests.
            var userGuid = Guid.Parse("12341234-1234-1234-1234-123412341234");

            var user = UserModels.GetValidUser();
            user.Country = MockNationSetup().Object.Get(1);
            user.Nationality = MockNationSetup().Object.Get(1);
            user.NatoRankTitle = MockNatoRankTitleSetup().Object.Get(1);
            user.Status = Statuses.Industry;
            user.SubStatus = null;
            user.SuperUser = true;
            user.AspNetMembershipId = userGuid;

            if (associatedAccount != null)
            {
                user.Accounts = new List<Account> { associatedAccount };
            }

            var userRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                    new List<User> { user });

            return userRepo;
        }

        public static Mock<GenericRepository<Meeting>> MockMeetingSetup()
        {
            CapabilityTeam group = MockCapabilityTeamSetup().Object.Get(1);
            List<Meeting> meetings = new List<Meeting>
            {
                new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), group, 1)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
                new Meeting(2, DateTime.Parse("06/02/2012"), DateTime.Parse("09/02/2012"), group, 2)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
                new Meeting(3, DateTime.Parse("11/06/2012"), DateTime.Parse("15/06/2012"), group, 3)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
                new Meeting(4, DateTime.Parse("05/11/2012"), DateTime.Parse("09/11/2012"), group, 4)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
                new Meeting(5, DateTime.Parse("18/02/2013"), DateTime.Parse("21/02/2013"), group, 5)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
                new Meeting(6, DateTime.Parse("03/06/2013"), DateTime.Parse("07/06/2013"), group, 6)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
                new Meeting(7, DateTime.Parse("28/10/2014"), DateTime.Parse("31/10/2014"), group, 7)
                {
                    Host = MockNationSetup().Object.Get(1)
                },
            };

            var mockMeeting =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Meeting>, Meeting>(meetings);

            mockMeeting.Setup(m => m.Get(false)).Returns(meetings);
            mockMeeting.Setup(m => m.Get(1)).Returns(meetings[1]);
            mockMeeting.Setup(m => m.Get(2)).Returns(meetings[2]);

            // mockMeeting.Setup(r => r.Get(group)).Returns(meetings);
            return mockMeeting;
        }

        public static Mock<GenericRepository<Community>> MockCommunitySetup()
        {
            List<Community> communities = new List<Community>()
            {
                new Community("North Atlantic Treaty Organisation", "NATO", 1)
                {
                    IsNatoCommunity = true,
                    Nations = new List<Nation> { NationModels.GetValidNation() }
                },
                new Community("European Atlantic Partnership Council", "EAPC", 2),
                new Community("Partnership for Peace", "PfP", 3)
            };

            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Community>, Community>(
                communities);
        }

        public static Mock<GenericRepository<ConfigurationItem>> MockConfigItemSetup()
        {
            List<ConfigurationItem> items = new List<ConfigurationItem>
            {
                new ConfigurationItem(0, "STANAG 5516", "5516", MockNationSetup().Object.Get(1)),
                new ConfigurationItem(1, "STANAG 5511", "5511", MockNationSetup().Object.Get(1)),
                new ConfigurationItem(2, "STANAG 5522", "5522", MockNationSetup().Object.Get(1))
            };

            var mockConfigItem = new Mock<GenericRepository<ConfigurationItem>>();

            mockConfigItem.Setup(m => m.Get(false)).Returns(items);

            return mockConfigItem;
        }

        public static Mock<GenericRepository<VotingPeriod>> MockVotingPeriodSetup()
        {
            Meeting meeting1 = MeetingModels.GetValidMeeting();
            Meeting meeting2 = MeetingModels.GetValidMeeting();
            List<VotingPeriod> periods = new List<VotingPeriod>
            {
                new VotingPeriod(DateTime.UtcNow, DateTime.UtcNow.AddDays(5), 1, 1) { Meeting = meeting1 },
                new VotingPeriod(DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(10), 1, 2) { Meeting = meeting2 },
                new VotingPeriod(DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(15), 1, 3) { Meeting = meeting2 }
            };

            var mockVotingPeriodRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<VotingPeriod>, VotingPeriod>(periods);
            return mockVotingPeriodRepo;
        }

        public static Mock<GenericRepository<DataLink>> MockDataLinkSetup()
        {
            var mockDataLink = new Mock<GenericRepository<DataLink>>();

            DataLink link = new DataLink("test", null, 1);

            mockDataLink.Setup(d => d.Get(false)).Returns(new List<DataLink> { link });

            return mockDataLink;
        }

        public static Mock<GenericRepository<DocumentOwner>> MockDocumentOwnerSetup()
        {
            IEnumerable<DocumentOwner> mockOwners = MockNationSetup().Object.Get();

            var mockedRepository = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<DocumentOwner>, DocumentOwner>(
                    mockOwners);

            return mockedRepository;
        }

        public static Mock<GenericRepository<Platform>> MockPlatformSetup()
        {
            List<Platform> mockPlatforms = new List<Platform>
            {
                new Platform("SSSB", MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1), 1)
                {
                    Owner = MockNationSetup().Object.Get(1),
                    OwnerId = MockNationSetup().Object.Get(1).Id,
                    Role = MockRoleSetup().Object.Get(114)
                },
                new Platform("ARS", MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1), 2)
                {
                    Owner = MockNationSetup().Object.Get(1),
                    OwnerId = MockNationSetup().Object.Get(1).Id,
                    Role = MockRoleSetup().Object.Get(91),
                },
                new Platform("MASE/CSI", MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1), 3)
                {
                    Owner = MockNationSetup().Object.Get(1),
                    OwnerId = MockNationSetup().Object.Get(1).Id,
                    Role = MockRoleSetup().Object.Get(34),
                },
                new Platform("HERIKKS", MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(3), 4)
                {
                    Owner = MockNationSetup().Object.Get(1),
                    OwnerId = MockNationSetup().Object.Get(1).Id,
                    Role = MockRoleSetup().Object.Get(37)
                },
                new Platform("TMRC", MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1), 5)
                {
                    Owner = MockNationSetup().Object.Get(1),
                    OwnerId = MockNationSetup().Object.Get(1).Id,
                    Role = MockRoleSetup().Object.Get(95),
                },
                new Platform("PEACE EAGLE", MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1), 6)
                {
                    Owner = MockNationSetup().Object.Get(1),
                    OwnerId = MockNationSetup().Object.Get(1).Id,
                    Role = MockRoleSetup().Object.Get(46),
                }
            };

            var mockPlatform = new Mock<GenericRepository<Platform>>();

            mockPlatform.Setup(m => m.Get(false)).Returns(mockPlatforms);
            mockPlatform.Setup(m => m.Get(1)).Returns(mockPlatforms[0]);
            mockPlatform.Setup(m => m.Get(2)).Returns(mockPlatforms[1]);
            mockPlatform.Setup(m => m.Get(3)).Returns(mockPlatforms[2]);
            mockPlatform.Setup(m => m.Get(4)).Returns(mockPlatforms[3]);
            mockPlatform.Setup(m => m.Get(5)).Returns(mockPlatforms[4]);
            mockPlatform.Setup(m => m.Get(6)).Returns(mockPlatforms[5]);

            return mockPlatform;
        }

        public static Mock<GenericRepository<Service>> MockServiceSetup()
        {
            var services = new List<Service>
            {
                new Service("AIR FORCE", 1),
                new Service("NAVY", 2),
                new Service("ARMY", 3)
            };

            var mockService = new Mock<GenericRepository<Service>>();

            mockService.Setup(s => s.Get(false)).Returns(services);
            mockService.Setup(s => s.Get(1)).Returns(services[0]);
            mockService.Setup(s => s.Get(2)).Returns(services[1]);
            mockService.Setup(s => s.Get(3)).Returns(services[2]);

            return mockService;
        }

        public static Mock<GenericRepository<PlatformRole>> MockRoleSetup()
        {
            var roles = new List<PlatformRole>
            {
                new PlatformRole("AIR DEFENCE AND CONTROL", 34),
                new PlatformRole("AIR DEFENSE EW C2", 37),
                new PlatformRole("AIRBORNE EW & C3", 46),
                new PlatformRole("C2& AIR DEFENCE", 91),
                new PlatformRole("C3", 95),
                new PlatformRole("EW / DATA FORWARDING", 114)
            };

            var mockRoleSetup = new Mock<GenericRepository<PlatformRole>>();

            mockRoleSetup.Setup(r => r.Get(34)).Returns(roles[0]);
            mockRoleSetup.Setup(r => r.Get(37)).Returns(roles[1]);
            mockRoleSetup.Setup(r => r.Get(46)).Returns(roles[2]);
            mockRoleSetup.Setup(r => r.Get(91)).Returns(roles[3]);
            mockRoleSetup.Setup(r => r.Get(95)).Returns(roles[4]);
            mockRoleSetup.Setup(r => r.Get(114)).Returns(roles[5]);

            return mockRoleSetup;
        }

        /// <summary>
        /// Gets a mock repository for <see cref="OfficeSymbol"/> with samples.
        /// </summary>
        /// <returns>Mock for the repository.</returns>
        public static Mock<GenericRepository<OfficeSymbol>> MockOfficeSymbolSetup()
        {
            var officeSymbols = new List<OfficeSymbol>
            {
                OfficeSymbolModels.GetValidOfficeSymbol()
            };

            return RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(officeSymbols);
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{NatoBody}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<NatoBody>> MockNatoBodySetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoBody>, NatoBody>(
                new List<NatoBody> { NatoBodyModels.GetValidNatoBody() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{NatoAgency}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<NatoAgency>> MockNatoAgencySetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(
                new List<NatoAgency> { NatoAgencyModels.GetValidNatoAgency() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{MilitaryService}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<MilitaryService>> MockMilitaryServiceSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MilitaryService>, MilitaryService>(
                new List<MilitaryService> { MilitaryServiceModel.GetValidMilitaryService(1) });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Notification}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Notification>> MockNotificationSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new List<Notification> { NotificationModels.GetValidNotification() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Releasability}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Releasability>> MockReleasabilitySetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Releasability>, Releasability>(
                new List<Releasability>
                {
                    ReleasabilityModels.GetValidReleasability(),
                    ReleasabilityModels.GetOriginatorsChoiceReleasability()
                });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{RevisionVotingPeriodLink}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<RevisionVotingPeriodLink>> MockRevisionVotingPeriodLinkSetup()
        {
            return RepositoryMockingHelpers.GetEmptyMockedRepository<
                GenericRepository<RevisionVotingPeriodLink>, RevisionVotingPeriodLink>();
        }
    }
}
