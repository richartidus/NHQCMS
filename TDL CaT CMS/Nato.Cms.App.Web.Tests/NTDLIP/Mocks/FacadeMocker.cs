using System.Collections.Generic;
using Moq;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain.NTDLIP;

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

        public static Mock<IDataLinkRepository> MockDataLinkSetup()
        {
            var mockDataLink = new Mock<IDataLinkRepository>();

            DataLink link = new DataLink("test",null,1);

            mockDataLink.Setup(d => d.Get(false)).Returns(new List<DataLink>{link});

            return mockDataLink;
        }
    }
}
