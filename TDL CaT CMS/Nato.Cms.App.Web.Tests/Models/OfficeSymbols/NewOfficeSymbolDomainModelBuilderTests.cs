using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.OfficeSymbols
{
    /// <summary>
    /// Unit tests for <see cref="NewOfficeSymbolDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewOfficeSymbolDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewOfficeSymbolDomainModelBuilder"/> throws
        /// if a null <see cref="UnitOfWork"/> is passed.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new NewOfficeSymbolDomainModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewOfficeSymbolDomainModelBuilder.Build"/> throws
        /// if <see cref="NewOfficeSymbolDomainModelBuilder.SetViewModel"/> is not called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = new NewOfficeSymbolDomainModelBuilder(GetPreparedUnitOfWork());

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(NewOfficeSymbolDomainModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewOfficeSymbolDomainModelBuilder.Build"/> throws
        /// if <see cref="NewOfficeSymbolDomainModelBuilder.SetViewModel"/> is null.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNull_Throws()
        {
            var builder = new NewOfficeSymbolDomainModelBuilder(GetPreparedUnitOfWork());
            builder.SetViewModel(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(NewOfficeSymbolDomainModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewOfficeSymbolDomainModelBuilder.Build"/> correctly
        /// sets <see cref="OfficeSymbol.Name"/>.
        /// </summary>
        [TestMethod]
        public void Build_ValidViewModel_SetsName()
        {
            var validViewModel = GetValidViewModel();
            var builder = new NewOfficeSymbolDomainModelBuilder(GetPreparedUnitOfWork())
                .SetViewModel(validViewModel);

            var officeSymbol = builder.Build();

            Assert.AreEqual(validViewModel.Name, officeSymbol.Name);
        }

        /// <summary>
        /// Ensures that <see cref="NewOfficeSymbolDomainModelBuilder.Build"/> correctly
        /// sets <see cref="OfficeSymbol.NatoAgencies"/>.
        /// </summary>
        [TestMethod]
        public void Build_ValidViewModel_SetsAgencies()
        {
            var validViewModel = GetValidViewModel();
            var builder = new NewOfficeSymbolDomainModelBuilder(GetPreparedUnitOfWork())
                .SetViewModel(validViewModel);

            var officeSymbol = builder.Build();

            CollectionAssert.Contains(officeSymbol.NatoAgencies.ToList(), NatoAgencyModels.GetValidNatoAgency());
        }

        /// <summary>
        /// Gets a prepared <see cref="UnitOfWork"/> with required repositories set up.
        /// </summary>
        /// <returns>Prepared <see cref="UnitOfWork"/>.</returns>
        private UnitOfWork GetPreparedUnitOfWork()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoAgencySetup().Object);

            return mockUnitOfWork.Object;
        }

        /// <summary>
        /// Gets a valid <see cref="NewOfficeSymbolViewModel"/>.
        /// </summary>
        /// <returns>Valid view model.</returns>
        private NewOfficeSymbolViewModel GetValidViewModel()
        {
            return new NewOfficeSymbolViewModel
            {
                Name = OfficeSymbolModels.GetValidOfficeSymbol().Name,
                NatoAgencies =
                {
                    SelectedValuesString = $"{NatoAgencyModels.GetValidNatoAgency().Id}"
                }
            };
        }
    }
}
