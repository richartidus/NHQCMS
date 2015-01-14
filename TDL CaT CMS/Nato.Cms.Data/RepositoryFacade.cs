using Nato.Cms.Data.Repositories.RepositoryInterfaces;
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
        public IParticipatingEntityRepository ParticipatingEntityRepository = default(IParticipatingEntityRepository);
        public INatoRankTitleRepository NatoRankTitleRepository = default(INatoRankTitleRepository);
        public ICommunityRepository CommunityRepository = default(ICommunityRepository);
        public IConfigurationItemEditionRepository ConfigurationItemEditionRepository = default(IConfigurationItemEditionRepository);
        public IFileTypeRepository FileTypeRepository = default(IFileTypeRepository);
        public IMultiLinkDocumentsRepository MultiLinkDocumentsRepository = default(IMultiLinkDocumentsRepository);
        public IAccountRepository AccountRepository = default(IAccountRepository);
        public INotificationRepository NotificationRepository = default(INotificationRepository);
        public IMultiDocumentsDocumentFileLinkRepository MultiDocumentsDocumentFileLinkRepository = default(IMultiDocumentsDocumentFileLinkRepository);
        public IVotingPeriodRepository VotingRepository = default(IVotingPeriodRepository);
        public IDocumentVotingLinkRepository DocumentVotingLinkRepository = default(IDocumentVotingLinkRepository);
        public IAccountRejectionRepository AccountRejectionRepository = default(IAccountRejectionRepository);
        public IVotingHistoryRepository VotingHistoryRepository = default (IVotingHistoryRepository);
        public ISectionHeaderRepository SectionHeaderRepository = default  (ISectionHeaderRepository);
        public IAgendaItemRepository AgendaItemRepository = default (IAgendaItemRepository);
        public IAgendaActionRepository AgendaActionRepository = default(IAgendaActionRepository);

        public RepositoryFacade(
            IGroupRepository grpRepo,
            IMeetingRepository meetRepo,
            IDocumentFileRepository docFileRepository,
            IClassificationRepository classificationRepository,
            IDocumentNumberComponentOrderingRepository dncoRepo,
            IConfigurationItemRepository configRepo,
            IDocumentTypeRepository docTypeRepository,
            IReleasabilityRepository releasabilityRepository,
            IUserRepository userRepository,
            IChangeProposalRepository changeProposalRepository,
            IMovementHistoryRepository movementHistoryRepository,
            IMovementRepository movementRepository,
            IRevisionHistoryRepository revisionHistoryRepository,
            ICommentSheetRepository commentSheetRepository, 
            INatoRankTitleRepository natoRankTitleRepository,
            ICommunityRepository communityRepository,
            IConfigurationItemEditionRepository configurationItemEditionRepository,
            IMultiLinkDocumentsRepository multiLinkDocumentsRepository,
            IFileTypeRepository fileTypeRepository,
            IMultiDocumentsDocumentFileLinkRepository multiDocumentsDocumentFileLinkRepository,
            IAccountRepository accountRepository,
            INotificationRepository notificationRepository,
            IVotingPeriodRepository votingRepository,
            IDocumentVotingLinkRepository docVotingLinkRepository,
            IAccountRejectionRepository accountRejectionRepository,
            IVotingHistoryRepository votingHistoryRepository,
            IParticipatingEntityRepository participatingEntityRepository,
            ISectionHeaderRepository sectionHeaderRepository,
            IAgendaItemRepository agendaItemRepository,
            IAgendaActionRepository agendaActionRepository)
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
            ParticipatingEntityRepository = participatingEntityRepository;
            NatoRankTitleRepository = natoRankTitleRepository;
            CommunityRepository = communityRepository;
            ConfigurationItemEditionRepository = configurationItemEditionRepository;
            FileTypeRepository = fileTypeRepository;
            MultiLinkDocumentsRepository = multiLinkDocumentsRepository;
            AccountRepository = accountRepository;
            NotificationRepository = notificationRepository;
            MultiDocumentsDocumentFileLinkRepository = multiDocumentsDocumentFileLinkRepository;
            VotingRepository = votingRepository;
            DocumentVotingLinkRepository = docVotingLinkRepository;
            AccountRejectionRepository = accountRejectionRepository;
            VotingHistoryRepository = votingHistoryRepository;
            SectionHeaderRepository = sectionHeaderRepository;
            AgendaItemRepository = agendaItemRepository;
            AgendaActionRepository = agendaActionRepository;
        }
    }
}
