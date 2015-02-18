using System;
using System.Collections.Generic;
using Moq;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Data.NTDLIP.Repositiories.Interfaces;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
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

        public static Mock<IPlatformRepository> MockPlatformSetup()
        {
            List<Platform> mockPlatforms = new List<Platform>
            {
                new Platform("SSSB", 1, 1, null, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 114,1)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(114)
                },
                new Platform("ARS", 1, 1, 8, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 91,2)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(91),
                    Version = MockPlatformVersionSetup().Object.Get(8)
                },
                new Platform("MASE/CSI", 1, 1,10, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 34,3)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(34),
                    Version = MockPlatformVersionSetup().Object.Get(10)
                },
                new Platform("HERIKKS", 3, 1, null, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 37,4)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(3),
                    Role = MockRoleSetup().Object.Get(37)
                },
                new Platform("TMRC", 1, 1, 16, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 95,5)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(95),
                    Version = MockPlatformVersionSetup().Object.Get(16)
                },
                new Platform("PEACE EAGLE", 1, 1, 34, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 46,6)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(46),
                    Version = MockPlatformVersionSetup().Object.Get(34)
                }
            };

            var mockPlatform = new Mock<IPlatformRepository>();

            mockPlatform.Setup(m => m.Get(false)).Returns(mockPlatforms);
            mockPlatform.Setup(m => m.Get(1)).Returns(mockPlatforms[0]);
            mockPlatform.Setup(m => m.Get(2)).Returns(mockPlatforms[1]);
            mockPlatform.Setup(m => m.Get(3)).Returns(mockPlatforms[2]);
            mockPlatform.Setup(m => m.Get(4)).Returns(mockPlatforms[3]);
            mockPlatform.Setup(m => m.Get(5)).Returns(mockPlatforms[4]);
            mockPlatform.Setup(m => m.Get(6)).Returns(mockPlatforms[5]);

            return mockPlatform;
        }

        public static Mock<IServiceRepository> MockServiceSetup()
        {
            var services = new List<Service>
            {
                new Service("AIR FORCE",1),
                new Service("NAVY",2),
                new Service("ARMY",3)
            };

            var mockService = new Mock<IServiceRepository>();

            mockService.Setup(s => s.Get(false)).Returns(services);
            mockService.Setup(s => s.Get(1)).Returns(services[0]);
            mockService.Setup(s => s.Get(2)).Returns(services[1]);
            mockService.Setup(s => s.Get(3)).Returns(services[2]);

            return mockService;
        }

        public static Mock<IPlatformRoleRepository> MockRoleSetup()
        {
            var roles = new List<PlatformRole>
            {
                new PlatformRole("AIR DEFENCE AND CONTROL", 34),
                new PlatformRole("AIR DEFENSE EW C2", 37),
                new PlatformRole("AIRBORNE EW & C3", 46),
                new PlatformRole("C2& AIR DEFENCE", 91),
                new PlatformRole("C3", 95),
                new PlatformRole("EW / DATA FORWARDING", 114)
            };

            var mockRoleSetup = new Mock<IPlatformRoleRepository>();

            mockRoleSetup.Setup(r => r.Get(34)).Returns(roles[0]);
            mockRoleSetup.Setup(r => r.Get(37)).Returns(roles[1]);
            mockRoleSetup.Setup(r => r.Get(46)).Returns(roles[2]);
            mockRoleSetup.Setup(r => r.Get(91)).Returns(roles[3]);
            mockRoleSetup.Setup(r => r.Get(95)).Returns(roles[4]);
            mockRoleSetup.Setup(r => r.Get(114)).Returns(roles[5]);

            return mockRoleSetup;
        }

        public static Mock<IPlatformDataLinkPriorityRepository> MockPlatformDataPrioritySetup()
        {
            List<PlatformDataLinkPriority> platformDataLinks = new List<PlatformDataLinkPriority>
            {
                new PlatformDataLinkPriority(DateTime.Parse("2015-01-01 00:00:00.000"), DateTime.Parse("2029-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 1, 1, 2, 18)
                {
                    Platform = MockPlatformSetup().Object.Get(1)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2010-01-01 00:00:00.000"), DateTime.Parse("2014-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 1, 1, 1, 20)
                {
                    Platform = MockPlatformSetup().Object.Get(1)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2013-01-01 00:00:00.000"), DateTime.Parse("2029-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 2, 1, 3, 26)
                {
                    Platform = MockPlatformSetup().Object.Get(2)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2015-01-01 00:00:00.000"), DateTime.Parse("2099-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 3, 1, 3, 28)
                {
                    Platform = MockPlatformSetup().Object.Get(3)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2016-01-01 00:00:00.000"), DateTime.Parse("2099-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 4, 1, 3, 32)
                {
                    Platform = MockPlatformSetup().Object.Get(4)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2013-01-01 00:00:00.000"), DateTime.Parse("2014-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 3, 1, 2, 50)
                {
                    Platform = MockPlatformSetup().Object.Get(3)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2016-01-01 00:00:00.000"), DateTime.Parse("2099-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 5, 1, 2, 51)
                {
                    Platform = MockPlatformSetup().Object.Get(5)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2012-01-01 00:00:00.000"), DateTime.Parse("2015-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 4, 1, 2, 59)
                {
                    Platform = MockPlatformSetup().Object.Get(4)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2010-01-01 00:00:00.000"), DateTime.Parse("2012-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 3, 1, 1, 68)
                {
                    Platform = MockPlatformSetup().Object.Get(3)
                },
                new PlatformDataLinkPriority(DateTime.Parse("2010-01-01 00:00:00.000"), DateTime.Parse("2011-01-01 00:00:00.000"), DataLinkImplementationStatus.Yellow, 6, 2, 1, 129)
                {
                    Platform = MockPlatformSetup().Object.Get(6)
                }
            };

            var mockPlatformDataLink = new Mock<IPlatformDataLinkPriorityRepository>();

            mockPlatformDataLink.Setup(p => p.Get(false)).Returns(platformDataLinks);

            return mockPlatformDataLink;
        }

        public static Mock<IPlatformVersionRepository> MockPlatformVersionSetup()
        {
            List<PlatformVersion> versions=new List<PlatformVersion>
            {
                new PlatformVersion("N/A","test1",null,null,8),
                new PlatformVersion("N/A","test2",null,null,10),
                new PlatformVersion("N/A","test3",null,null,16),
                new PlatformVersion("N/A","test4",null,null,34)
            };

            var mockVersionRepository = new Mock<IPlatformVersionRepository>();

            mockVersionRepository.Setup(v => v.Get(false)).Returns(versions);
            mockVersionRepository.Setup(v => v.Get(8)).Returns(versions[0]);
            mockVersionRepository.Setup(v => v.Get(10)).Returns(versions[1]);
            mockVersionRepository.Setup(v => v.Get(16)).Returns(versions[2]);
            mockVersionRepository.Setup(v => v.Get(34)).Returns(versions[3]);

            return mockVersionRepository;
        }
    }
}
