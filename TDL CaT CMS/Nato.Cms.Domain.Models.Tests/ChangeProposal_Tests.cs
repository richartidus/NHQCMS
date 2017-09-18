using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Responsible for testing the <see cref="ChangeProposal"/> class.
    /// </summary>
    [TestClass]
    public class ChangeProposal_Tests
    {
        /// <summary>
        /// Tests that providing a null value as a Multi Document Group throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenNullGroup_ThrowsArgumentNullException()
        {
            const string documentNumber = "TDL-SD-1428-P516-GBR-M13";
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null, GroupModels.GetValidGroup());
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
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 30);
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null, GroupModels.GetValidGroup());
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
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 30);
            var changeProposal = new ChangeProposal(documentNumber, null, null, 1428, null, GroupModels.GetValidGroup());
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
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 30);
            var changeProposal = new ChangeProposal(oldDocumentNumber, null, null, 1428, null, GroupModels.GetValidGroup());

            changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, documentNumber);

            Assert.AreEqual(changeProposal.DocumentNumberBase, documentNumber);
        }

        /// <summary>
        /// Assert that the Change Proposal group is updated when converting to a multi-document.
        /// </summary>
        [TestMethod]
        public void ConvertToMultiLinkDocument_GivenChangeProposalGroup_SetsBaseChangeProposalGroup()
        {
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 30);
            var changeProposal = new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null, GroupModels.GetValidGroup());

            changeProposal.ConvertToMultiLinkDocument(multiLinkGroup, "TDL-MD-1428-P516-GBR-M13");

            Assert.AreEqual(multiLinkGroup, changeProposal.ChangeProposalGroup);
        }

        /// <summary>
        /// Ensures that if an empty string is provided, a <see cref="ArgumentException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void ChangeDocumentNumber_GivenEmpty_ThrowsArgumentException()
        {
            const string documentNumber = "";
            const int changeProposalNumber = 0;
            var changeProposal = new Mock<ChangeProposal>();
            try
            {
                var configurationItem = new Mock<ConfigurationItem>();
                changeProposal.Object.ChangeConfigurationItem(configurationItem.Object, documentNumber, changeProposalNumber);
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(exception.ParamName, "documentNumber");
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentException"/> is thrown if null is provided.
        /// </summary>
        [TestMethod]
        public void ChangeDocumentNumber_GivenNull_ThrowsArgumentException()
        {
            var changeProposal = new Mock<ChangeProposal>();
            const int changeProposalNumber = 0;
            try
            {
                var configurationItem = new Mock<ConfigurationItem>();
                changeProposal.Object.ChangeConfigurationItem(configurationItem.Object, null, changeProposalNumber);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual("documentNumber", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="CannotChangeDocumentNumberException"/>
        /// </summary>
        [TestMethod]
        public void ChangeDocumentNumber_GivenMultipleRevisions_ThrowsException()
        {
            const string documentNumber = "TDL-EXA-32";
            const int changeProposalNumber = 32;
            var changeProposal = new Mock<ChangeProposal>();
            var revisions = new List<Revision>()
            {
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision()
            };

            changeProposal.Setup(doc => doc.Revisions).Returns(revisions);

            try
            {
                var configurationItem = new Mock<ConfigurationItem>();
                changeProposal.Object.ChangeConfigurationItem(configurationItem.Object, documentNumber, changeProposalNumber);
                Assert.Fail($"{nameof(CannotChangeDocumentNumberException)} not thrown.");
            }
            catch (CannotChangeDocumentNumberException)
            {
                // Expected - pass!
            }
        }

        /// <summary>
        /// Ensures that a <see cref="CannotChangeDocumentNumberException"/> is thrown if the only revision present
        /// is not set to <see cref="RevisionStatus.Draft"/>.
        /// </summary>
        [TestMethod]
        public void ChangeDocumentNumber_GivenRevisionNotInDraft_ThrowsException()
        {
            const string documentNumber = "TDL-EXA-32";
            const int changeProposalNumber = 32;
            var changeProposal = new Mock<ChangeProposal>();
            var revision = RevisionModels.GetValidRevision();
            revision.SetToApproved(DateTime.UtcNow);

            var revisions = new List<Revision>() { revision };
            changeProposal.Setup(doc => doc.Revisions).Returns(revisions);

            try
            {
                var configurationItem = new Mock<ConfigurationItem>();
                changeProposal.Object.ChangeConfigurationItem(configurationItem.Object, documentNumber, changeProposalNumber);
                Assert.Fail($"{nameof(CannotChangeDocumentNumberException)} not thrown.");
            }
            catch (CannotChangeDocumentNumberException)
            {
                // Expected - pass!
            }
        }

        /// <summary>
        /// Ensures that if a single draft <see cref="Revision"/> exists, the <see cref="Document.DocumentNumberBase"/>
        /// can be set.
        /// </summary>
        [TestMethod]
        public void ChangeDocumentNumber_GivenDraftRevision_ChangesDocumentNumber()
        {
            const string documentNumber = "TDL-EXA-32";
            const int changeProposalNumber = 32;
            var changeProposal = new Mock<ChangeProposal>();
            var revision = RevisionModels.GetValidRevision();
            revision.SetToDraft();

            var revisions = new List<Revision>() { revision };
            changeProposal.Setup(doc => doc.Revisions).Returns(revisions);

            var configurationItem = new Mock<ConfigurationItem>();
            changeProposal.Object.ChangeConfigurationItem(configurationItem.Object, documentNumber, changeProposalNumber);

            Assert.AreEqual(documentNumber, changeProposal.Object.DocumentNumberBase);
        }
    }
}
