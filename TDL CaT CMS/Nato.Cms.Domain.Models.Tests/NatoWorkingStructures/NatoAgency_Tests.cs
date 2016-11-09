using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the NATO agency class
    /// </summary>
    [TestClass]
    public class NatoAgency_Tests
    {
        /// <summary>
        /// Specification for running tests.
        /// </summary>
        private NatoAgencySpecification _workingStructureSpecification;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgency_Tests"/> class.
        /// </summary>
        public NatoAgency_Tests()
        {
            _workingStructureSpecification = new NatoAgencySpecification()
            {
                NatoWorkingStructureExampleFactoryMethod = () => new NatoAgency("NATO HQ", NatoBodyModels.GetValidNatoBody()),
                ValidNameExamples = new[]
                {
                        "NATO HQ",
                        "International Staff",
                        "International Military Staff",
                        "NHQC3 Staff",
                        "HQ JFC Brunssum",
                        "HQ JFC Naples",
                        "HQ Allied Air Command",
                        "HQ Allied Land Command",
                        "HQ Allied Maritime Command",
                        "NATO Military Liasion Office Belgrade",
                        "NATO HQ Sarajevo",
                        "NATO HQ Skopje",
                        "HQ ARRC",
                        "HQ Euro Corps",
                        "MN Corps Northeast",
                        "HQ RD ITA Corps",
                        "HQ RD TUR Corps",
                        "HQ RD DEU Corps",
                        "HQ RD ESP Corps",
                        "HQ RD FRA Corps",
                        "HQ RD GRC Corps",
                        "NAEW&C FC",
                        "E-3A Component",
                        "STRIKFORNATO",
                        "HQ SACT",
                        "Joint Warfare Centre",
                        "NATO Joint Force Training Centre",
                        "NATO Maritime Interdiction Operational Training Center",
                        "NATO School Oberammergau",
                        "Joint Analysis and Lessons learned Centre",
                        "NATO Support Agency",
                        "NATO Standardisation Office",
                        "NATO Communications and Information Agency"
                },
                InvalidNameExamples = new[]
                {
                        "NATO %HQ",
                        "Intern!ation Military Staff",
                }
            };
        }

        /// <summary>
        /// Asserts that valid names for the nato working structure can be set to valid values
        /// </summary>
        [TestMethod]
        public void AssertValidNameValuesAccepted_Test()
        {
            var validNames = _workingStructureSpecification.ValidNameExamples;
            var partcipatingEntity = _workingStructureSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(partcipatingEntity, validNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that invalid names for the nato working structure cannot be set
        /// </summary>
        [TestMethod]
        public void AssertInvalidNameValuesRejected_Test()
        {
            var invalidNames = _workingStructureSpecification.InvalidNameExamples;
            var particiaptingEntity = _workingStructureSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<NatoAgency, ModelInvalidException, string>(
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
            var expectedValue = _workingStructureSpecification.ValidNameExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Name, expectedValue);
        }

        /// <summary>
        /// Helper that asserts that white space preceding or trailing the specified string property are removed are removed
        /// </summary>
        /// <param name="propertyExpression">Property to assign untrimmed values to</param>
        /// <param name="expectedValue">The expected value</param>
        protected void AssertWhiteSpaceTrimmedOnPropertySet_Helper(
            Expression<Func<NatoAgency, string>> propertyExpression,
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
                var participatingEntity = _workingStructureSpecification.NatoWorkingStructureExampleFactoryMethod();
                var memberExpression = (MemberExpression)propertyExpression.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(participatingEntity, untrimmedValue, null);
                participatingEntity.Name = untrimmedValue;
                Assert.AreEqual(member.GetValue(participatingEntity), expectedValue);
            }
        }
    }
}
