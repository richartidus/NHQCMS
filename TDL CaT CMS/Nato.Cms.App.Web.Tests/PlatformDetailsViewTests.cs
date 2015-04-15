using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Nato.Cms.App.Web.NTDLIP.Controllers;
using System.Web;
using System.Net;
using System.Web.Mvc;
using Moq;

using Nato.Cms.App.Web.NTDLIP.Models;

using Nato.Cms.Models.Domain.NTDLIP;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

namespace Nato.Cms.App.Web.Tests.NTDLIP
{
    [TestClass]
    public class PlatformDetailsViewTests
    {

        private Mock<UnitOfWork> mockUnitOfWork { get; set; }
        private PlatformController controller { get; set; }


        [TestInitialize]
        public void TestInitialize()
        {
            mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var platformRepository = new Mock<GenericRepository<Platform>>();
            platformRepository.Setup(repo => repo.Get(28)).Returns(CreateTestPlatform());
            platformRepository.Setup(repo => repo.Get(40000)).Throws<EntityNotFoundException>();
            mockUnitOfWork.RegisterMockRepository(platformRepository.Object);
            controller = new PlatformController(MockObject.Get<ILogger>(), mockUnitOfWork.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());
        }

        /// <summary>
        /// Create a test platform object for use within this test enviornment
        /// </summary>
        /// <returns>Platform object for use within this test enviornment</returns>
        private Platform CreateTestPlatform()
        {
            var platform = new Platform("Test Platform",
                new Nation("Test Nation", 8000),
                new Service("Test Service", 8000),
                28)
                {
                    Version = "1.0.0",
                    Role = new PlatformRole("Test Role", 48),
                    Comment = "Test Comment",
                    RetirementDate = new DateTime(2016, 01, 20),
                    SourceReleaseDate = new DateTime(2013, 01, 20),

                };


            return platform;

        }

        /// <summary>
        /// Test that requesting a platform that does not exist returns a HTTP Not found
        /// </summary>
        [TestMethod]
        public void PlatformNotExist()
        {
            var result = controller.ViewDetails(40000) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)result.StatusCode);
        }


        /// <summary>
        /// Test that viewing a Platform returns a view and a model. 
        /// </summary>
        [TestMethod]
        public void PlatformExists()
        {
            var result = controller.ViewDetails(28) as PartialViewResult;
            Assert.IsNotNull(result);
            var model = result.Model as PlatformDetailsViewModel;
            Assert.IsNotNull(model);
        }

        /// <summary>
        /// Check that a platform is loaded with the correct data
        /// </summary>
        [TestMethod]
        public void PlatformExistWithData()
        {
            var result = controller.ViewDetails(28) as PartialViewResult;
            Assert.IsNotNull(result);
            var model = result.Model as PlatformDetailsViewModel;
            Assert.IsNotNull(model);
            var expectedPlatform = mockUnitOfWork.Object.GetRepository<Platform>().Get(28);

            AssertDataDisplayedIsCorrect(expectedPlatform, model);

        }

        /// <summary>
        /// Test that a platform cannot have a null role
        /// </summary>
        [TestMethod]
        public void PlatformNullRole()
        {
            var expectedPlatform = CreateTestPlatform();
            expectedPlatform.Role.Name = "";
            mockUnitOfWork.Object.GetRepository<Platform>().Get(28).Role = null;

            var result = controller.ViewDetails(28) as PartialViewResult;
            var model = result.Model as PlatformDetailsViewModel;
            AssertDataDisplayedIsCorrect(expectedPlatform, model);
         
        }

        /// <summary>
        /// Test that a plat form can have a null retirement date, with the expected behaviour being that the retirement year 
        /// is provided a null value.
        /// </summary>
        [TestMethod]
        public void PlatformNullRetirementDate()
        {
            var expectedPlatform = CreateTestPlatform();
            expectedPlatform.RetirementDate = null;
            mockUnitOfWork.Object.GetRepository<Platform>().Get(28).RetirementDate = null;

            var result = controller.ViewDetails(28) as PartialViewResult;
            var model = result.Model as PlatformDetailsViewModel;
            AssertDataDisplayedIsCorrect(expectedPlatform, model);

        }



        /// <summary>
        /// Test that expected model data is being reflected within the model
        /// </summary>
        /// <param name="expectedPlatform">Platform expected</param>
        /// <param name="model">Model to compare against.</param>
        private void AssertDataDisplayedIsCorrect(Platform expectedPlatform, PlatformDetailsViewModel model)
        {
            Assert.AreEqual(expectedPlatform.Name, model.Name);
            Assert.AreEqual(expectedPlatform.Owner.Name, model.Nation);
            Assert.AreEqual(expectedPlatform.Service.Name, model.Service);
            Assert.AreEqual(expectedPlatform.Version, model.Version);
            Assert.AreEqual(expectedPlatform.Role.Name, model.RoleName);
            Assert.AreEqual(expectedPlatform.Comment, model.Comment);
            if (expectedPlatform.RetirementDate == null)
            {
                Assert.AreEqual(expectedPlatform.RetirementDate, model.RetirementYear);
            }
            else
            {
                Assert.AreEqual(expectedPlatform.RetirementDate.Value.Year.ToString(), model.RetirementYear);
            }
            Assert.AreEqual(expectedPlatform.SourceReleaseDate.Year.ToString(), model.SourceReleaseDate);
        }
    }
}
