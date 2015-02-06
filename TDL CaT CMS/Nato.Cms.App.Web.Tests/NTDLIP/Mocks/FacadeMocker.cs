using Moq;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.App.Web.Tests.NTDLIP.Mocks
{
    class FacadeMocker
    {
        public static Mock<NTDLIPFacade> MockFacade()
        {
            var mockService = new Mock<IServiceRepository>();
            var mockPlatform = new Mock<IPlatformRepository>();
            var mockCategory = new Mock<ICategoryRepository>();
            var mockPriority = new Mock<IPriorityRepository>();
            var mockDataLink = new Mock<IDataLinkRepository>();
            var mockParticipatingEntity = new Mock<IParticipatingEntityRepository>();
            var mockPlatformRole = new Mock<IPlatformRoleRepository>();
            var mockPlatformVersion = new Mock<IPlatformVersionRepository>();
            var mockPlatformDataPriority = new Mock<IPlatformDataLinkPriorityRepository>();

            return new Mock<NTDLIPFacade>(mockService.Object,
                mockPlatform.Object,
                mockPlatformRole.Object,
                mockPriority.Object,
                mockPlatformVersion.Object,
                mockCategory.Object,
                mockDataLink.Object,
                mockPlatformDataPriority.Object,
                mockParticipatingEntity.Object);
        }
    }
}
