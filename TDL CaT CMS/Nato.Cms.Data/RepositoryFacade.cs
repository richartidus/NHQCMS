using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.Data
{
    public class RepositoryFacade
    {
        public IGroupRepository GroupRepository;
        public IConfigurationItemRepository ConfigItemRepository;
        public IMeetingRepository MeetingRepository;
        public IDocumentNumberComponentOrderingRepository DncoRepository;
        public IDocumentTypeRepository DocTypeRepository;
        public IDocumentRepository DocumentRepository;
        public IClassificationRepository ClassificationRepository;
        public IReleasabilityRepository ReleasabilityRepository;
        public IUserRepository UserRepository;
        public IMovementHistoryRepository MovementHistoryRepository;
        public IMovementRepository MovementRepository;
        public IParticipatingEntityRepository ParticipatingEntityRepository;
        public INatoRankTitleRepository NatoRankTitleRepository;
        public ICommunityRepository CommunityRepository;
        public IConfigurationItemEditionRepository ConfigurationItemEditionRepository;
        public IFileTypeRepository FileTypeRepository;
        public IAccountRepository AccountRepository;
        public INotificationRepository NotificationRepository;
        public IVotingPeriodRepository VotingRepository;
        public IDocumentVotingLinkRepository DocumentVotingLinkRepository;
        public IAccountRejectionRepository AccountRejectionRepository;
        public IVotingHistoryRepository VotingHistoryRepository;
        public IAgendaItemRepository AgendaItemRepository;
        public ISectionHeaderRepository SectionHeaderRepository;
        public IFileBaseRepository FileBaseRepository;
        public IAgendaActionRepository AgendaActionRepository = default(IAgendaActionRepository);
        public IReportSectionHeaderRepository ReportSectionHeaderRepository;
        public IAgendaReferenceRepository AgendaReferenceRepository;
        public IReportAgendaItemRepository ReportAgendaItemRepository;
        public IReportReferencesRepository ReportReferencesRepository;
        public IReportActionsRepository ReportActionsRepository;

        public RepositoryFacade(
            IGroupRepository grpRepo,
            IMeetingRepository meetRepo,
            IDocumentRepository documentRepository,
            IClassificationRepository classificationRepository,
            IDocumentNumberComponentOrderingRepository dncoRepo,
            IConfigurationItemRepository configRepo,
            IDocumentTypeRepository docTypeRepository,
            IReleasabilityRepository releasabilityRepository,
            IUserRepository userRepository,
            IMovementHistoryRepository movementHistoryRepository,
            IMovementRepository movementRepository,
            INatoRankTitleRepository natoRankTitleRepository,
            ICommunityRepository communityRepository,
            IConfigurationItemEditionRepository configurationItemEditionRepository,
            IFileTypeRepository fileTypeRepository,
            IAccountRepository accountRepository,
            INotificationRepository notificationRepository,
            IVotingPeriodRepository votingRepository,
            IDocumentVotingLinkRepository docVotingLinkRepository,
            IAccountRejectionRepository accountRejectionRepository,
            IVotingHistoryRepository votingHistoryRepository,
            IParticipatingEntityRepository participatingEntityRepository,
            IFileBaseRepository fileBaseRepository,
            ISectionHeaderRepository sectionHeaderRepository,
            IAgendaItemRepository agendaItemRepository,
            IAgendaActionRepository agendaActionRepository,
            IAgendaReferenceRepository agendaReferenceRepository,
            IReportSectionHeaderRepository reportSectionHeaderRepository,
            IReportAgendaItemRepository reportAgendaItemRepository,
            IReportReferencesRepository reportReferencesRepository,
            IReportActionsRepository reportActionsRepository)
        {
            ConfigItemRepository = configRepo;
            MeetingRepository = meetRepo;
            DncoRepository = dncoRepo;
            GroupRepository = grpRepo;
            MeetingRepository = meetRepo;
            DocTypeRepository = docTypeRepository;
            DocumentRepository = documentRepository;
            ClassificationRepository = classificationRepository;
            DncoRepository = dncoRepo;
            ConfigItemRepository = configRepo;
            DocTypeRepository = docTypeRepository;
            ReleasabilityRepository = releasabilityRepository;
            UserRepository = userRepository;
            MovementHistoryRepository = movementHistoryRepository;
            MovementRepository = movementRepository;
            ParticipatingEntityRepository = participatingEntityRepository;
            NatoRankTitleRepository = natoRankTitleRepository;
            CommunityRepository = communityRepository;
            ConfigurationItemEditionRepository = configurationItemEditionRepository;
            FileTypeRepository = fileTypeRepository;
            AccountRepository = accountRepository;
            NotificationRepository = notificationRepository;
            VotingRepository = votingRepository;
            DocumentVotingLinkRepository = docVotingLinkRepository;
            AccountRejectionRepository = accountRejectionRepository;
            VotingHistoryRepository = votingHistoryRepository;
            ParticipatingEntityRepository = participatingEntityRepository;
            FileBaseRepository = fileBaseRepository;
            SectionHeaderRepository = sectionHeaderRepository;
            AgendaItemRepository = agendaItemRepository;
            AgendaActionRepository = agendaActionRepository;
            ReportSectionHeaderRepository = reportSectionHeaderRepository;
            ReportAgendaItemRepository = reportAgendaItemRepository;
            AgendaReferenceRepository = agendaReferenceRepository;
            ReportReferencesRepository = reportReferencesRepository;
            ReportActionsRepository = reportActionsRepository;
        }
    }
}