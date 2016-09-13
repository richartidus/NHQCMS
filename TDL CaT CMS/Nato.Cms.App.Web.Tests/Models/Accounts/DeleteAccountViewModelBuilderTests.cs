using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Accounts;

namespace Nato.Cms.App.Web.Tests.Models.Accounts
{
    /// <summary>
    /// Tests for the <see cref="DeleteAccountViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class DeleteAccountViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// as a constructor argument.
        /// </summary>
        [TestMethod]
        public void DeleteAccountViewModelBuilder_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteAccountViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("accountService", exception.ParamName);
            }
        }
    }
}
