using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Security;
using Moq;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Domain.Workflows.Tests.Mocks
{
    public class UnitOfWorkMocker
    {
        /// <summary>
        /// Guid of the user created in unit tests
        /// </summary>
        private static readonly Guid USER_GUID = Guid.Parse("12341234-1234-1234-1234-123412341234");

        /// <summary>
        /// Mock unit of work facade
        /// </summary>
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
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentVotingLink>>().Object);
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
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaReleasability>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<GlobalPermission>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AccountPermission>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Group>>().Object);
            return mockUnitOfWork;
        }

        public static Mock<GenericRepository<CapabilityTeam>> MockGroupSetup()
        {
            CapabilityTeam sampleGroup = new CapabilityTeam("TDL CaT", 1)
            {
                DocumentPrefix = "TDL",
                GroupType = GroupType.CATLevel
            };

            var groupRepo = new Mock<GenericRepository<CapabilityTeam>>();

            groupRepo.Setup(r => r.Get(sampleGroup.Id)).Returns(sampleGroup);
            groupRepo.Setup(r => r.Get(false)).Returns(new List<CapabilityTeam> { sampleGroup });

            return groupRepo;
        }

        public static Mock<GenericRepository<Account>> MockAccountSetup()
        {
            var accRepo = new Mock<GenericRepository<Account>>();
            Account account = new Account
            {
                Group = MockGroupSetup().Object.Get(1),
                Role = Role.GroupManager,
                User = MockUserSetup().Object.Get(1),
                Approved = true,
                Activated = true,
                Status = Account.AccountStatus.Activated
            };

            accRepo.Setup(a => a.Get(1)).Returns(account);
            accRepo.Setup(a => a.Get(false)).Returns(new List<Account> { account });

            return accRepo;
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

        public static Mock<GenericRepository<SupportStaff>> MockSupportStaffSetup()
        {
            var supportStaff = new SupportStaff("Data Link Support Staff", 1)
            {
                Abbreviation = "DLSS"
            };

            var participatingEntityRepo = new Mock<GenericRepository<SupportStaff>>();

            participatingEntityRepo.Setup(n => n.Get(supportStaff.Id)).Returns(supportStaff);

            return participatingEntityRepo;
        }

        public static Mock<GenericRepository<NatoRankTitle>> MockRankTitleSetup()
        {
            NatoRankTitle rankTitle = new NatoRankTitle("Mr", 1)
            {
                RankOrTitle = NatoRankTitle.RankTitle.Title
            };

            var rankTitleRepo = new Mock<GenericRepository<NatoRankTitle>>();

            rankTitleRepo.Setup(r => r.Get(rankTitle.Id)).Returns(rankTitle);

            return rankTitleRepo;
        }

        public static Mock<GenericRepository<User>> MockUserSetup(Account associatedAccount = null)
        {
            User user = new User(1)
            {
                FirstName = "Foo",
                LastName = "Bar",
                Organisation = "borwell",
                Position = "test",
                Email = "foo.bar@borwell.com",
                Phone = "54619169615",
                AddressLine1 = "Malvern Hills Science Park",
                AddressLine2 = "Unit 32",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                Country = MockNationSetup().Object.Get(1),
                Nationality = MockNationSetup().Object.Get(1),
                NatoRankTitle = MockRankTitleSetup().Object.Get(1),
                Status = User.Statuses.Industry,
                SubStatus = null,
                SuperUser = true,
                AspNetMembershipId = USER_GUID
            };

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
            CapabilityTeam group = MockGroupSetup().Object.Get(1);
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
                new Community("North Atlantic Treaty Organisation", "NATO", 1) { IsNatoCommunity = true },
                new Community("European Atlantic Partnership Council", "EAPC", 2),
                new Community("Partnership for Peace", "PfP", 3)
            };

            var mockCommunityRepo = new Mock<GenericRepository<Community>>();
            mockCommunityRepo.Setup(m => m.Get(false)).Returns(communities);
            mockCommunityRepo.Setup(m => m.Get(It.IsAny<int>())).Returns<int>((id) =>
            {
                return communities.FirstOrDefault(community => community.Id == id);
            });

            return mockCommunityRepo;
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

        public static Mock<IMembershipService> MockMembershipService()
        {
            var existingUsernames = new List<string>
            {
                "NewmanB01",
                "NewmanB02",
                "MaddersonJ01"
            };

            var mockMembershipUser = new Mock<MembershipUser> { DefaultValue = DefaultValue.Mock };
            mockMembershipUser.Setup(u => u.ProviderUserKey).Returns(USER_GUID);

            var mockMembershipService = new Mock<IMembershipService>();

            mockMembershipService.Setup(set => set.GetUser(It.IsAny<string>())).Returns(
                (string s) =>
                {
                    if (existingUsernames.Contains(s))
                    {
                        return mockMembershipUser.Object;
                    }

                    return null;
                });

            mockMembershipService.Setup(set => set.GetUser()).Returns(mockMembershipUser.Object);

            return mockMembershipService;
        }

        public static Mock<GenericRepository<VotingPeriod>> MockVotingPeriodSetup()
        {
            Meeting meeting1 = MockMeetingSetup().Object.Get(1);
            Meeting meeting2 = MockMeetingSetup().Object.Get(1);
            List<VotingPeriod> periods = new List<VotingPeriod>
            {
                new VotingPeriod(DateTime.UtcNow, DateTime.UtcNow.AddDays(5), 1, 1) { Meeting = meeting1 },
                new VotingPeriod(DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(10), 1, 2) { Meeting = meeting2 },
                new VotingPeriod(DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(15), 1, 3) { Meeting = meeting2 }
            };

            var mockVotingPeriodRepo = new Mock<GenericRepository<VotingPeriod>>();
            mockVotingPeriodRepo.Setup(v => v.Get(false)).Returns(periods);
            mockVotingPeriodRepo.Setup(v => v.Get(1)).Returns(periods[1]);
            mockVotingPeriodRepo.Setup(v => v.Get(2)).Returns(periods[2]);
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

        public static IEnumerable<DataLinkImplementationDetail> MockPlatformDataPrioritySetup()
        {
            var priorityOne = new DataLinkImplementationPriority("Primary", 1);
            var priorityTwo = new DataLinkImplementationPriority("Secondary", 2);
            var priorityThree = new DataLinkImplementationPriority("Tertiary", 3);

            List<DataLinkImplementationDetail> platformDataLinks = new List<DataLinkImplementationDetail>
            {
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(1),
                    MockDataLinkSetup().Object.Get(1),
                    priorityTwo,
                    18)
                {
                    StartDate = DateTime.Parse("2015-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2029-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(1),
                    MockDataLinkSetup().Object.Get(1),
                    priorityOne,
                    20)
                {
                    StartDate = DateTime.Parse("2010-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2014-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(2),
                    MockDataLinkSetup().Object.Get(1),
                    priorityThree,
                    26)
                {
                    StartDate = DateTime.Parse("2013-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2029-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(3),
                    MockDataLinkSetup().Object.Get(1),
                    priorityThree,
                    28)
                {
                    StartDate = DateTime.Parse("2015-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2099-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(4),
                    MockDataLinkSetup().Object.Get(1),
                    priorityThree,
                    32)
                {
                    StartDate = DateTime.Parse("2016-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2099-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(3),
                    MockDataLinkSetup().Object.Get(1),
                    priorityTwo,
                    50)
                {
                    StartDate = DateTime.Parse("2013-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2014-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(5),
                    MockDataLinkSetup().Object.Get(1),
                    priorityTwo,
                    51)
                {
                    StartDate = DateTime.Parse("2016-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2099-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(4),
                    MockDataLinkSetup().Object.Get(1),
                    priorityTwo,
                    59)
                {
                    StartDate = DateTime.Parse("2012-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2015-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(3),
                    MockDataLinkSetup().Object.Get(1),
                    priorityOne,
                    68)
                {
                    StartDate = DateTime.Parse("2010-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2012-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(
                    MockPlatformSetup().Object.Get(6),
                    MockDataLinkSetup().Object.Get(1),
                    priorityOne,
                    129)
                {
                    StartDate = DateTime.Parse("2010-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2011-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                }
            };

            return platformDataLinks;
        }
    }
}
