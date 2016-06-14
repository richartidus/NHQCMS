using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Tests.Models.OfficeSymbols
{
    /// <summary>
    /// Unit tests for <see cref="UpdateOfficeSymbolViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class UpdateOfficeSymbolViewModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="UpdateOfficeSymbolViewModelBuilder"/> throws
        /// if a null <see cref="UnitOfWork"/> is passed.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new UpdateOfficeSymbolViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolViewModelBuilder.Build"/> throws
        /// if <see cref="UpdateOfficeSymbolViewModelBuilder.SetViewModel"/> or
        /// <see cref="UpdateOfficeSymbolViewModelBuilder.SetDomainModel"/> is not called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelOrSetDomainModelNotCalled_Throws()
        {
            var builder = new UpdateOfficeSymbolViewModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkObject());

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(UpdateOfficeSymbolViewModelBuilder.SetViewModel)));
                Assert.IsTrue(exception.Message.Contains(nameof(UpdateOfficeSymbolViewModelBuilder.SetDomainModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="UpdateOfficeSymbolViewModelBuilder.Build"/> throws
        /// if <see cref="UpdateOfficeSymbolViewModelBuilder.SetViewModel"/> or
        /// <see cref="UpdateOfficeSymbolViewModelBuilder.SetDomainModel"/>  is null.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelOrSetDomainModelNull_Throws()
        {
            var builder = new UpdateOfficeSymbolViewModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWorkObject());
            builder.SetViewModel(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(UpdateOfficeSymbolViewModelBuilder.SetViewModel)));
            }
        }
    }
}
