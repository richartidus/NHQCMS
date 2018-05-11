using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.NTDLIP.Controllers;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NTDLIP;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    [TestClass]
    public class MainViewControllerTests
    {
        [TestMethod]
        public void IndexExists()
        {
            var facade = MockPermissionObjectsHelper.GetMockUnitOfWork();
            var controller = new PlatformController(
                MockObject.Get<ILogger>(),
                facade.Object,
                MockObject.Get<IPlatformService>(),
                MockObject.Get<IServiceService>(),
                MockObject.Get<IPlatformRoleService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var result = controller.Index(new SearchBarViewModel() { Submit = "Search" });

            Assert.IsInstanceOfType(result, typeof(ActionResult));
        }

        [TestMethod]
        public void SearchModelPopulates()
        {
            var unitOfWorkMock = MockPermissionObjectsHelper.GetMockUnitOfWork();
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockDataLinkSetup().Object);

            var controller = new PlatformController(
                MockObject.Get<ILogger>(),
                unitOfWorkMock.Object,
                MockObject.Get<IPlatformService>(),
                MockObject.Get<IServiceService>(),
                MockObject.Get<IPlatformRoleService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var result = controller.Index(new SearchBarViewModel() { Submit = "Search" }) as ViewResult;

            Assert.IsNotNull(result);

            var model = result.Model as MainViewModel;

            Assert.IsNotNull(model);

            var nations = model.SearchModel.Nations;

            Assert.AreEqual(2, nations.Count());

            var datalinks = model.SearchModel.DataLinks;

            Assert.AreEqual(1, datalinks.Count());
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
                DataLinkServiceTo = null,
                Submit = "Search"
            };

            var controller = new PlatformController(
                MockObject.Get<ILogger>(),
                facade.Object,
                MockObject.Get<IPlatformService>(),
                MockObject.Get<IServiceService>(),
                MockObject.Get<IPlatformRoleService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var results = controller.Index(searchModel) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(0, model.TableModels.Count);
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromTextSearchFilter()
        {
            var unitOfWork = MockPermissionObjectsHelper.GetMockUnitOfWork();
            unitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            unitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockPlatformSetup().Object);
            unitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockServiceSetup().Object);
            unitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockRoleSetup().Object);

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = null,
                NationId = null,
                SearchText = null,
                SourceReleaseFrom = null,
                DataLinkServiceFrom = null,
                SourceReleaseTo = null,
                DataLinkServiceTo = null,
                Submit = "Search"
            };

            var platformService = new Mock<PlatformService>(unitOfWork.Object);
            platformService.CallBase = true;
            var mockPlatformService = platformService.As<IPlatformService>();

            var controller = new PlatformController(
                MockObject.Get<ILogger>(),
                unitOfWork.Object,
                mockPlatformService.Object,
                MockObject.Get<IServiceService>(),
                MockObject.Get<IPlatformRoleService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var results = controller.Index(searchModel) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(6, model.TableModels.Count);
        }
    }
}
