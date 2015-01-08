using Moq;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;

namespace Nato.Cms.App.Web.Tests
{
    class RepositoryFacadeMocker
    {
        /// <summary>
        /// You must ensure that the returned objects params are in the correct order as per the <see cref="RepositoryFacade"/> constructor.
        /// i.e. they should match up.
        /// </summary>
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
            var mockParticipatingEntity = new Mock<IParticipatingEntityRepository>();
            var mockNato = new Mock<INatoRankTitleRepository>();
            var mockCommunity = new Mock<ICommunityRepository>();
            var mockConfigItemEdition = new Mock<IConfigurationItemEditionRepository>();
            var mockFileTypeRepository = new Mock<IFileTypeRepository>();
            var mockMultiLinkDocs = new Mock<IMultiLinkDocumentsRepository>();
            var mockMultiDocDocFileLink = new Mock<IMultiDocumentsDocumentFileLinkRepository>();
            var mockAccount = new Mock<IAccountRepository>();
            var mockNotification = new Mock<INotificationRepository>();
            var mockSectionHeader = new Mock<ISectionHeaderRepository>();
            var mockAccountRejection = new Mock<IAccountRejectionRepository>();
            var mockAgendaItems = new Mock<IAgendaItemRepository>();
            
            
            return new Mock<RepositoryFacade>(mockGroup.Object,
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
                mockParticipatingEntity.Object,
                mockNato.Object, 
                mockCommunity.Object,
                mockConfigItemEdition.Object,
                mockMultiLinkDocs.Object,
                mockFileTypeRepository.Object,
                mockMultiDocDocFileLink.Object,            
                mockAccount.Object, 
                mockNotification.Object,
                mockSectionHeader.Object,
                mockAccountRejection.Object,
                mockAgendaItems.Object);
        }
    }
}

