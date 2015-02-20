using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Data;

namespace Nato.Cms.Data.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Specification{T}"/>
    /// </summary>
    [TestClass]
    public class Specification_Tests
    {
        /// <summary>
        /// Ensure simple usage of the scenario can be met easily
        /// </summary>
        [TestMethod]
        public void SimpleUsageScenario_Test()
        {
            var lessThanTenSpecifcation = new Specification<int>(i => i <= 10);
            Assert.IsTrue(lessThanTenSpecifcation.IsSatisfiedBy(9));
        }

        /// <summary>
        /// Simple test to ensure And functionality for Specification works
        /// </summary>
        [TestMethod]
        public void SimpleAndUsageScenario_Test()
        {
            var stringLengthTen = new Specification<string>(s => s.Length == 10);
            var stringLengthTenAndBeginsWithS = stringLengthTen.And(s => s[0] == 'S');

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";

            Assert.IsTrue(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsFalse(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringTwo));
        }

        /// <summary>
        /// Simple test to ensure Or functionality for Specification works
        /// </summary>
        [TestMethod]
        public void SimpleOrUsageScenario_Test()
        {
            var stringLengthTen = new Specification<string>(s => s.Length == 10);
            var stringLengthTenOrBeginsWithS = stringLengthTen.Or(s => s[0] == 'S');

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";
            var testStringThree = "S";
            var testStringFour = "C";

            Assert.IsTrue(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsTrue(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringTwo));
            Assert.IsTrue(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringThree));
            Assert.IsFalse(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringFour));
        }

        /// <summary>
        /// Ensure user can build more complicate specifications
        /// </summary>
        [TestMethod]
        public void MultipleConditionsForSpecification_Test()
        {
            var stringMustBeginWithS = new Specification<string>(s => s[0] == 'S');
            var stringMustBeginWithSOrR = stringMustBeginWithS.Or(s => s[0] == 'R');
            var stringMustBeginWithSOrRAndBeLengthTenTen = stringMustBeginWithSOrR.And(s => s.Length == 10);

            var testStringOne = "SteakTasty";
            var testStringTwo = "RigsFloats";
            var testStringThree = "S";
            var testStringFour = "R";
            var testStringFive = "WigsRNasty";


            Assert.IsTrue(stringMustBeginWithSOrRAndBeLengthTenTen.IsSatisfiedBy(testStringOne));
            Assert.IsTrue(stringMustBeginWithSOrRAndBeLengthTenTen.IsSatisfiedBy(testStringTwo));
            Assert.IsFalse(stringMustBeginWithSOrRAndBeLengthTenTen.IsSatisfiedBy(testStringThree));
            Assert.IsFalse(stringMustBeginWithSOrRAndBeLengthTenTen.IsSatisfiedBy(testStringFour));
            Assert.IsFalse(stringMustBeginWithSOrRAndBeLengthTenTen.IsSatisfiedBy(testStringFive));
        }


    }
}