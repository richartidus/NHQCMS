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
    /// <typeparam name="TParticiaptingEntity">Type of participating entity to test</typeparam>
    public abstract class ParticipatingEntity_TestsBase<TParticiaptingEntity> where TParticiaptingEntity : ParticipatingEntity
    {

        /// <summary>
        /// The specification for partcipating entity type being built
        /// </summary>
        private ParticipatingEntitySpecifiction<TParticiaptingEntity> _participatingEntitySpecifiction { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="specifiction">Type specification for the partcipating entity</param>
        protected ParticipatingEntity_TestsBase(ParticipatingEntitySpecifiction<TParticiaptingEntity> specifiction)
        {
            _participatingEntitySpecifiction = specifiction;
        }

        /// <summary>
        /// Asserts that valid names for the partcipating entity can be set to valid values
        /// </summary>
        [TestMethod]
        public void AssertValidNameValuesAccepted_Test()
        {
            var validNames = _participatingEntitySpecifiction.ValidNameExamples;
            var partcipatingEntity = _participatingEntitySpecifiction.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(partcipatingEntity, validNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that invalid names for the partcipating entity cannot be set
        /// </summary>
        [TestMethod]
        public void AssertInvalidNameValuesRejected_Test()
        {
            var invalidNames = _participatingEntitySpecifiction.InvalidNameExamples;
            var particiaptingEntity = _participatingEntitySpecifiction.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TParticiaptingEntity, ArgumentException, string>(particiaptingEntity, invalidNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that white space preceding or trailing the name are removed
        /// </summary>
        [TestMethod]
        public void AssertWhitesSpaceTrimmedOnNameSet_Test()
        {
            var expectedValue = _participatingEntitySpecifiction.ValidNameExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Name, expectedValue);
        }

        /// <summary>
        /// Asserts valid abbreviations can be set to the entity
        /// </summary>  
        [TestMethod]
        public void AssertValidAbbreviationValuesAccepted_Test()
        {
            var abbreviations = _participatingEntitySpecifiction.ValidAbbreviationExamples;
            var particiaptingEntity = _participatingEntitySpecifiction.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(particiaptingEntity, abbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that invalid abbreviation values are rejected
        /// </summary>
        [TestMethod]
        public void AssertInvalidAbbreviationValuesRejected_Test()
        {
            var invalidAbbreviations = _participatingEntitySpecifiction.InvalidAbbreviationExamples;
            var participatingEntity = _participatingEntitySpecifiction.PartcipatingEntityExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TParticiaptingEntity, ArgumentException, string>(participatingEntity, invalidAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Asserts that preceding and trailing white space are removed from the abbreviation
        /// </summary>
        [TestMethod]
        public void AssertPrecedingAndTrailingWhiteSpaceRemovedForAbbreviation()
        {
            var expectedValue = _participatingEntitySpecifiction.ValidAbbreviationExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Abbreviation, expectedValue);
        }

        /// <summary>
        /// Helper that asserts that white space preceding or trailing the specified string property are removed are removed
        /// </summary>
        /// <param name="propertyExpression">Property to assign untrimmed values to</param>
        /// <param name="expectedValue">The expected value</param>
        protected void AssertWhiteSpaceTrimmedOnPropertySet_Helper(Expression<Func<TParticiaptingEntity, string>> propertyExpression, string expectedValue)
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
                var participatingEntity = _participatingEntitySpecifiction.PartcipatingEntityExampleFactoryMethod();
                var memberExpression = (MemberExpression)propertyExpression.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(participatingEntity, untrimmedValue, null);
                participatingEntity.Name = untrimmedValue;
                Assert.AreEqual(member.GetValue(participatingEntity), expectedValue);
            }
        }

    }
}
