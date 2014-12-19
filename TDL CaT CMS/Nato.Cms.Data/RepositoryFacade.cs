using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data
{
    public class RepositoryFacade
    {
        public IGroupRepository GroupRepository = default(IGroupRepository);
        public IConfigurationItemRepository ConfigItemRepository = default(IConfigurationItemRepository);
        public IMeetingRepository MeetingRepository = default(IMeetingRepository);
        public IDocumentNumberComponentOrderingRepository DncoRepository = default(IDocumentNumberComponentOrderingRepository);
        public IDocumentTypeRepository DocTypeRepository = default(IDocumentTypeRepository);
        public IDocumentFileRepository DocFileRepository = default(IDocumentFileRepository);
        public IClassificationRepository ClassificationRepository = default(IClassificationRepository);
        public IReleasabilityRepository ReleasabilityRepository = default(IReleasabilityRepository);
        public IUserRepository UserRepository = default(IUserRepository);
        public IChangeProposalRepository ChangeProposalRepository = default(IChangeProposalRepository);
        public IMovementHistoryRepository MovementHistoryRepository = default(IMovementHistoryRepository);
        public IMovementRepository MovementRepository = default(IMovementRepository);
        public IRevisionHistoryRepository RevisionHistoryRepository = default(IRevisionHistoryRepository);
        public ICommentSheetRepository CommentSheetRepository = default(ICommentSheetRepository);
        public INationRepository NationRepository = default(INationRepository);
        public INatoRankTitleRepository NatoRankTitleRepository = default(INatoRankTitleRepository);
        public ICommunityRepository CommunityRepository = default(ICommunityRepository);
        public IConfigurationItemEditionRepository ConfigurationItemEditionRepository = default(IConfigurationItemEditionRepository);
        public IFileTypeRepository FileTypeRepository = default(IFileTypeRepository);
        public IMultiLinkDocumentsRepository MultiLinkDocumentsRepository = default(IMultiLinkDocumentsRepository);
        public IAccountRepository AccountRepository = default(IAccountRepository);
        public INotificationRepository NotificationRepository = default(INotificationRepository);
        public IMultiDocumentsDocumentFileLinkRepository MultiDocumentsDocumentFileLinkRepository = default(IMultiDocumentsDocumentFileLinkRepository);
        public IAgendaRepository AgendaRepository = default(IAgendaRepository);
        public IAccountRejectionRepository AccountRejectionRepository = default(IAccountRejectionRepository);
        public ISectionHeaderRepository SectionHeaderRepository = default(ISectionHeaderRepository);
        public IAgendaItemRepository AgendaItemRepository = default(IAgendaItemRepository);

        public RepositoryFacade(IGroupRepository grpRepo, IMeetingRepository meetRepo, IDocumentFileRepository docFileRepository,
            IClassificationRepository classificationRepository, IDocumentNumberComponentOrderingRepository dncoRepo, IConfigurationItemRepository configRepo,
            IDocumentTypeRepository docTypeRepository, IReleasabilityRepository releasabilityRepository, IUserRepository userRepository,
            IChangeProposalRepository changeProposalRepository, IMovementHistoryRepository movementHistoryRepository, IMovementRepository movementRepository,
            IRevisionHistoryRepository revisionHistoryRepository, ICommentSheetRepository commentSheetRepository, INationRepository nationRepository,
            INatoRankTitleRepository natoRankTitleRepository, ICommunityRepository communityRepository,
            IServiceRepository serviceRepository, INatoRankTitleRepository natoRankTitleRepository, ICommunityRepository communityRepository,
            IConfigurationItemEditionRepository configurationItemEditionRepository, IMultiLinkDocumentsRepository multiLinkDocumentsRepository,
            IFileTypeRepository fileTypeRepository, IMultiDocumentsDocumentFileLinkRepository multiDocumentsDocumentFileLinkRepository,
            IAccountRepository accountRepository, INotificationRepository notificationRepository, ISectionHeaderRepository sectionHeaderRepository,
            IAccountRepository accountRepository, INotificationRepository notificationRepository, IAccountRejectionRepository accountRejectionRepository)
            IAgendaRepository agendaRepository, IAgendaItemRepository agendaItemRepository)
        {
            ConfigItemRepository = configRepo;
            MeetingRepository = meetRepo;
            DncoRepository = dncoRepo;
            GroupRepository = grpRepo;
            DocTypeRepository = docTypeRepository;
            DocFileRepository = docFileRepository;
            ClassificationRepository = classificationRepository;
            ReleasabilityRepository = releasabilityRepository;
            UserRepository = userRepository;
            ChangeProposalRepository = changeProposalRepository;
            MovementHistoryRepository = movementHistoryRepository;
            MovementRepository = movementRepository;
            RevisionHistoryRepository = revisionHistoryRepository;
            CommentSheetRepository = commentSheetRepository;
            NationRepository = nationRepository;
            NatoRankTitleRepository = natoRankTitleRepository;
            ServiceRepository = serviceRepository;
            CommunityRepository = communityRepository;
            ConfigurationItemEditionRepository = configurationItemEditionRepository;
            FileTypeRepository = fileTypeRepository;
            MultiLinkDocumentsRepository = multiLinkDocumentsRepository;
            AccountRepository = accountRepository;
            NotificationRepository = notificationRepository;
            MultiDocumentsDocumentFileLinkRepository = multiDocumentsDocumentFileLinkRepository;
            SectionHeaderRepository = sectionHeaderRepository;
            AccountRejectionRepository = accountRejectionRepository;
            AgendaItemRepository = agendaItemRepository;
            AgendaRepository = agendaRepository;
        }
    }
}
