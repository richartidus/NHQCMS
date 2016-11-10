using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.OfficeSymbols
{
    /// <summary>
    /// Unit tests for <see cref="UpdateOfficeSymbolDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class UpdateOfficeSymbolDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="UpdateOfficeSymbolDomainModelBuilder"/> throws
        /// if a null <see cref="UnitOfWork"/> is passed.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new UpdateOfficeSymbolDomainModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolDomainModelBuilder.Build"/> throws
        /// if <see cref="UpdateOfficeSymbolDomainModelBuilder.SetViewModel"/> is not called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = new UpdateOfficeSymbolDomainModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkObject());

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(UpdateOfficeSymbolDomainModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolDomainModelBuilder.Build"/> throws
        /// if <see cref="UpdateOfficeSymbolDomainModelBuilder.SetViewModel"/> is null.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNull_Throws()
        {
            var builder = new UpdateOfficeSymbolDomainModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkObject());
            builder.SetViewModel(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(UpdateOfficeSymbolDomainModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolDomainModelBuilder.Build"/> retrieves
        /// the correct domain model from the Unit of Work for the provided view model.
        /// </summary>
        [TestMethod]
        public void Build_ExistingOfficeSymbol_RetrievesFromUnitOfWork()
        {
            var builder = new UpdateOfficeSymbolDomainModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkObject());
            builder.SetViewModel(GetValidViewModel());
            var officeSymbol = builder.Build();

            Assert.AreEqual(OfficeSymbolModels.GetValidOfficeSymbol().Id, officeSymbol.Id);
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolDomainModelBuilder.Build"/> updates the
        /// <see cref="OfficeSymbol.Name"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidViewModel_UpdatesName()
        {
            var viewModel = GetValidViewModel();
            viewModel.Name = "NEW-NAME";

            var builder = new UpdateOfficeSymbolDomainModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkObject());
            builder.SetViewModel(viewModel);
            var updatedOfficeSymbol = builder.Build();

            Assert.AreEqual(viewModel.Name, updatedOfficeSymbol.Name);
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolDomainModelBuilder.Build"/> updates the
        /// <see cref="OfficeSymbol.NatoAgencies"/> property.
        /// </summary>
        [TestMethod]
        public void Build_ValidViewModel_UpdatesAgencies()
        {
            // Create a new agency that the symbol will be updated to use.
            var newNatoAgency = NatoAgencyModels.GetValidNatoAgency(2);
            newNatoAgency.Name = "New Agency";

            // Create repository with new agency and add update mock unit of work to use it.
            var newNatoWorkingStructureRepository = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<NatoWorkingStructure>, NatoWorkingStructure>(new[] { newNatoAgency });
            var unitOfWorkMock = OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkMock();
            unitOfWorkMock.RegisterMockRepository(newNatoWorkingStructureRepository.Object);

            // Update the view model to use the agency created above.
            var viewModel = GetValidViewModel();
            viewModel.NatoOrganisations.SelectedValuesString = $"{newNatoAgency.Id}";

            // Build the updated domain model.
            var builder = new UpdateOfficeSymbolDomainModelBuilder(unitOfWorkMock.Object);
            builder.SetViewModel(viewModel);
            var updatedOfficeSymbol = builder.Build();

            // Assert that there is only the new agency (existing agencies should be removed).
            Assert.AreEqual(1, updatedOfficeSymbol.NatoAgencies.Count);
            CollectionAssert.Contains(updatedOfficeSymbol.NatoAgencies.ToList(), newNatoAgency);
        }

        /// <summary>
        /// Gets a view model in a valid state to be passed to the builder.
        /// </summary>
        /// <returns>Valid view model.</returns>
        private UpdateOfficeSymbolViewModel GetValidViewModel()
        {
            return new UpdateOfficeSymbolViewModel
            {
                Id = OfficeSymbolModels.GetValidOfficeSymbol().Id,
                Name = OfficeSymbolModels.GetValidOfficeSymbol().Name,
                NatoOrganisations =
                {
                    SelectedValuesString = $"{NatoAgencyModels.GetValidNatoAgency().Id}"
                }
            };
        }
    }
}
