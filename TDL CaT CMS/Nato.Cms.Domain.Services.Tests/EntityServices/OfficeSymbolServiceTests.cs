using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="OfficeSymbolService"/> class.
    /// </summary>
    [TestClass]
    public class OfficeSymbolServiceTests
    {
        /// <summary>
        /// Ensures that <see cref="OfficeSymbolService.Save"/> passes a valid symbol to the Save
        /// method of the repository.
        /// </summary>
        [TestMethod]
        public void Save_ValidService_Saves()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var mockRepository = new Mock<GenericRepository<OfficeSymbol>>();

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            officeSymbolService.Save(officeSymbol);

            mockRepository.Verify(repo => repo.Save(officeSymbol), Times.Once);
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Save"/> method throws if the
        /// <see cref="OfficeSymbol.Name"/> is already in the data store.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateName_Throws()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var existingSymbols = new[] { OfficeSymbolModels.GetValidOfficeSymbol() };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            // Need to use a different ID (duplicate name is allowed if same object).
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol(2);

            try
            {
                officeSymbolService.Save(officeSymbol);
                Assert.Fail($"{nameof(ModelStateException)} was not thrown.");
            }
            catch (ModelInvalidException modelInvalidException)
            {
                Assert.IsNotNull(modelInvalidException.ModelErrors.SingleOrDefault(modelError =>
                    modelError.Key == nameof(OfficeSymbol.Name)));
            }
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Save"/> method allows the same name
        /// if it is the name already in use by the same object (same database ID).
        /// </summary>
        [TestMethod]
        public void Save_DuplicateNameOnSameId_Allowed()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var existingSymbols = new[] { OfficeSymbolModels.GetValidOfficeSymbol() };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            officeSymbolService.Save(officeSymbol);
            mockRepository.Verify(repository => repository.Save(officeSymbol));
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Save"/> method throws if the
        /// <see cref="OfficeSymbol.Name"/> is already in the data store but in an archived state.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateNameOnArchived_Throws()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var archivedSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            archivedSymbol.Archived = true;
            var existingSymbols = new[] { archivedSymbol };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            // Need to use a different ID (duplicate name is allowed if same object).
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol(2);

            try
            {
                officeSymbolService.Save(officeSymbol);
                Assert.Fail($"{nameof(ModelStateException)} was not thrown.");
            }
            catch (ModelInvalidException modelInvalidException)
            {
                Assert.IsNotNull(modelInvalidException.ModelErrors.SingleOrDefault(modelError =>
                    modelError.Key == nameof(OfficeSymbol.Name)));
            }
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Archive"/> method can archive models.
        /// </summary>
        [TestMethod]
        public void Archive_GivenTrueArchive_Archives()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var unarchivedSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var existingSymbols = new[] { unarchivedSymbol };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            officeSymbolService.Archive(unarchivedSymbol);

            mockRepository.Verify(repository => repository.Archive(unarchivedSymbol, true), Times.Once);
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Archive"/> method can unarchive models.
        /// </summary>
        [TestMethod]
        public void Archive_GivenFalseArchive_Unarchives()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var unarchivedSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var existingSymbols = new[] { unarchivedSymbol };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            officeSymbolService.Archive(unarchivedSymbol, false);

            mockRepository.Verify(repository => repository.Archive(unarchivedSymbol, false), Times.Once);
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.GetActiveSymbol"/> method returns
        /// the symbol when an unarchived ID is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveSymbol_ActiveId_Returns()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var expectedSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var sampleSymbols = new[] { expectedSymbol };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(sampleSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            var officeSymbol = officeSymbolService.GetActiveSymbol(expectedSymbol.Id);

            Assert.AreEqual(expectedSymbol, officeSymbol);
        }

        /// <summary>
        /// Ensures that <see cref="OfficeSymbolService.GetActiveSymbol"/> throws if
        /// the ID of an archived symbol is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveSymbol_InactiveId_Throws()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var inactiveSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            inactiveSymbol.Archived = true;
            var sampleSymbols = new[] { inactiveSymbol };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(sampleSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            try
            {
                officeSymbolService.GetActiveSymbol(inactiveSymbol.Id);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException entityNotFoundException)
            {
                Assert.AreEqual(
                    $"Unable to find an unarchived {nameof(OfficeSymbol)} with the ID {inactiveSymbol.Id}.",
                    entityNotFoundException.Message);
            }
        }

        /// <summary>
        /// Ensures that <see cref="OfficeSymbolService.GetActiveSymbol"/> throws if
        /// a non-existent ID is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveSymbol_NonExistentId_Throws()
        {
            const int nonExistentId = 1234;
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(
                new List<OfficeSymbol>());
            var mockUnitOfwork = new Mock<UnitOfWork>();

            mockUnitOfwork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfwork.Object);

            try
            {
                officeSymbolService.GetActiveSymbol(nonExistentId);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that the <see cref="BaseDbEntityService{T}.GetArchivedEntities"/> method
        /// only returns archived entities.
        /// </summary>
        [TestMethod]
        public void GetInactiveSymbols_ReturnsArchivedOnly()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var expectedSymbol = OfficeSymbolModels.GetValidOfficeSymbol(10);
            expectedSymbol.Archived = true;
            var sampleSymbols = new[]
            {
                OfficeSymbolModels.GetValidOfficeSymbol(20),
                expectedSymbol
            };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(sampleSymbols);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var officeSymbolService = new OfficeSymbolService(mockUnitOfWork.Object);

            var inactiveSymbols = officeSymbolService.GetArchivedEntities();

            Assert.IsNotNull(inactiveSymbols.Single(inactiveSymbol => inactiveSymbol == expectedSymbol));
        }
    }
}
