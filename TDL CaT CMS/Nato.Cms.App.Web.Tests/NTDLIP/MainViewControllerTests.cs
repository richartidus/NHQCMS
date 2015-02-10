using System;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Controllers;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.App.Web.Tests.NTDLIP.Mocks;

namespace Nato.Cms.App.Web.Tests.NTDLIP
{
    [TestClass]
    public class MainViewControllerTests
    {
        [TestMethod]
        public void IndexExists()
        {
            var facade = FacadeMocker.MockFacade();
            var controller = new MainViewController(facade.Object);
            var result = controller.Index(3);

            Assert.IsInstanceOfType(result,typeof(ActionResult));
        }

        [TestMethod]
        public void SearchModelPopulates()
        {
            var facade = FacadeMocker.MockFacade().Object;
            facade.ParticipatingEntityRepository = RepositoryFacadeMocker.MockNationSetup().Object;
            facade.DataLinkRepository = FacadeMocker.MockDataLinkSetup().Object;

            var controller = new MainViewController(facade);

            var result = controller.Index(3) as ViewResult;

            Assert.IsNotNull(result);

            var model = result.Model as MainViewModel;

            Assert.IsNotNull(model);

            var nations = model.SearchModel.Nations;

            Assert.AreEqual(1,nations.Count);

            var datalinks = model.SearchModel.DataLinks;

            Assert.AreEqual(1,datalinks.Count);
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromNationFilter()
        {
            var facade = FacadeMocker.MockFacade().Object;
            facade.ParticipatingEntityRepository = RepositoryFacadeMocker.MockNationSetup().Object;
            facade.PlatformRepository = FacadeMocker.MockPlatformSetup().Object;
            facade.ServiceRepository = FacadeMocker.MockServiceSetup().Object;
            facade.PlatformRoleRepository = FacadeMocker.MockRoleSetup().Object;
            

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = null,
                NationId = 1,
                SearchText = null,
                ReleaseFrom = null,
                ServiceFrom = null,
                ReleaseTo = null,
                ServiceTo = null
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(6,model.TableModels.Count);
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromDataLinkFilter()
        {
            var facade = FacadeMocker.MockFacade().Object;
            facade.ParticipatingEntityRepository = RepositoryFacadeMocker.MockNationSetup().Object;
            facade.PlatformRepository = FacadeMocker.MockPlatformSetup().Object;
            facade.ServiceRepository = FacadeMocker.MockServiceSetup().Object;
            facade.PlatformRoleRepository = FacadeMocker.MockRoleSetup().Object;
            facade.PlatformDataLinkPriorityRepository = FacadeMocker.MockPlatformDataPrioritySetup().Object;

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = 1,
                NationId = null,
                SearchText = null,
                ReleaseFrom = null,
                ServiceFrom = null,
                ReleaseTo = null,
                ServiceTo = null
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(5,model.TableModels.Count);
        
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromServiceFromFilter()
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
                ReleaseFrom = null,
                ServiceFrom = DateTime.Parse("2011/01/01"),
                ReleaseTo = null,
                ServiceTo = null
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(3, model.TableModels.Count);
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromServiceToFilter()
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
                ReleaseFrom = null,
                ServiceFrom = null,
                ReleaseTo = null,
                ServiceTo = DateTime.Parse("2050/01/01")
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(3, model.TableModels.Count);
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromReleaseToFilter()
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
                ReleaseFrom = null,
                ServiceFrom = null,
                ReleaseTo = DateTime.Parse("2009/01/01"),
                ServiceTo = null
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(0, model.TableModels.Count);
        }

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
                ReleaseFrom = DateTime.Parse("2010/01/01"),
                ServiceFrom = null,
                ReleaseTo = null,
                ServiceTo = null
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(6, model.TableModels.Count);
        }

        [TestMethod]
        public void SearchReturnsCorrectValuesFromTextSearchFilter()
        {
            var facade = FacadeMocker.MockFacade().Object;
            facade.ParticipatingEntityRepository = RepositoryFacadeMocker.MockNationSetup().Object;
            facade.PlatformRepository = FacadeMocker.MockPlatformSetup().Object;
            facade.ServiceRepository = FacadeMocker.MockServiceSetup().Object;
            facade.PlatformRoleRepository = FacadeMocker.MockRoleSetup().Object;
            facade.PlatformDataLinkPriorityRepository = FacadeMocker.MockPlatformDataPrioritySetup().Object;
            facade.PlatformVersionRepository = FacadeMocker.MockPlatformVersionSetup().Object;

            var searchModel = new SearchBarViewModel()
            {
                DataLinkId = null,
                NationId = null,
                SearchText = "N/A",
                ReleaseFrom = null,
                ServiceFrom = null,
                ReleaseTo = null,
                ServiceTo = null
            };

            var controller = new MainViewController(facade);

            var results = controller.Index(searchModel, 3) as ViewResult;

            Assert.IsNotNull(results);

            var model = results.Model as MainViewModel;
            Assert.IsNotNull(model);

            Assert.AreEqual(4, model.TableModels.Count);
        }
    }
}
