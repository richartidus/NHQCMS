using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Responsible for testing the <see cref="ChangeProposal"/> class.
    /// </summary>
    [TestClass]
    public class ChangeProposal_Tests
    {
        /// <summary>
        /// Tests that providing a null value as a Multi Link Group throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenNullGroup_ThrowsArgumentNullException()
        {
            var documentNumber = "TDL-SD-1428-P516-GBR-M13";
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null);
            try
            {
                changeProposal.ConvertToMultiLinkDocument(null, documentNumber);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("multiLinkGroup", ex.ParamName);
            }
        }
    }
}
