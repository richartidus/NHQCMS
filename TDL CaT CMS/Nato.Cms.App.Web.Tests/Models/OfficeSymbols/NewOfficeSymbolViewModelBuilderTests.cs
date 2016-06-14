using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Tests.Models.OfficeSymbols
{
    /// <summary>
    /// Unit tests for <see cref="NewOfficeSymbolViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewOfficeSymbolViewModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewOfficeSymbolViewModelBuilder"/> throws
        /// if a null <see cref="UnitOfWork"/> is passed.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new NewOfficeSymbolViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewOfficeSymbolViewModelBuilder.Build"/> throws
        /// if <see cref="NewOfficeSymbolViewModelBuilder.SetViewModel"/> is not called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = new NewOfficeSymbolViewModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWork());

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(NewOfficeSymbolViewModelBuilder.SetViewModel)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewOfficeSymbolViewModelBuilder.Build"/> throws
        /// if <see cref="NewOfficeSymbolViewModelBuilder.SetViewModel"/> is null.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNull_Throws()
        {
            var builder = new NewOfficeSymbolViewModelBuilder(OfficeSymbolBuilderTestShared.GetPreparedUnitOfWork());
            builder.SetViewModel(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(NewOfficeSymbolViewModelBuilder.SetViewModel)));
            }
        }
    }
}
