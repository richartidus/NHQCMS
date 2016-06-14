using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Domain.Repositories;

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
    }
}
