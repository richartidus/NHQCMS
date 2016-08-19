using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq.Expressions;
using System.Reflection;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Base class containing tests common to all participating entities
    /// </summary>
    /// <typeparam name="TDocumentOwner">Type of participating entity to test</typeparam>
    [TestClass]
    public abstract class DocumentOwner_TestsBase<TDocumentOwner>
        where TDocumentOwner : DocumentOwner
    {

        /// <summary>
        /// The specification for document owner type being built
        /// </summary>
        private DocumentOwnerSpecification<TDocumentOwner> _documentOwnerSpecification;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwner_TestsBase{TDocumentOwner}"/> class.
        /// </summary>
        /// <param name="specification">Type specification for the partcipating entity</param>
        protected DocumentOwner_TestsBase(DocumentOwnerSpecification<TDocumentOwner> specification)
        {
            _documentOwnerSpecification = specification;
        }

        /// <summary>
        /// Asserts that valid names for the nato working structure can be set to valid values
        /// </summary>
        [TestMethod]
        public void AssertValidNameValuesAccepted_Test()
        {
            var validNames = _documentOwnerSpecification.ValidNameExamples;
            var partcipatingEntity = _documentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(partcipatingEntity, validNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that invalid names for the nato working structure cannot be set
        /// </summary>
        [TestMethod]
        public void AssertInvalidNameValuesRejected_Test()
        {
            var invalidNames = _documentOwnerSpecification.InvalidNameExamples;
            var particiaptingEntity = _documentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TDocumentOwner, ModelInvalidException, string>(
                particiaptingEntity,
                invalidNames,
                x => x.Name);
        }

        /// <summary>
        /// Asserts that white space preceding or trailing the name are removed
        /// </summary>
        [TestMethod]
        public void AssertWhitesSpaceTrimmedOnNameSet_Test()
        {
            var expectedValue = _documentOwnerSpecification.ValidNameExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Name, expectedValue);
        }

        /// <summary>
        /// Asserts valid abbreviations can be set to the entity
        /// </summary>
        [TestMethod]
        public void AssertValidAbbreviationValuesAccepted_Test()
        {
            var abbreviations = _documentOwnerSpecification.ValidAbbreviationExamples;
            var particiaptingEntity = _documentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(particiaptingEntity, abbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that invalid abbreviation values are rejected
        /// </summary>
        [TestMethod]
        public void AssertInvalidAbbreviationValuesRejected_Test()
        {
            var invalidAbbreviations = _documentOwnerSpecification.InvalidAbbreviationExamples;
            var participatingEntity = _documentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TDocumentOwner, ModelInvalidException, string>(
                participatingEntity,
                invalidAbbreviations,
                x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that preceding and trailing white space are removed from the abbreviation
        /// </summary>
        [TestMethod]
        public void AssertPrecedingAndTrailingWhiteSpaceRemovedForAbbreviation()
        {
            var expectedValue = _documentOwnerSpecification.ValidAbbreviationExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Abbreviation, expectedValue);
        }

        /// <summary>
        /// Helper that asserts that white space preceding or trailing the specified string property are removed are removed
        /// </summary>
        /// <param name="propertyExpression">Property to assign untrimmed values to</param>
        /// <param name="expectedValue">The expected value</param>
        protected void AssertWhiteSpaceTrimmedOnPropertySet_Helper(
            Expression<Func<TDocumentOwner, string>> propertyExpression,
            string expectedValue)
        {
            var untrimmedValues = new[]
            {
                string.Format(" {0}", expectedValue),
                string.Format("{0} ", expectedValue),
                string.Format(" {0} ", expectedValue),
                string.Format("   {0}  ", expectedValue)
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var participatingEntity = _documentOwnerSpecification.NatoWorkingStructureExampleFactoryMethod();
                var memberExpression = (MemberExpression)propertyExpression.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(participatingEntity, untrimmedValue, null);
                participatingEntity.Name = untrimmedValue;
                Assert.AreEqual(member.GetValue(participatingEntity), expectedValue);
            }
        }
    }
}
