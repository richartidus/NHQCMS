using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Unit tests for <see cref="PlatformViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class PlatformViewModelBuilderTests
    {
        private Mock<UnitOfWork> _unitOfWork;
        private Mock<IPlatformService> _platformService;
        private Mock<IServiceService> _serviceService;
        private Mock<IPlatformRoleService> _platformRoleService;
        private Mock<DocumentOwner> _documentOwner;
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
                var builder = new PlatformViewModelBuilder(
                    _unitOfWork.Object,
                    null,
                    _serviceService.Object,
                    _platformRoleService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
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
                var builder = new PlatformViewModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    null,
                    _platformRoleService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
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
                var builder = new PlatformViewModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    _serviceService.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> gets thrown when `SetDomainModel()` isn't called
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            var builder = new PlatformViewModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    _serviceService.Object,
                    _platformRoleService.Object);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException)
            {
                // Nothing to do here, expected behaviour was observed.
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> gets thrown when `SetDomainModel()` isn't called
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithDomainModel_ReturnsViewModel()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var builder = new PlatformViewModelBuilder(
                    _unitOfWork.Object,
                    _platformService.Object,
                    _serviceService.Object,
                    _platformRoleService.Object);
            var viewModel = builder
                .SetDomainModel(CreateSampleDomainModel())
                .Build();
            var context = new ValidationContext(viewModel);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(viewModel, context, results, true));
        }

        /// <summary>
        /// Creates a sample domain model to test with.
        /// </summary>
        /// <returns>A <see cref="Platform"/>.</returns>
        private Platform CreateSampleDomainModel()
        {
            Platform platform = new Platform("defaultPlatform", _documentOwner.Object, _service.Object);
            platform.RetirementDate = new DateTime(1995, 6, 6);
            platform.ReviewDate = new DateTime(1995, 6, 6);
            platform.SourceReleaseDate = new DateTime(1995, 6, 6);
            platform.Version = "defaultVersion";
            platform.Comment = "defaultComment";
            platform.StartDate = new DateTime(1995, 6, 6);
            platform.EndDate = new DateTime(1995, 6, 6);

            return platform;
        }
    }
}
