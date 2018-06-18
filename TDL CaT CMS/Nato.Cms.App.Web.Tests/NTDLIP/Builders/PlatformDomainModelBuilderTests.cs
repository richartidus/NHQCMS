using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.NTDLIP.Models.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.NTDLIP.Builders
{
    /// <summary>
    /// Unit tests for <see cref="PlatformDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class PlatformDomainModelBuilderTests
    {
        /// <summary>
        /// <see cref="Mock"/> <see cref="UnitOfWork"/> for use in tests
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IPlatformService"/> for use in tests
        /// </summary>
        private Mock<IPlatformService> _platformService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IServiceService"/> for use in tests
        /// </summary>
        private Mock<IServiceService> _serviceService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IPlatformRoleService"/> for use in tests
        /// </summary>
        private Mock<IPlatformRoleService> _platformRoleService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="DocumentOwner"/> for use in tests
        /// </summary>
        private Mock<DocumentOwner> _documentOwner;

        /// <summary>
        /// <see cref="Mock"/> <see cref="Service"/> for use in tests
        /// </summary>
        private Mock<Service> _service;

        /// <summary>
        /// Mocks services and unitOfWork for tests.
        /// </summary>
        [TestInitialize]
        public void MockServices()
        {
            _unitOfWork = new Mock<UnitOfWork>();
            _platformService = new Mock<IPlatformService>();
            _serviceService = new Mock<IServiceService>();
            _platformRoleService = new Mock<IPlatformRoleService>();
            _documentOwner = new Mock<DocumentOwner>();
            _service = new Mock<Service>();
        }

        /// <summary>
        /// Ensures that a null <see cref="IPlatformService"/> results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullPlatformService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new PlatformDomainModelBuilder(
                    _unitOfWork.Object,
                    null,
                    _serviceService.Object,
                    _platformRoleService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: platformService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a null <see cref="IServiceService"/> results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullServiceService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new PlatformDomainModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    null,
                    _platformRoleService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: serviceService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a null <see cref="IPlatformRoleService"/> results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullPlatformRoleService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new PlatformDomainModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    _serviceService.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: platformRoleService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> gets thrown when `SetViewModel()` isn't called.
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithoutSettingViewModel_ThrowsBuilderException()
        {
            var builder = new PlatformDomainModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    _serviceService.Object,
                    _platformRoleService.Object);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("SetViewModel not called or set to null. | Parameter: SetViewModel", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="Platform"/> gets returned when using build.
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithViewModel_ReturnsDomainModel()
        {
            // Arrange.
            var results = new List<ValidationResult>();
            var platform = new Platform("Name", _documentOwner.Object, _service.Object);
            _platformService.Setup(service => service.Get(1, false)).Returns(platform);

            // Act.
            var builder = new PlatformDomainModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    _serviceService.Object,
                    _platformRoleService.Object);
            var domainModel = builder
                .SetViewModel(CreateSampleViewModel())
                .Build();
            var context = new ValidationContext(domainModel);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(domainModel, context, results, true));
        }

        /// <summary>
        /// Creates a sample view model to test with.
        /// </summary>
        /// <returns>A <see cref="Platform"/>.</returns>
        private PlatformDetailsViewModel CreateSampleViewModel()
        {
            PlatformDetailsViewModel platform = new PlatformDetailsViewModel
            {
                Id = 1,
                Name = "defaultName",
                NationId = 1,
                Nation = "defaultNation",
                RoleId = 1,
                RoleName = "defaultRoleName",
                AvailableDataLinkId = 1,
                PriorityId = 1,
                StartYear = 1995,
                EndYear = 2005,
                Comment = "defaultComment",
                ServiceId = 1,
                Service = "defaultService",
                Version = "defaultVersion",
                RetirementYear = 1995,
                SourceReleaseDate = 2005
            };

            return platform;
        }
    }
}
