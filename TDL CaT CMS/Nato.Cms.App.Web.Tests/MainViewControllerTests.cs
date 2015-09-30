using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Controllers;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class MainViewControllerTests
    {
        [TestMethod]
        public void IndexExists()
        {
            var facade = MockPermissionObjectsHelper.GetMockUnitOfWork();
            var controller = new PlatformController(MockObject.Get<ILogger>(), facade.Object, MockPermissionObjectsHelper.GetMockMembershipService().Object, MockObject.Get<IProfileService>());
            var result = controller.Index(new SearchBarViewModel(), 3);

            Assert.IsInstanceOfType(result,typeof(ActionResult));
        }

        [TestMethod]
        public void SearchModelPopulates()
        {
            var unitOfWorkMock = MockPermissionObjectsHelper.GetMockUnitOfWork();
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockDataLinkSetup().Object);

            var controller = new PlatformController(MockObject.Get<ILogger>(), unitOfWorkMock.Object, MockPermissionObjectsHelper.GetMockMembershipService().Object, MockObject.Get<IProfileService>());

            var result = controller.Index(new SearchBarViewModel(), 3) as ViewResult;

            Assert.IsNotNull(result);

            var model = result.Model as MainViewModel;

            Assert.IsNotNull(model);

            var nations = model.SearchModel.Nations;

            Assert.AreEqual(1,nations.Count());

            var datalinks = model.SearchModel.DataLinks;

            Assert.AreEqual(1,datalinks.Count());
        }

        
        [TestMethod]
        public void SearchReturnsCorrectValuesFromReleaseToFilter()
        {
            var facade = MockPermissionObjectsHelper.GetMockUnitOfWork();
            facade.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            facade.RegisterMockRepository(UnitOfWorkMocker.MockPlatformSetup().Object);
            facade.RegisterMockRepository(UnitOfWorkMocker.MockServiceSetup().Object);
            facade.RegisterMockRepository(UnitOfWorkMocker.MockRoleSetup().Object);
            

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = null,
                NationId = null,
                SearchText = null,
                SourceReleaseFrom = null,
                DataLinkServiceFrom = null,
                SourceReleaseTo = DateTime.Parse("2009/01/01"),
                DataLinkServiceTo = null
            };

            var controller = new PlatformController(MockObject.Get<ILogger>(), facade.Object, MockPermissionObjectsHelper.GetMockMembershipService().Object, MockObject.Get<IProfileService>());

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(0, model.TableModels.Count);
        }
        /*
        [TestMethod]
        public void SearchReturnsCorrectValuesFromReleaseFromFilter()
        {
            var facade = FacadeMocker.MockFacade().Object;
            facade.ParticipatingEntityRepository = RepositoryFacadeMocker.MockNationSetup().Object;
            facade.PlatformRepository = FacadeMocker.MockPlatformSetup().Object;
            facade.ServiceRepository = FacadeMocker.MockServiceSetup().Object;
            facade.PlatformRoleRepository = FacadeMocker.MockRoleSetup().Object;
            facade.PlatformDataLinkPriorityRepository = FacadeMocker.MockPlatformDataPrioritySetup().Object;

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = null,
                NationId = null,
                SearchText = null,
                SourceReleaseFrom = DateTime.Parse("2010/01/01"),
                DataLinkServiceFrom = null,
                SourceReleaseTo = null,
                DataLinkServiceTo = null
            };

            var controller = new PlatformController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(6, model.TableModels.Count);
        }
        */
        [TestMethod]
        public void SearchReturnsCorrectValuesFromTextSearchFilter()
        {
            var facade = MockPermissionObjectsHelper.GetMockUnitOfWork();
            facade.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            facade.RegisterMockRepository(UnitOfWorkMocker.MockPlatformSetup().Object);
            facade.RegisterMockRepository(UnitOfWorkMocker.MockServiceSetup().Object);
            facade.RegisterMockRepository(UnitOfWorkMocker.MockRoleSetup().Object);
        

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = null,
                NationId = null,
                SearchText = null,
                SourceReleaseFrom = null,
                DataLinkServiceFrom = null,
                SourceReleaseTo = null,
                DataLinkServiceTo = null
            };

            var controller = new PlatformController(MockObject.Get<ILogger>(), facade.Object, MockPermissionObjectsHelper.GetMockMembershipService().Object, MockObject.Get<IProfileService>());

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(6, model.TableModels.Count);
        }
    }
}
