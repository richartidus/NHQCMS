using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Documents;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Ac322DocumentReference"/>.
    /// </summary>
    [TestClass]
    public class Ac322DocumentReferenceTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="Ac322DocumentReference"/> throws if a null
        /// <see cref="Ac322Document"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullAc322Document_Throws()
        {
            try
            {
                new Ac322DocumentReference(null, DocumentModels.GetValidChangeProposal(), 1);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("ac322Document", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="Ac322DocumentReference"/> throws if a null reference
        /// <see cref="Document"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullReferencedDocument_Throws()
        {
            try
            {
                new Ac322DocumentReference(DocumentModels.GetValidAc322DocumentModel(), null, 1);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("referencedDocument", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="Ac322DocumentReference"/> correctly sets properties.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            var expectedAc322Document = DocumentModels.GetValidAc322DocumentModel();
            var expectedReferencedDocument = DocumentModels.GetValidChangeProposal();
            const int expectedPosition = 1;

            var ac322DocumentReference = new Ac322DocumentReference(
                expectedAc322Document,
                expectedReferencedDocument,
                expectedPosition);

            Assert.AreEqual(expectedAc322Document, ac322DocumentReference.Ac322Document);
            Assert.AreEqual(expectedReferencedDocument, ac322DocumentReference.ReferencedDocument);
            Assert.AreEqual(expectedPosition, ac322DocumentReference.Position);
        }

        /// <summary>
        /// Ensures <see cref="Ac322DocumentReference.Position"/> stores valid values.
        /// </summary>
        [TestMethod]
        public void Position_Valid_Sets()
        {
            const int validPosition = 1;
            var documentReference = Ac322DocumentReferenceModels.GetValidAc322DocumentReference();

            documentReference.Position = validPosition;

            Assert.AreEqual(validPosition, documentReference.Position);
        }

        /// <summary>
        /// Ensures <see cref="Ac322DocumentReference.Position"/> throws if set to zero.
        /// </summary>
        [TestMethod]
        public void Position_Zero_Throws()
        {
            const int zeroPosition = 0;
            var documentReference = Ac322DocumentReferenceModels.GetValidAc322DocumentReference();

            try
            {
                documentReference.Position = zeroPosition;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(Ac322DocumentReference.Position)));
            }
        }

        /// <summary>
        /// Ensures <see cref="Ac322DocumentReference.Position"/> throws if set to a negative position.
        /// </summary>
        [TestMethod]
        public void Position_Negative_Throws()
        {
            const int negativePosition = -1;
            var documentReference = Ac322DocumentReferenceModels.GetValidAc322DocumentReference();

            try
            {
                documentReference.Position = negativePosition;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(Ac322DocumentReference.Position)));
            }
        }
    }
}
