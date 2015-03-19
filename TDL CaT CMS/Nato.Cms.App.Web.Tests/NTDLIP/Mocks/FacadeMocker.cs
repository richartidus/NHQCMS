using System;
using System.Collections.Generic;
using Moq;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.App.Web.Tests.NTDLIP.Mocks
{
    class FacadeMocker
    {
        public static Mock<GenericRepository<DataLink>> MockDataLinkSetup()
        {
            var mockDataLink = new Mock<GenericRepository<DataLink>>();

            DataLink link = new DataLink("test",null,1);

            mockDataLink.Setup(d => d.Get(false)).Returns(new List<DataLink>{link});

            return mockDataLink;
        }

        public static Mock<GenericRepository<Platform>> MockPlatformSetup()
        {
            List<Platform> mockPlatforms = new List<Platform>
            {
                new Platform("SSSB",RepositoryFacadeMocker.MockNationSetup().Object.Get(1),MockServiceSetup().Object.Get(1),1)
                {
                    Role = MockRoleSetup().Object.Get(114)
                },
                new Platform("ARS", RepositoryFacadeMocker.MockNationSetup().Object.Get(1),MockServiceSetup().Object.Get(1),2)
                {
                    Role = MockRoleSetup().Object.Get(91),
                },
                new Platform("MASE/CSI", RepositoryFacadeMocker.MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1),3)
                {
                    Role = MockRoleSetup().Object.Get(34),
                },
                new Platform("HERIKKS", RepositoryFacadeMocker.MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(3),4)
                {
                    Role = MockRoleSetup().Object.Get(37)
                },
                new Platform("TMRC", RepositoryFacadeMocker.MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1),5)
                {
                    Role = MockRoleSetup().Object.Get(95),
                },
                new Platform("PEACE EAGLE", RepositoryFacadeMocker.MockNationSetup().Object.Get(1), MockServiceSetup().Object.Get(1),6)
                {
                    Role = MockRoleSetup().Object.Get(46),
                }
            };

            var mockPlatform = new Mock<GenericRepository<Platform>>();

            mockPlatform.Setup(m => m.Get(false)).Returns(mockPlatforms);
            mockPlatform.Setup(m => m.Get(1)).Returns(mockPlatforms[0]);
            mockPlatform.Setup(m => m.Get(2)).Returns(mockPlatforms[1]);
            mockPlatform.Setup(m => m.Get(3)).Returns(mockPlatforms[2]);
            mockPlatform.Setup(m => m.Get(4)).Returns(mockPlatforms[3]);
            mockPlatform.Setup(m => m.Get(5)).Returns(mockPlatforms[4]);
            mockPlatform.Setup(m => m.Get(6)).Returns(mockPlatforms[5]);

            return mockPlatform;
        }

        public static Mock<GenericRepository<Service>> MockServiceSetup()
        {
            var services = new List<Service>
            {
                new Service("AIR FORCE",1),
                new Service("NAVY",2),
                new Service("ARMY",3)
            };

            var mockService = new Mock<GenericRepository<Service>>();

            mockService.Setup(s => s.Get(false)).Returns(services);
            mockService.Setup(s => s.Get(1)).Returns(services[0]);
            mockService.Setup(s => s.Get(2)).Returns(services[1]);
            mockService.Setup(s => s.Get(3)).Returns(services[2]);

            return mockService;
        }

        public static Mock<GenericRepository<PlatformRole>> MockRoleSetup()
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

            var mockRoleSetup = new Mock<GenericRepository<PlatformRole>>();

            mockRoleSetup.Setup(r => r.Get(34)).Returns(roles[0]);
            mockRoleSetup.Setup(r => r.Get(37)).Returns(roles[1]);
            mockRoleSetup.Setup(r => r.Get(46)).Returns(roles[2]);
            mockRoleSetup.Setup(r => r.Get(91)).Returns(roles[3]);
            mockRoleSetup.Setup(r => r.Get(95)).Returns(roles[4]);
            mockRoleSetup.Setup(r => r.Get(114)).Returns(roles[5]);

            return mockRoleSetup;
        }

      
    
        public static IEnumerable<DataLinkImplementationDetail> MockPlatformDataPrioritySetup()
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



            return platformDataLinks;
        }

        
    }
}
