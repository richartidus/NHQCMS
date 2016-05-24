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
            const string documentNumber = "TDL-SD-1428-P516-GBR-M13";
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null);
            try
            {
                changeProposal.ConvertToMultiLinkDocument(null, documentNumber);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("changeProposalGroup", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing an empty string as a document number throws an <see cref="ArgumentException"/>
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenEmptyString_ThrowsArgumentException()
        {
            var documentNumber = string.Empty;
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidCapabilityTeam(), 30);
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null);
            try
            {
                changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, documentNumber);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("documentNumberBase", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a string consisting of whitespace as a document number throws an <see cref="ArgumentException"/>.
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenWhitespaceString_ThrowsArgumentException()
        {
            const string documentNumber = "        ";
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidCapabilityTeam(), 30);
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null);
            try
            {
                changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, documentNumber);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("documentNumberBase", ex.ParamName);
            }
        }

        /// <summary>
        /// Assert that the document number base is updated when converting to a multi-document.
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenDocumentNumberBase_SetsDocumentBaseNumber()
        {
            const string documentNumber = "ML-123-456";
            const string oldDocumentNumber = "TDL-SD-1428-P516-GBR-M13";
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidCapabilityTeam(), 30);
            var changeProposal = new ChangeProposal(oldDocumentNumber, null, null, 1428, null);

            changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, documentNumber);

            Assert.AreEqual(changeProposal.DocumentNumberBase, documentNumber);
        }

        /// <summary>
        /// Assert that the Change Proposal group is updated when converting to a multi-document.
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenChangeProposalGroup_SetsBaseChangeProposalGroup()
        {
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidCapabilityTeam(), 30);
            var changeProposal = new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null);

            changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, "TDL-MD-1428-P516-GBR-M13");

            Assert.AreEqual(multiLinkGroup, changeProposal.ChangeProposalGroup);
        }
    }
}
