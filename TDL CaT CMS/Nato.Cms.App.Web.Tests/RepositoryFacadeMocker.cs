using Moq;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.App.Web.Tests
{
    class RepositoryFacadeMocker
    {
        public static Mock<RepositoryFacade> MockFacade()
        {
            var mockClassification = new Mock<IClassificationRepository>() { DefaultValue = DefaultValue.Mock };
            var mockGroup = new Mock<IGroupRepository>();
            var mockMeeting = new Mock<IMeetingRepository>();
            var mockDocFile = new Mock<IDocumentFileRepository>();
            var mockDnco = new Mock<IDocumentNumberComponentOrderingRepository>();
            var mockConfig = new Mock<IConfigurationItemRepository>();
            var mockDocType = new Mock<IDocumentTypeRepository>();
            var mockRelease = new Mock<IReleasabilityRepository>();
            var mockUser = new Mock<IUserRepository>();
            var mockChangeProp = new Mock<IChangeProposalRepository>();
            var mockMovementHist = new Mock<IMovementHistoryRepository>();
            var mockMovement = new Mock<IMovementRepository>();
            var mockRevisionHist = new Mock<IRevisionHistoryRepository>();
            var mockComment = new Mock<ICommentSheetRepository>();
            var mockNation = new Mock<INationRepository>();
            var mockNato = new Mock<INatoRankTitleRepository>();
            var mockCommunity = new Mock<ICommunityRepository>();
            var mockConfigItemEdition = new Mock<IConfigurationItemEditionRepository>();
            var mockFileTypeRepository = new Mock<IFileTypeRepository>();
            var mockMultiLinkDocs = new Mock<IMultiLinkDocumentsRepository>();
            var mockMultiDocDocFileLink = new Mock<IMultiDocumentsDocumentFileLinkRepository>();
            var mockAccount = new Mock<IAccountRepository>();
            var mockNotification = new Mock<INotificationRepository>();
            var mockVotingPeriod = new Mock<IVotingPeriodRepository>();
            var mockDocVotingLink = new Mock<IDocumentVotingLinkRepository>();
            var mockAccountRejection = new Mock<IAccountRejectionRepository>();
            var mockVotingHistory = new Mock<IVotingHistoryRepository>();

            return new Mock<RepositoryFacade>(
                mockGroup.Object,
                mockMeeting.Object,
                mockDocFile.Object,
                mockClassification.Object,
                mockDnco.Object,
                mockConfig.Object,
                mockDocType.Object,
                mockRelease.Object,
                mockUser.Object,
                mockChangeProp.Object,
                mockMovementHist.Object,
                mockMovement.Object,
                mockRevisionHist.Object,
                mockComment.Object,
                mockNation.Object,
                mockNato.Object,               
                mockCommunity.Object,
                mockConfigItemEdition.Object,
                mockMultiLinkDocs.Object,
                mockFileTypeRepository.Object,
                mockMultiDocDocFileLink.Object,
                mockAccount.Object,
                mockNotification.Object,
                mockVotingPeriod.Object,
                mockDocVotingLink.Object,
                mockAccountRejection.Object,
                mockVotingHistory.Object);
        }
    }
}
