using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders;
using System;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="DraftSubmissionsViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class DraftSubmissionsViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the constructor of the builder.
        /// </summary>
        public void DraftSubmissionsViewModelBuilderTests_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DraftSubmissionsViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }
    }
}
