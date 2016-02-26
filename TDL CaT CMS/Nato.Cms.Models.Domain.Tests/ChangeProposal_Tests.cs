using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Tests.MockModels;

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

        /// <summary>
        /// Test that providing an empty string as a document number throws an <see cref="ArgumentException"/>
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenEmptyString_ThrowsArgumentException()
        {
            var documentNumber = string.Empty;
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 30);
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null);
            try
            {
                changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, documentNumber);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("documentNumber", ex.ParamName);
            }
        }

        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenWhitespaceString_ThrowsArgumentException()
        {
            var documentNumber = "        ";
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 30);
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null);
            try
            {
                changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, documentNumber);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("documentNumber", ex.ParamName);
            }
        }
    }
}
