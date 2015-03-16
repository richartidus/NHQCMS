using System;
using System.Collections.Generic;
using System.Web.Security;
using Moq;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Mocks
{
    class RepositoryFacadeMocker
    {
        public static Mock<RepositoryFacade> MockFacade()
        {
            var mockGroup = new Mock<IGroupRepository>();
            var mockMeeting = new Mock<IMeetingRepository>();
            var mockDocument = new Mock<IDocumentRepository>();
            var mockClassification = new Mock<IClassificationRepository>();
            var mockDocumentNumberComponentOrdering = new Mock<IDocumentNumberComponentOrderingRepository>();
            var mockConfigurationItem = new Mock<IConfigurationItemRepository>();
            var mockDocumentType = new Mock<IDocumentTypeRepository>();
            var mockReleasability = new Mock<IReleasabilityRepository>();
            var mockUser = new Mock<IUserRepository>();
            var mockMovementHistory = new Mock<IMovementHistoryRepository>();
            var mockMovement = new Mock<IMovementRepository>();
            var mockNatoRankTitle = new Mock<INatoRankTitleRepository>();
            var mockDocumentOwner = new Mock<IDocumentOwnerRepository>();
            var mockCommunity = new Mock<ICommunityRepository>();
            var mockConfigurationItemEdition = new Mock<IConfigurationItemEditionRepository>();
            var mockFileType = new Mock<IFileTypeRepository>();
            var mockAccount = new Mock<IAccountRepository>();
            var mockNotification = new Mock<INotificationRepository>();
            var mockVotingPeriod = new Mock<IVotingPeriodRepository>();
            var mockDocumentVotingLink = new Mock<IDocumentVotingLinkRepository>();
            var mockAccountRejection = new Mock<IAccountRejectionRepository>();
            var mockVotingHistory = new Mock<IVotingHistoryRepository>();
            var mockFileBase = new Mock<IFileBaseRepository>();
            var mockSectionHeader = new Mock<ISectionHeaderRepository>();
            var mockAgendaItem = new Mock<IAgendaItemRepository>();
            var mockAgendaAction = new Mock<IAgendaActionRepository>();
            var mockAgendaReference = new Mock<IAgendaReferenceRepository>();
            var mockReportSectionHeader = new Mock<IReportSectionHeaderRepository>();
            var mockReportAgendaItem = new Mock<IReportAgendaItemRepository>();
            var mockReportReferences = new Mock<IReportReferencesRepository>();
            var mockReportActions = new Mock<IReportActionsRepository>();
            var mockReport = new Mock<IReportRepository>();
            var mockAgenda = new Mock<IAgendaRepository>();
            var mockMeetingActionItem = new Mock<IMeetingActionItemRepository>();
            var mockActionItem = new Mock<IActionItemRepository>();
            var mockActionItemNations = new Mock<IActionItemNationsRepository>();

            return new Mock<RepositoryFacade>(
                mockGroup.Object,
                mockMeeting.Object,
                mockDocument.Object,
                mockClassification.Object,
                mockDocumentNumberComponentOrdering.Object,
                mockConfigurationItem.Object,
                mockDocumentType.Object,
                mockReleasability.Object,
                mockUser.Object,
                mockMovementHistory.Object,
                mockMovement.Object,
                mockNatoRankTitle.Object,
                mockCommunity.Object,
                mockConfigurationItemEdition.Object,
                mockFileType.Object,
                mockAccount.Object,
                mockNotification.Object,
                mockVotingPeriod.Object,
                mockDocumentVotingLink.Object,
                mockAccountRejection.Object,
                mockVotingHistory.Object,
                mockDocumentOwner.Object,
                mockFileBase.Object,
                mockSectionHeader.Object,
                mockAgendaItem.Object,
                mockAgendaAction.Object,
                mockAgendaReference.Object,
                mockReportSectionHeader.Object,
                mockReportAgendaItem.Object,
                mockReportReferences.Object,
                mockReportActions.Object,
                mockReport.Object,
                mockAgenda.Object,
                mockMeetingActionItem.Object,
                mockActionItem.Object,
                mockActionItemNations.Object
                );
        }

        public static Mock<IGroupRepository> MockGroupSetup()
        {
            Group sampleGroup = new Group(1, "TDL CaT")
            {
                DocumentPrefix = "TDL",
                GroupType = GroupType.CATLevel
            };

            var groupRepo = new Mock<IGroupRepository>();

            groupRepo.Setup(r => r.Get(sampleGroup.Id)).Returns(sampleGroup);

            return groupRepo;
        }

        public static Mock<IAccountRepository> MockAccountSetup()
        {
            var accRepo = new Mock<IAccountRepository>();
            Account account = new Account
            {
                Group = MockGroupSetup().Object.Get(1),
                Role = Account.Roles.Manager,
                User = MockUserSetup().Object.Get(1),
                Approved = true,
                Activated = true,
                Status = Account.AccountStatus.Activated
            };

            accRepo.Setup(a => a.Get(1)).Returns(account);
            accRepo.Setup(a => a.Get(false)).Returns(new List<Account> { account });

            return accRepo;

        }

        public static Mock<IDocumentOwnerRepository> MockNationSetup()
        {
            Nation nation = new Nation("United Kingdom", 1)
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };

            var nationRepo = new Mock<IDocumentOwnerRepository>();

            nationRepo.Setup(n => n.Get<Nation>(nation.Id)).Returns(nation);

            nationRepo.Setup(n => n.Get<Nation>(false)).Returns(new List<Nation> { nation });

            return nationRepo;
        }

        public static Mock<IDocumentOwnerRepository> MockSupportStaffSetup()
        {
            var supportStaff = new SupportStaff("Data Link Support Staff", 1)
            {
                Abbreviation = "DLSS"
            };

            var participatingEntityRepo = new Mock<IDocumentOwnerRepository>();

            participatingEntityRepo.Setup(n => n.Get<SupportStaff>(supportStaff.Id)).Returns(supportStaff);

            return participatingEntityRepo;
        }

        public static Mock<INatoRankTitleRepository> MockRankTitleSetup()
        {
            NatoRankTitle rankTitle = new NatoRankTitle("Mr", 1)
            {
                RankOrTitle = NatoRankTitle.RankTitle.Title
            };

            var rankTitleRepo = new Mock<INatoRankTitleRepository>();

            rankTitleRepo.Setup(r => r.Get(rankTitle.Id)).Returns(rankTitle);

            return rankTitleRepo;
        }

        public static Mock<IUserRepository> MockUserSetup()
        {
            User user = new User(1)
            {
                FirstName = "Jack",
                LastName = "Madderson",
                Organisation = "borwell",
                Position = "test",
                Email = "jack.madderson@borwell.com",
                Phone = "54619169615",
                AddressLine1 = "Malvern Hills Science Park",
                AddressLine2 = "Unit 32",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                Country = MockNationSetup().Object.Get<Nation>(1),
                Nationality = MockNationSetup().Object.Get<Nation>(1),
                NatoRankTitle = MockRankTitleSetup().Object.Get(1),
                Status = User.Statuses.Industry,
                SubStatus = null,
                SuperUser = true,
                AspNetMembershipId = Guid.Parse("46842bbb-8e6a-4ffd-92fc-618d2c1678f7")
            };

            var userRepo = new Mock<IUserRepository>();

            userRepo.Setup(u => u.Get(user.Id)).Returns(user);

            userRepo.Setup(u => u.Get(false)).Returns(new List<User> { user });

            return userRepo;
        }

        public static Mock<IMeetingRepository> MockMeetingSetup()
        {
            Group group = MockGroupSetup().Object.Get(1);
            List<Meeting> meetings = new List<Meeting>
            {
                new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), group, 1)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
                new Meeting(2, DateTime.Parse("06/02/2012"), DateTime.Parse("09/02/2012"), group, 2)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
                new Meeting(3, DateTime.Parse("11/06/2012"), DateTime.Parse("15/06/2012"), group, 3)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
                new Meeting(4, DateTime.Parse("05/11/2012"), DateTime.Parse("09/11/2012"), group, 4)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
                new Meeting(5, DateTime.Parse("18/02/2013"), DateTime.Parse("21/02/2013"), group, 5)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
                new Meeting(6, DateTime.Parse("03/06/2013"), DateTime.Parse("07/06/2013"), group, 6)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
                new Meeting(7, DateTime.Parse("28/10/2014"), DateTime.Parse("31/10/2014"), group, 7)
                {
                    Host = MockNationSetup().Object.Get<Nation>(1)
                },
            };

            var mockMeeting = new Mock<IMeetingRepository>();

            mockMeeting.Setup(m => m.Get(false)).Returns(meetings);
            mockMeeting.Setup(m => m.Get(1)).Returns(meetings[1]);
            mockMeeting.Setup(m => m.Get(2)).Returns(meetings[2]);
            mockMeeting.Setup(r => r.Get(group)).Returns(meetings);

            return mockMeeting;
        }

        public static Mock<ICommunityRepository> MockCommunitySetup()
        {
            List<Community> communities = new List<Community>()
            {
                new Community("NATO"),
                new Community("EAPC"),
                new Community("PfP")
            };

            var mockCommunityRepo = new Mock<ICommunityRepository>();
            mockCommunityRepo.Setup(m => m.Get(false)).Returns(communities);

            return mockCommunityRepo;
        }

        public static Mock<IConfigurationItemRepository> MockConfigItemSetup()
        {
            List<ConfigurationItem> items = new List<ConfigurationItem>
            {
                new ConfigurationItem(0, "STANAG 5516", "5516", MockNationSetup().Object.Get<Nation>(1)),
                new ConfigurationItem(1, "STANAG 5511", "5511", MockNationSetup().Object.Get<Nation>(1)),
                new ConfigurationItem(2, "STANAG 5522", "5522", MockNationSetup().Object.Get<Nation>(1))
            };

            var mockConfigItem = new Mock<IConfigurationItemRepository>();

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
            mockMembershipUser.Setup(u => u.ProviderUserKey).Returns("46842bbb-8e6a-4ffd-92fc-618d2c1678f7");

            var mockMembershipService = new Mock<IMembershipService>();

            mockMembershipService.Setup(set => set.GetUser(It.IsAny<string>())).Returns((string s) =>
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

        public static Mock<IVotingPeriodRepository> MockVotingPeriodSetup()
        {
            Meeting meeting1 = MockMeetingSetup().Object.Get(1);
            Meeting meeting2 = MockMeetingSetup().Object.Get(1);
            List<VotingPeriod> periods = new List<VotingPeriod>
            {
                new VotingPeriod(DateTime.UtcNow, DateTime.UtcNow.AddDays(5), 1, 1) {Meeting = meeting1},
                new VotingPeriod(DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(10), 1, 2) {Meeting = meeting2},
                new VotingPeriod(DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(15), 1, 3) {Meeting = meeting2}
            };

            var mockVotingPeriodRepo = new Mock<IVotingPeriodRepository>();
            mockVotingPeriodRepo.Setup(v => v.Get(false)).Returns(periods);
            mockVotingPeriodRepo.Setup(v => v.Get(1)).Returns(periods[1]);
            mockVotingPeriodRepo.Setup(v => v.Get(2)).Returns(periods[2]);
            return mockVotingPeriodRepo;
        }
    }
}

