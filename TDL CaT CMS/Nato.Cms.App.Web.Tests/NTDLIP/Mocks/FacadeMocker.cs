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
        public static Mock<NtdlipFacade> MockFacade()
        {
            var mockService = new Mock<IServiceRepository>();
            var mockPlatform = new Mock<IPlatformRepository>();
            var mockCategory = new Mock<ICategoryRepository>();
            var mockPriority = new Mock<IDataLinkImplementationPriorityRepository>();
            var mockDataLink = new Mock<IDataLinkRepository>();
            var mockParticipatingEntity = new Mock<IParticipatingEntityRepository>();
            var mockPlatformRole = new Mock<IPlatformRoleRepository>();
            var mockPlatformDataPriority = new Mock<IPlatformDataLinkPriorityRepository>();

            return new Mock<NtdlipFacade>(mockService.Object,
                mockPlatform.Object,
                mockPlatformRole.Object,
                mockPriority.Object,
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
                new Platform("SSSB", 1, 1,DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 114,1)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(114)
                },
                new Platform("ARS", 1, 1, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 91,2)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(91),
                },
                new Platform("MASE/CSI", 1, 1,DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 34,3)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(34),

                },
                new Platform("HERIKKS", 3, 1, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 37,4)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(3),
                    Role = MockRoleSetup().Object.Get(37)
                },
                new Platform("TMRC", 1, 1, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 95,5)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(95),

                },
                new Platform("PEACE EAGLE", 1, 1, DateTime.Parse("2099-01-01 00:00:00.000"), DateTime.Parse("2012-11-07 00:00:00.000"), 1,
                    DateTime.Parse("2010-11-01 00:00:00.000"), 46,6)
                {
                    Nation = RepositoryFacadeMocker.MockNationSetup().Object.Get<Nation>(1),
                    Service = MockServiceSetup().Object.Get(1),
                    Role = MockRoleSetup().Object.Get(46),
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

            var priorityOne = new DataLinkImplementationPriority("Primary", 1);
            var priorityTwo = new DataLinkImplementationPriority("Secondary", 2);
            var priorityThree = new DataLinkImplementationPriority("Tertiary", 3);
            
            
            
            
            List<DataLinkImplementationDetail> platformDataLinks = new List<DataLinkImplementationDetail>
            {
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(1),MockDataLinkSetup().Object.Get(1), priorityTwo, 18)
                {
                    StartDate =DateTime.Parse("2015-01-01 00:00:00.000") ,
                    EndDate=DateTime.Parse("2029-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,

                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(1),MockDataLinkSetup().Object.Get(1), priorityOne, 20)
                {                
                    StartDate=DateTime.Parse("2010-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2014-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,

                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(2),MockDataLinkSetup().Object.Get(1), priorityThree, 26)
                {
                    StartDate=DateTime.Parse("2013-01-01 00:00:00.000"),
                    EndDate =DateTime.Parse("2029-01-01 00:00:00.000") ,
                    Status =DataLinkImplementationStatus.Yellow ,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(3), MockDataLinkSetup().Object.Get(1), priorityThree, 28)
                {                    
                    StartDate=DateTime.Parse("2015-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2099-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(4), MockDataLinkSetup().Object.Get(1), priorityThree, 32)
                {
                    StartDate=DateTime.Parse("2016-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2099-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(3), MockDataLinkSetup().Object.Get(1), priorityTwo, 50)
                {                
                    StartDate=DateTime.Parse("2013-01-01 00:00:00.000"),
                    EndDate =DateTime.Parse("2014-01-01 00:00:00.000") ,
                    Status =  DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(5), MockDataLinkSetup().Object.Get(1), priorityTwo, 51)
                {                 
                    StartDate=DateTime.Parse("2016-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2099-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(4), MockDataLinkSetup().Object.Get(1), priorityTwo, 59)
                {                    
                    StartDate=DateTime.Parse("2012-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2015-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(3), MockDataLinkSetup().Object.Get(1), priorityOne, 68)
                {  
                    StartDate=DateTime.Parse("2010-01-01 00:00:00.000"),
                    EndDate = DateTime.Parse("2012-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                },
                new DataLinkImplementationDetail(MockPlatformSetup().Object.Get(6),MockDataLinkSetup().Object.Get(1), priorityOne, 129)
                {
                    StartDate=DateTime.Parse("2010-01-01 00:00:00.000"),
                    EndDate =  DateTime.Parse("2011-01-01 00:00:00.000"),
                    Status = DataLinkImplementationStatus.Yellow,
                }
            };

            var mockPlatformDataLink = new Mock<IPlatformDataLinkPriorityRepository>();

            mockPlatformDataLink.Setup(p => p.Get(false)).Returns(platformDataLinks);

            return mockPlatformDataLink;
        }

        
    }
}
