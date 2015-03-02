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
    public abstract class DocumentOwner_TestsBase<TDocumentOwner> where TDocumentOwner : DocumentOwner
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
        {
            DocumentOwnerSpecification = specification;
        }

        /// <summary>
        /// Asserts that valid names for the document owner can be set to valid values
        /// </summary>
        [TestMethod]
        public void AssertValidNameValuesAccepted_Test()
        {
            var validNames = DocumentOwnerSpecification.ValidNameExamples;
            var partcipatingEntity = DocumentOwnerSpecification.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(partcipatingEntity, validNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that invalid names for the partcipating entity cannot be set
        /// </summary>
        [TestMethod]
        public void AssertInvalidNameValuesRejected_Test()
        {
            var invalidNames = DocumentOwnerSpecification.InvalidNameExamples;
            var particiaptingEntity = DocumentOwnerSpecification.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TDocumentOwner, ArgumentException, string>(particiaptingEntity, invalidNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that white space preceding or trailing the name are removed
        /// </summary>
        [TestMethod]
        public void AssertWhitesSpaceTrimmedOnNameSet_Test()
        {
            var expectedValue = DocumentOwnerSpecification.ValidNameExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Name, expectedValue);
        }

        /// <summary>
        /// Asserts valid abbreviations can be set to the entity
        /// </summary>  
        [TestMethod]
        public void AssertValidAbbreviationValuesAccepted_Test()
        {
            var abbreviations = DocumentOwnerSpecification.ValidAbbreviationExamples;
            var particiaptingEntity = DocumentOwnerSpecification.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(particiaptingEntity, abbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that invalid abbreviation values are rejected
        /// </summary>
        [TestMethod]
        public void AssertInvalidAbbreviationValuesRejected_Test()
        {
            var invalidAbbreviations = DocumentOwnerSpecification.InvalidAbbreviationExamples;
            var participatingEntity = DocumentOwnerSpecification.PartcipatingEntityExampleFactoryMethod();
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

        /// <summary>
        /// Helper that asserts that white space preceding or trailing the specified string property are removed are removed
        /// </summary>
        /// <param name="propertyExpression">Property to assign untrimmed values to</param>
        /// <param name="expectedValue">The expected value</param>
        protected void AssertWhiteSpaceTrimmedOnPropertySet_Helper(Expression<Func<TDocumentOwner, string>> propertyExpression, string expectedValue)
        {
            var untrimmedValues = new string[]
                {
                    string.Format(" {0}",expectedValue),
                    string.Format("{0} ",expectedValue),
                    string.Format(" {0} ",expectedValue),
                    string.Format("   {0}  ",expectedValue)
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var participatingEntity = DocumentOwnerSpecification.PartcipatingEntityExampleFactoryMethod();
                var memberExpression = (MemberExpression)propertyExpression.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(participatingEntity, untrimmedValue, null);
                participatingEntity.Name = untrimmedValue;
                Assert.AreEqual(member.GetValue(participatingEntity), expectedValue);
            }
        }

    }
}
