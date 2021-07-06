using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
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
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DataLinkImplementationDetail>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DataLink>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentOwner>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<PlatformRole>>().Object);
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
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Agenda>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaSectionHeader>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaAgendaItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaReference>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaAction>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AgendaActionItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Record>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<RecordSectionHeader>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<RecordAgendaItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<RecordReference>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<RecordAction>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<RecordActionItem>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Nation>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<SupportStaff>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<NatoAgency>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<NatoBody>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<GlobalPermission>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AccountPermission>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<Group>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<ChangeProposal>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<MultinationalOrganisation>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<AdditionalAccountRole>>().Object);
            mockUnitOfWork.RegisterMockRepository(new Mock<GenericRepository<DocumentCollaboration>>().Object);
            return mockUnitOfWork;
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{DocumentCollaboration}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<DocumentCollaboration>> MockCollaborationSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<DocumentCollaboration>, DocumentCollaboration>(
                new List<DocumentCollaboration>
                {
                    DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, 1),
                    DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, 2),
                    DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, 3)
                });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{AdditionalAccountRole}"/>.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<AdditionalAccountRole>> MockAdditionalAccountRoleRepo()
        {
            var validAdditionalRoleSet = AdditionalAccountRoleModels.GetValidAdditionalRoleSet();
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<AdditionalAccountRole>, AdditionalAccountRole>(validAdditionalRoleSet);
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Group}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Group>> MockGroupSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new List<Group> { GroupModels.GetValidGroup() });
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
        /// Creates a mock <see cref="GenericRepository{DataLinkImplementationDetail}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<DataLinkImplementationDetail>> MockDataLinkImplementationDetailSetup()
        {
            Platform platform = new Platform(
                "Platform",
                MockDocumentOwnerSetup().Object.Get().First(),
                MockServiceSetup().Object.Get().First());
            var platformRepo = new Mock<GenericRepository<Platform>>();
            platformRepo.Setup(p => p.Get(1)).Returns(platform);

            DataLinkImplementationPriority priority = new DataLinkImplementationPriority(
                "Very high priority");
            var priorityRepo = new Mock<GenericRepository<DataLinkImplementationPriority>>();
            priorityRepo.Setup(p => p.Get(1)).Returns(priority);

            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<DataLinkImplementationDetail>,
                DataLinkImplementationDetail>( new List<DataLinkImplementationDetail>
                { DataLinkImplementationDetailModels.GetValidDataLinkImplementationDetail(
                    platform,
                    MockDataLinkSetup().Object.Get().First(),
                    priority)
                });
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

        /// <summary>
        /// Returns a valid repository mock for <see cref="NatoRankTitle"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="NatoRankTitle"/> entities. </returns>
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

        /// <summary>
        /// Return a valid repository mock for <see cref="ChangeProposal"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="ChangeProposal"/> entities.</returns>
        public static Mock<GenericRepository<ChangeProposal>> MockChangeProposalSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ChangeProposal>, ChangeProposal>(
                new List<ChangeProposal>
                {
                    DocumentModels.GetValidChangeProposal(1),
                    DocumentModels.GetValidChangeProposal(2),
                    DocumentModels.GetValidChangeProposal(3)
                });
        }

        /// <summary>
        /// Returns a valid repository mock for <see cref="User"/> entities.
        /// </summary>
        /// <param name="associatedAccount">The account that the <see cref="User"/> entities are to be associated with.</param>
        /// <returns>Valid repository mock for <see cref="User"/> entities.</returns>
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

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Meeting}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Meeting>> MockMeetingSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Meeting>, Meeting>(
                new List<Meeting> { MeetingModels.GetValidMeeting() });
        }

        /// <summary>
        /// Returns a valid repository mock for <see cref="Community"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="Community"/> entities.</returns>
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

        /// <summary>
        /// Returns a valid repository mock for <see cref="Classification"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="Classification"/> entities.</returns>
        public static Mock<GenericRepository<Classification>> MockClassificationSetup()
        {
            var classifications = new List<Classification>()
            {
                new Classification("Example Classification", 1),
                new Classification("NATO Example Classification", 2),
                new Classification("TDL CAT Example Classification", 3)
            };

            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(
                classifications);
        }

        /// <summary>
        /// Returns a valid repository mock for <see cref="ConfigurationItem"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="ConfigurationItem"/> entities.</returns>
        public static Mock<GenericRepository<ConfigurationItem>> MockConfigItemSetup()
        {
            List<ConfigurationItem> items = new List<ConfigurationItem>
            {
                new ConfigurationItem(0, "STANAG 5516", "5516", MockNationSetup().Object.Get(1), MockAccountSetup().Object.Get(1)) { Group = GroupModels.GetValidGroup() },
                new ConfigurationItem(1, "STANAG 5511", "5511", MockNationSetup().Object.Get(1), MockAccountSetup().Object.Get(1)) { Group = GroupModels.GetValidGroup() },
                new ConfigurationItem(2, "STANAG 5522", "5522", MockNationSetup().Object.Get(1), MockAccountSetup().Object.Get(1)) { Group = GroupModels.GetValidGroup() }
            };

            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ConfigurationItem>, ConfigurationItem>(items);
        }

        /// <summary>
        /// Returns a valid repository mock for <see cref="VotingPeriod"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="VotingPeriod"/> entities.</returns>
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

        /// <summary>
        /// Returns a valid repository mock for <see cref="DataLink"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="DataLink"/> entities.</returns>
        public static Mock<GenericRepository<DataLink>> MockDataLinkSetup()
        {
            var mockDataLink = new Mock<GenericRepository<DataLink>>();

            DataLink link = new DataLink("Test Data Link", null, 1);

            mockDataLink.Setup(d => d.Get(false)).Returns(new List<DataLink> { link });

            return mockDataLink;
        }

        /// <summary>
        /// Returns a valid repository mock for <see cref="DocumentOwner"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="DocumentOwner"/> entities.</returns>
        public static Mock<GenericRepository<DocumentOwner>> MockDocumentOwnerSetup()
        {
            IEnumerable<DocumentOwner> mockOwners = MockNationSetup().Object.Get();

            var mockedRepository = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<DocumentOwner>, DocumentOwner>(
                    mockOwners);

            return mockedRepository;
        }

        /// <summary>
        /// Returns a valid repository mock for <see cref="Platform"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="Platform"/> entities.</returns>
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

        /// <summary>
        /// Returns a valid repository mock for <see cref="Service"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="Service"/> entities.</returns>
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

        /// <summary>
        /// Returns a valid repository mock for <see cref="PlatformRole"/> entities.
        /// </summary>
        /// <returns>Valid repository mock for <see cref="PlatformRole"/> entities.</returns>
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

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{Agenda}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<Agenda>> MockAgendaSetup()
        {
            return RepositoryMockingHelpers.GetEmptyMockedRepository<GenericRepository<Agenda>, Agenda>();
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{AgendaAgendaItem}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<AgendaAgendaItem>> MockAgendaAgendaItemSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<AgendaAgendaItem>, AgendaAgendaItem>(
                new List<AgendaAgendaItem> { AgendaAgendaItemModels.GetValidAgendaAgendaItem() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{AgendaAction}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<AgendaAction>> MockAgendaActionSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<AgendaAction>, AgendaAction>(
                new List<AgendaAction> { AgendaActionModels.GetValidAgendaAction() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{RecordAgendaItem}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<RecordAgendaItem>> MockRecordAgendaItemSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<RecordAgendaItem>, RecordAgendaItem>(
                new List<RecordAgendaItem> { RecordAgendaItemModels.GetValidRecordAgendaItem() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{RecordAction}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<RecordAction>> MockRecordActionSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<RecordAction>, RecordAction>(
                new List<RecordAction> { RecordActionModels.GetValidRecordAction() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{RecordActionItem}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<RecordActionItem>> MockRecordActionItemSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<RecordActionItem>, RecordActionItem>(
                new List<RecordActionItem> { RecordActionItemModels.GetValidRecordActionItem() });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{NatoWorkingStructure}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<NatoWorkingStructure>> MockNatoWorkingStructureSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoWorkingStructure>, NatoWorkingStructure>(
                new List<NatoWorkingStructure>
                {
                    NatoAgencyModels.GetValidNatoAgency(),
                    NatoBodyModels.GetValidNatoBody(),
                    NationModels.GetValidNation(),
                    DocumentOwnerModels.GetValidSupportStaff(),
                    MultinationalOrganisationModels.GetValidMultinationalOrganisation()
                });
        }

        /// <summary>
        /// Creates a mock <see cref="GenericRepository{MultinationalOrganisation}"/> repository with samples.
        /// </summary>
        /// <returns><see cref="Mock"/> for the mocked repository.</returns>
        public static Mock<GenericRepository<MultinationalOrganisation>> MockMultinationalOrganisationSetup()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MultinationalOrganisation>, MultinationalOrganisation>(
                new List<MultinationalOrganisation> { MultinationalOrganisationModels.GetValidMultinationalOrganisation() });
        }
    }
}
