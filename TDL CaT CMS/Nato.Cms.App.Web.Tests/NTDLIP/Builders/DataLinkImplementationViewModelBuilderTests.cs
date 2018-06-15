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
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.NTDLIP.Builders
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkImplementationViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationViewModelBuilderTests
    {
        /// <summary>
        /// <see cref="Mock"/> <see cref="IDataLinkService"/> for use in tests.
        /// </summary>
        private Mock<IDataLinkService> _dataLinkService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="IPriorityService"/> for use in tests.
        /// </summary>
        private Mock<IPriorityService> _priorityService;

        /// <summary>
        /// <see cref="Mock"/> <see cref="DocumentOwner"/> for user in tests.
        /// </summary>
        private Mock<DocumentOwner> _documentOwner;

        /// <summary>
        /// <see cref="Mock"/> <see cref="Service"/> for use in tests.
        /// </summary>
        private Mock<Service> _service;

        /// <summary>
        /// Mocks the services needed by the tests.
        /// </summary>
        [TestInitialize]
        public void MockServices()
        {
            _dataLinkService = new Mock<IDataLinkService>();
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
                var builder = new DataLinkImplementationViewModelBuilder(
                    null,
                    _priorityService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: datalinkService", ex.Message);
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
                var builder = new DataLinkImplementationViewModelBuilder(
                    _dataLinkService.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: priorityService", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> gets thrown when `SetViewModel()` isn't called
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            var builder = new DataLinkImplementationViewModelBuilder(
                    _dataLinkService.Object,
                    _priorityService.Object);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("SetPlatform not called or set to null | Parameter: SetPlatform", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="DataLinkImplementationListItemViewModel"/> gets returned when using build.
        /// </summary>
        [TestMethod]
        public void CallBuildMethod_WithViewModel_ReturnsDomainModel()
        {
            // Arrange.
            var results = new List<ValidationResult>();

            // Act.
            var builder = new DataLinkImplementationViewModelBuilder(
                    _dataLinkService.Object,
                    _priorityService.Object);
            var viewModel = builder
                .SetDomainModel(CreateSampleDataLinkImplementation())
                .SetPlatform(CreateSamplePlatform())
                .Build();
            var context = new ValidationContext(viewModel);

            // Assert.
            Assert.IsTrue(Validator.TryValidateObject(viewModel, context, results, true));
        }

        /// <summary>
        /// Creates a sample <see cref="Platform"/> to pass into the `SetPlatform()` method in the builder.
        /// </summary>
        /// <returns>A <see cref="Platform"/>.</returns>
        private Platform CreateSamplePlatform()
        {
            Platform platform = new Platform(
                "defaultName",
                _documentOwner.Object,
                _service.Object,
                1);

            return platform;
        }

        /// <summary>
        /// Creates a sample <see cref="DataLinkCategory"/> for use in `CreateSampleDataLink`.
        /// </summary>
        /// <returns>A <see cref="DataLinkCategory"/>.</returns>
        private DataLinkCategory CreateSampleDataLinkCategory()
        {
            DataLinkCategory dataLinkCategory = new DataLinkCategory(
                "defaultName",
                1);

            return dataLinkCategory;
        }

        /// <summary>
        /// Creates a sample <see cref="DataLink"/> for use in `CreateSampleDataLinkImplementation`.
        /// </summary>
        /// <returns>A <see cref="DataLink"/>.</returns>
        private DataLink CreateSampleDataLink()
        {
            DataLink dataLink = new DataLink(
                "defaultName",
                CreateSampleDataLinkCategory(),
                1);

            return dataLink;
        }

        /// <summary>
        /// Creates a sample <see cref="DataLinkImplementationPriority"/> for use in `CreateSampleDataLinkImplementationDetail`.
        /// </summary>
        /// <returns>A <see cref="DataLinkImplementationPriority"/>.</returns>
        private DataLinkImplementationPriority CreateSampleDataLinkImplementationPriority()
        {
            DataLinkImplementationPriority priority = new DataLinkImplementationPriority(
                "defaultName",
                1);

            return priority;
        }

        /// <summary>
        /// Creates a sample <see cref="DataLinkImplementationDetail"/> to pass into the `SetDomainModel()` method in the builder.
        /// </summary>
        /// <returns>A <see cref="DataLinkImplementationDetail"/>.</returns>
        private DataLinkImplementationDetail CreateSampleDataLinkImplementation()
        {
            DataLinkImplementationDetail implementation = new DataLinkImplementationDetail(
                CreateSamplePlatform(),
                CreateSampleDataLink(),
                CreateSampleDataLinkImplementationPriority(),
                1);
            implementation.StartDate = new DateTime(1995, 6, 6);
            implementation.EndDate = new DateTime(1995, 6, 6);
            implementation.PriorityId = 1;

            return implementation;
        }
    }
}
