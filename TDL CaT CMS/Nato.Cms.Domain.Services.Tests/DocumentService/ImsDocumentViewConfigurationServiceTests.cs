using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.DocumentService
{
    /// <summary>
    /// Tests for the <see cref="ImsDocumentViewConfigurationService"/>.
    /// </summary>
    [TestClass]
    public class ImsDocumentViewConfigurationServiceTests
    {
        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<ImsDocumentViewConfigurationService> _mockImsDocumentViewConfigurationService;

        /// <summary>
        /// Mock repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<ImsDocumentViewConfiguration>> _mockViewConfigurationRepository;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _mockViewConfigurationRepository = new Mock<GenericRepository<ImsDocumentViewConfiguration>>();
            mockUnitOfWork.RegisterMockRepository(_mockViewConfigurationRepository.Object);

            _mockImsDocumentViewConfigurationService = new Mock<ImsDocumentViewConfigurationService>(mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when calling SetViewStatus() given a null document, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void SetViewStatus_GivenNullDocument_ThrowsArgumentNullException()
        {
            var document = default(ImsDocument);
            try
            {
                _mockImsDocumentViewConfigurationService.Object.SetViewStatus(document, true);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("document", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling SetViewStatus() and setting it to true, it saves the documents view configuration with ShowInList set to true.
        /// </summary>
        [TestMethod]
        public void SetViewStatus_SetToTrue_SavesViewConfigurationWithShownInListSetToTrue()
        {
            var document = DocumentModels.GetValidImsmDocument();
            var returnConfiguration = new ImsDocumentViewConfiguration(document)
            {
                ShowInList = false
            };
            _mockViewConfigurationRepository
                .Setup(m => m.UnderlyingDbSet(false))
                .Returns(new[] { returnConfiguration }.AsQueryable());

            _mockImsDocumentViewConfigurationService.Object.SetViewStatus(document, true);
            _mockImsDocumentViewConfigurationService.Verify(service => service.Save(returnConfiguration), Times.Once, "The configuration was not set to true or not saved.");

            Assert.IsTrue(_mockImsDocumentViewConfigurationService.Object.IsShownInList(document));
        }

        /// <summary>
        /// Ensures that when calling SetViewStatus() and setting it to false, it saves the documents view configuration with ShowInList set to false.
        /// </summary>
        [TestMethod]
        public void SetViewStatus_SetToFalse_SavesViewConfigurationWithShownInListSetToFalse()
        {
            var document = DocumentModels.GetValidImsmDocument();
            var returnConfiguration = new ImsDocumentViewConfiguration(document)
            {
                ShowInList = true
            };
            _mockViewConfigurationRepository
                .Setup(m => m.UnderlyingDbSet(false))
                .Returns(new[] { returnConfiguration }.AsQueryable());

            _mockImsDocumentViewConfigurationService.Object.SetViewStatus(document, false);
            _mockImsDocumentViewConfigurationService.Verify(service => service.Save(returnConfiguration), Times.Once, "The configuration was not set to true or not saved.");

            Assert.IsFalse(_mockImsDocumentViewConfigurationService.Object.IsShownInList(document));
        }

        /// <summary>
        /// Ensures that when calling IsShownInList() given a null document, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsShownInList_GivenNullDocument_ThrowsArgumentNullException()
        {
            var document = default(ImsDocument);
            try
            {
                _mockImsDocumentViewConfigurationService.Object.IsShownInList(document);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("document", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling IsShownInList() given a document that is not shown in the list, it returns false.
        /// </summary>
        [TestMethod]
        public void IsShownInList_GivenDocumentThatIsNotShownInList_ReturnsFalse()
        {
            var document = DocumentModels.GetValidImsmDocument();
            var returnConfiguration = new ImsDocumentViewConfiguration(document)
            {
                ShowInList = false
            };
            _mockViewConfigurationRepository
                .Setup(m => m.UnderlyingDbSet(false))
                .Returns(new[] { returnConfiguration }.AsQueryable());

            Assert.IsFalse(_mockImsDocumentViewConfigurationService.Object.IsShownInList(document));
        }

        /// <summary>
        /// Ensures that when calling IsShownInList() given a document that is shown in the list, it returns true.
        /// </summary>
        [TestMethod]
        public void IsShownInList_GivenDocumentThatIsShownInList_ReturnsTrue()
        {
            var document = DocumentModels.GetValidImsmDocument();
            var returnConfiguration = new ImsDocumentViewConfiguration(document);
            _mockViewConfigurationRepository
                .Setup(m => m.UnderlyingDbSet(false))
                .Returns(new[] { returnConfiguration }.AsQueryable());

            Assert.IsTrue(_mockImsDocumentViewConfigurationService.Object.IsShownInList(document));
        }
    }
}
