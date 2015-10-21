using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains common unit tests for inheritors of the <see cref="NatoWorkingStructure"/> structure
    /// </summary>
    /// <typeparam name="TNatoWorkingStructure"></typeparam>
    [TestClass]
    public abstract class NatoWorkingStructureEntity_TestsBase<TNatoWorkingStructure> where TNatoWorkingStructure:NatoWorkingStructureEntity
    {

        /// <summary>
        /// Specification that this class will test the working structure 
        /// </summary>
        private NatoWorkingStructureSpecification<TNatoWorkingStructure> WorkingStructureSpecification { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="specification"></param>
        protected NatoWorkingStructureEntity_TestsBase(
            NatoWorkingStructureSpecification<TNatoWorkingStructure> specification)
        {
            WorkingStructureSpecification = specification;
        }

        /// <summary>
        /// Asserts that valid names for the nato working structure can be set to valid values
        /// </summary>
        [TestMethod]
        public void AssertValidNameValuesAccepted_Test()
        {
            var validNames = WorkingStructureSpecification.ValidNameExamples;
            var partcipatingEntity = WorkingStructureSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignValidValuesToProperty_TestHelper(partcipatingEntity, validNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that invalid names for the nato working structure cannot be set
        /// </summary>
        [TestMethod]
        public void AssertInvalidNameValuesRejected_Test()
        {
            var invalidNames = WorkingStructureSpecification.InvalidNameExamples;
            var particiaptingEntity = WorkingStructureSpecification.NatoWorkingStructureExampleFactoryMethod();
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<TNatoWorkingStructure, ArgumentException, string>(particiaptingEntity, invalidNames, x => x.Name);
        }

        /// <summary>
        /// Asserts that white space preceding or trailing the name are removed
        /// </summary>
        [TestMethod]
        public void AssertWhitesSpaceTrimmedOnNameSet_Test()
        {
            var expectedValue = WorkingStructureSpecification.ValidNameExamples.First();
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.Name, expectedValue);
        }

        /// <summary>
        /// Helper that asserts that white space preceding or trailing the specified string property are removed are removed
        /// </summary>
        /// <param name="propertyExpression">Property to assign untrimmed values to</param>
        /// <param name="expectedValue">The expected value</param>
        protected void AssertWhiteSpaceTrimmedOnPropertySet_Helper(Expression<Func<TNatoWorkingStructure, string>> propertyExpression, string expectedValue)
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
                var participatingEntity = WorkingStructureSpecification.NatoWorkingStructureExampleFactoryMethod();
                var memberExpression = (MemberExpression)propertyExpression.Body;
                var member = (PropertyInfo)memberExpression.Member;
                member.SetValue(participatingEntity, untrimmedValue, null);
                participatingEntity.Name = untrimmedValue;
                Assert.AreEqual(member.GetValue(participatingEntity), expectedValue);
            }
        }


    }



    
}
