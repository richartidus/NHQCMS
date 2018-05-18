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
    /// Unit tests for <see cref="DataLinkImplementationDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationDomainModelBuilderTests
    {
        private Mock<UnitOfWork> _unitOfWork;
        private Mock<IDataLinkService> _dataLinkService;
        private Mock<IPlatformService> _platformService;
        private Mock<IPriorityService> _priorityService;
        private Mock<DocumentOwner> _documentOwner;
        private Mock<Service> _service;

        /// <summary>
        /// Mocks the services needed by the tests.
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
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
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
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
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
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behaviour was observed.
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
            catch (BuilderException)
            {
                // Nothing to do here, expected behaviour was observed.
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
