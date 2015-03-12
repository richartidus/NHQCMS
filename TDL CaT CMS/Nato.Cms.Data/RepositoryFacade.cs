using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.Data
{
    public class RepositoryFacade
    {
        public IGroupRepository GroupRepository;
        public IConfigurationItemRepository ConfigItemRepository;
        public IMeetingRepository MeetingRepository;
        public IDocumentNumberComponentOrderingRepository DocumentNumberComponentOrderingRepository;
        public IDocumentTypeRepository DocumentTypeRepository;
        public IDocumentRepository DocumentRepository;
        public IClassificationRepository ClassificationRepository;
        public IReleasabilityRepository ReleasabilityRepository;
        public IUserRepository UserRepository;
        public IMovementHistoryRepository MovementHistoryRepository;
        public IMovementRepository MovementRepository;
        public IDocumentOwnerRepository DocumentOwnerRepository;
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
        public IReportRepository ReportRepository;
        public IAgendaRepository AgendaRepository;
        public IMeetingActionItemRepository MeetingActionItemRepository;
        public IActionItemRepository ActionItemRepository;
        public IActionItemNationsRepository ActionItemNationsRepository;

        public RepositoryFacade(
            IGroupRepository groupRepository,
            IMeetingRepository meetingRepository,
            IDocumentRepository documentRepository,
            IClassificationRepository classificationRepository,
            IDocumentNumberComponentOrderingRepository documentNumberComponentOrderingRepository,
            IConfigurationItemRepository configurationItemRepository,
            IDocumentTypeRepository documentTypeRepository,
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
            IDocumentOwnerRepository documentOwnerRepository,
            IFileBaseRepository fileBaseRepository,
            ISectionHeaderRepository sectionHeaderRepository,
            IAgendaItemRepository agendaItemRepository,
            IAgendaActionRepository agendaActionRepository,
            IAgendaReferenceRepository agendaReferenceRepository,
            IReportSectionHeaderRepository reportSectionHeaderRepository,
            IReportAgendaItemRepository reportAgendaItemRepository,
            IReportReferencesRepository reportReferencesRepository,
            IReportActionsRepository reportActionsRepository,
            IReportRepository reportRepository,
            IAgendaRepository agendaRepository,
            IMeetingActionItemRepository meetingActionItemRepository,
            IActionItemRepository actionItemRepository,
            IActionItemNationsRepository actionItemNationsRepository)
        {
            GroupRepository = groupRepository;
            MeetingRepository = meetingRepository;
            DocumentRepository = documentRepository;
            ClassificationRepository = classificationRepository;
            DocumentNumberComponentOrderingRepository = documentNumberComponentOrderingRepository;
            ConfigItemRepository = configurationItemRepository;
            DocumentTypeRepository = documentTypeRepository;
            ReleasabilityRepository = releasabilityRepository;
            UserRepository = userRepository;
            MovementHistoryRepository = movementHistoryRepository;
            MovementRepository = movementRepository;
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
            DocumentOwnerRepository = documentOwnerRepository;
            FileBaseRepository = fileBaseRepository;
            SectionHeaderRepository = sectionHeaderRepository;
            AgendaItemRepository = agendaItemRepository;
            AgendaActionRepository = agendaActionRepository;
            AgendaReferenceRepository = agendaReferenceRepository;
            ReportSectionHeaderRepository = reportSectionHeaderRepository;
            ReportAgendaItemRepository = reportAgendaItemRepository;
            ReportReferencesRepository = reportReferencesRepository;
            ReportActionsRepository = reportActionsRepository;
            ReportRepository = reportRepository;
            AgendaRepository = agendaRepository;
            MeetingActionItemRepository = meetingActionItemRepository;
            ActionItemRepository = actionItemRepository;
            ActionItemNationsRepository = actionItemNationsRepository;
        }
    }
}