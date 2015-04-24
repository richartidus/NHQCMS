using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Base class containing tests common to all participating entities
    /// </summary>
    /// <typeparam name="TDocumentOwner">Type of participating entity to test</typeparam>
    [TestClass]
    public abstract class DocumentOwner_TestsBase<TDocumentOwner> : NatoWorkingStructureEntity_TestsBase<TDocumentOwner> where TDocumentOwner : DocumentOwner
    {

        /// <summary>
        /// The specification for document owner type being built
        /// </summary>
        private DocumentOwnerSpecification<TDocumentOwner> DocumentOwnerSpecification { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="specification">Type specification for the partcipating entity</param>
        protected DocumentOwner_TestsBase(DocumentOwnerSpecification<TDocumentOwner> specification)
            : base(specification)
        {
            DocumentOwnerSpecification = specification;
        }

        /// <summary>
        /// Asserts valid abbreviations can be set to the entity
        /// </summary>  
        [TestMethod]
        public void AssertValidAbbreviationValuesAccepted_Test()
        {
            var abbreviations = DocumentOwnerSpecification.ValidAbbreviationExamples;
            var particiaptingEntity = DocumentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(particiaptingEntity, abbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that invalid abbreviation values are rejected
        /// </summary>
        [TestMethod]
        public void AssertInvalidAbbreviationValuesRejected_Test()
        {
            var invalidAbbreviations = DocumentOwnerSpecification.InvalidAbbreviationExamples;
            var participatingEntity = DocumentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TDocumentOwner, ArgumentException, string>(participatingEntity, invalidAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that preceding and trailing white space are removed from the abbreviation
        /// </summary>
        [TestMethod]
        public void AssertPrecedingAndTrailingWhiteSpaceRemovedForAbbreviation()
        {
            var expectedValue = DocumentOwnerSpecification.ValidAbbreviationExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Abbreviation, expectedValue);
        }



    }
}
