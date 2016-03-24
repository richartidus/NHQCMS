using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests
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
            var mockRepository = new Mock<GenericRepository<OfficeSymbol>>();
            var officeSymbolService = new OfficeSymbolService(mockRepository.Object);
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            officeSymbolService.Save(officeSymbol);

            mockRepository.Verify(repository => repository.Save(officeSymbol), Times.Once);
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Save"/> method throws if a the
        /// <see cref="OfficeSymbol.Name"/> is already in the data store.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateName_Throws()
        {
            var existingSymbols = new[] { OfficeSymbolModels.GetValidOfficeSymbol() };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);
            var officeSymbolService = new OfficeSymbolService(mockRepository.Object);

            // Need to use a different ID (duplicate name is allowed if same object).
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol(2);

            try
            {
                officeSymbolService.Save(officeSymbol);
                Assert.Fail($"{nameof(ModelStateException)} was not thrown.");
            }
            catch (ModelInvalidException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Save"/> method allows the same name
        /// if it is the name already in use by the same object (same database ID).
        /// </summary>
        [TestMethod]
        public void Save_DuplicateNameOnSameId_Allowed()
        {
            var existingSymbols = new[] { OfficeSymbolModels.GetValidOfficeSymbol() };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);

            var officeSymbolService = new OfficeSymbolService(mockRepository.Object);
            var officeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            officeSymbolService.Save(officeSymbol); // Test fails if this throws.
        }

        /// <summary>
        /// Ensure that the <see cref="OfficeSymbolService.Archive"/> method archives models.
        /// </summary>
        [TestMethod]
        public void Archive_GivenObject_Archives()
        {
            var unarchivedSymbol = OfficeSymbolModels.GetValidOfficeSymbol();
            var existingSymbols = new[] { unarchivedSymbol };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<OfficeSymbol>, OfficeSymbol>(existingSymbols);
            var officeSymbolService = new OfficeSymbolService(mockRepository.Object);

            officeSymbolService.Archive(unarchivedSymbol);

            mockRepository.Verify(repository => repository.Archive(unarchivedSymbol), Times.Once);
        }
    }
}
