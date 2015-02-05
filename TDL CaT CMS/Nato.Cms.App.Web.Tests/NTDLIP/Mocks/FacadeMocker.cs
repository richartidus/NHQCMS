using Moq;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Data.NTDLIP.Repositiories;
using Nato.Cms.Data.Repositories;

namespace Nato.Cms.App.Web.Tests.NTDLIP.Mocks
{
    class FacadeMocker
    {
        public static Mock<NTDLIPFacade> MockFacade()
        {
            var mockService = new Mock<ServiceRepository>();
            var mockPlatform = new Mock<PlatformRepository>();
            var mockCategory = new Mock<CategoryRepository>();
            var mockPriority = new Mock<PriorityRepository>();
            var mockDataLink = new Mock<DataLinkRepository>();
            var mockParticipatingEntity = new Mock<ParticipatingEntityRepository>();
            var mockPlatformRole = new Mock<PlatformRoleRepository>();
            var mockPlatformVersion = new Mock<PlatformVersionRepository>();
            var mockPlatformDataPriority = new Mock<PlatformDataLinkPriorityRepository>();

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
