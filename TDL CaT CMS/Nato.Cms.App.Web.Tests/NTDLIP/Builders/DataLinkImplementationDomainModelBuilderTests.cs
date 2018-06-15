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
    /// Unit tests for <see cref="DataLinkImplementationDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationDomainModelBuilderTests
    {
        /// <summary>
        /// <see cref="Mock"/> <see cref="UnitOfWork"/> for the pipeline to the database.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IDataLinkService"/> for interacting with <see cref="DataLink"/> entiites.
        /// </summary>
        private Mock<IDataLinkService> _dataLinkService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IPlatformService"/> for interacting with <see cref="Platform"/> entities.
        /// </summary>
        private Mock<IPlatformService> _platformService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IPriorityService"/> for interacting with <see cref="DataLinkImplementationPriority"/> entities.
        /// </summary>
        private Mock<IPriorityService> _priorityService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="DocumentOwner"/> for use in tests
        /// </summary>
        private Mock<DocumentOwner> _documentOwner;

        /// <summary>
        /// <see cref="Mock"/> <see cref="Service"/> for use in tests.
        /// </summary>
        private Mock<Service> _service;

        /// <summary>
        /// <see cref="Mock"/>s the services needed by the tests.
        /// </summary>
        [TestInitialize]
        public void MockServices()
        {
            _unitOfWork = new Mock<UnitOfWork>();
            _dataLinkService = new Mock<IDataLinkService>();
            _platformService = new Mock<IPlatformService>();
            _priorityService = new Mock<IPriorityService>();
            _documentOwner = new Mock<DocumentOwner>();
            _service = new Mock<Service>();
        }

        /// <summary>
        /// Ensures that a null <see cref="IDataLinkService"/> results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullDataLinkService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DataLinkImplementationDomainModelBuilder(
                    _unitOfWork.Object,
                    null,
                    _platformService.Object,
                    _priorityService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Data Link Service cannot be null.\r\nParameter name: dataLinkService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a null <see cref="IPlatformService"/> results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullPlatformService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DataLinkImplementationDomainModelBuilder(
                    _unitOfWork.Object,
                    _dataLinkService.Object,
                    null,
                    _priorityService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Platform Service cannot be null.\r\nParameter name: platformService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a null <see cref="IPriorityService"/> results in an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullPriorityService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DataLinkImplementationDomainModelBuilder(
                    _unitOfWork.Object,
                    _dataLinkService.Object,
                    _platformService.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Priority service cannot be null.\r\nParameter name: priorityService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> gets thrown when `SetViewModel()` isn't called
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithoutSettingViewModel_ThrowsBuilderException()
        {
            var builder = new DataLinkImplementationDomainModelBuilder(
                _unitOfWork.Object,
                _dataLinkService.Object,
                _platformService.Object,
                _priorityService.Object);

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
        /// Ensures that a <see cref="DataLinkImplementationDetail"/> gets returned when using build.
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithViewModel_ReturnsDomainModel()
        {
            // Arrange.
            var results = new List<ValidationResult>();
            var dataLink = new DataLink(
                "defaultName",
                CreateSampleDataLinkCategory(),
                1);
            var platform = new Platform(
                "defaultName",
                _documentOwner.Object,
                _service.Object,
                1);
            var priority = new DataLinkImplementationPriority(
                "defaultName",
                1);
            _dataLinkService.Setup(service => service.Get(1, false)).Returns(dataLink);
            _platformService.Setup(service => service.Get(1, false)).Returns(platform);
            _priorityService.Setup(service => service.Get(1, false)).Returns(priority);

            // Act.
            var builder = new DataLinkImplementationDomainModelBuilder(
                _unitOfWork.Object,
                _dataLinkService.Object,
                _platformService.Object,
                _priorityService.Object);
            var domainModel = builder
                .SetViewModel(CreateSampleDataLinkImplementationListItemViewModel())
                .Build();
            var context = new ValidationContext(domainModel);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(domainModel, context, results, true));
        }

        /// <summary>
        /// Creates a sample <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        /// <returns>A <see cref="DataLinkImplementationListItemViewModel"/>.</returns>
        private DataLinkImplementationListItemViewModel CreateSampleDataLinkImplementationListItemViewModel()
        {
            DataLinkImplementationListItemViewModel dataLinkImplementationListItemViewModel =
                new DataLinkImplementationListItemViewModel();
            dataLinkImplementationListItemViewModel.StartYear = 1995;
            dataLinkImplementationListItemViewModel.EndYear = 1995;
            dataLinkImplementationListItemViewModel.PriorityId = 1;
            dataLinkImplementationListItemViewModel.DataLinkId = 1;
            dataLinkImplementationListItemViewModel.PlatformId = 1;

            return dataLinkImplementationListItemViewModel;
        }

        /// <summary>
        /// Creates a sample <see cref="DataLinkCategory"/>.
        /// </summary>
        /// <returns>A <see cref="DataLinkCategory"/>.</returns>
        private DataLinkCategory CreateSampleDataLinkCategory()
        {
            DataLinkCategory dataLinkCategory = new DataLinkCategory(
                "defaultName",
                1);

            return dataLinkCategory;
        }
    }
}
