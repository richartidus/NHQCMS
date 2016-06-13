using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Common.Exceptions;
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
        /// Gets a prepared <see cref="UnitOfWork"/> with required repositories set up.
        /// </summary>
        /// <returns>Prepared <see cref="UnitOfWork"/>.</returns>
        private UnitOfWork GetPreparedUnitOfWork()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoAgencySetup().Object);

            return mockUnitOfWork.Object;
        }
    }
}
