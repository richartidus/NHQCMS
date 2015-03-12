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
        public IAgendaReferenceRepository AgendaReferenceRepository;
        public IHomeGroupModelRepository HomeGroupRepository;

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
            IDocumentOwnerRepository documentOwnerRepository,
            IFileBaseRepository fileBaseRepository,
            ISectionHeaderRepository sectionHeaderRepository,
            IAgendaItemRepository agendaItemRepository,
            IAgendaActionRepository agendaActionRepository,
            IAgendaReferenceRepository agendaReferenceRepository,
            IHomeGroupModelRepository homeGroupModelRepository)
        {
            GroupRepository = grpRepo;
            MeetingRepository = meetRepo;
            DocumentRepository = documentRepository;
            ClassificationRepository = classificationRepository;
            DncoRepository = dncoRepo;
            ConfigItemRepository = configRepo;
            DocTypeRepository = docTypeRepository;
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
            HomeGroupRepository = homeGroupModelRepository;
        }
    }
}