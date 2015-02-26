using System;
using System.Linq;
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

        /// <summary>
        /// Ensure the overload for the Or method works
        /// </summary>
        [TestMethod]
        public void OrMethodOverload_Test()
        {
            var stringMustBeginWithSAndBeTenLong = new Specification<string>(s => s[0] == 'S')
                .And(s => s.Count() == 10);

            var stringMustBeginWithRAndBeFiveLong = new Specification<string>(s => s[0] == 'R')
            .And(s => s.Count() == 5);

            var beginWithSTenLongOrBeginWithRFiveLong =
                stringMustBeginWithSAndBeTenLong.Or(stringMustBeginWithRAndBeFiveLong);

            var stringOne = "SteakTasty";
            var stringTwo = "RigsFloats";
            var stringThree = "Reals";
            var stringFour = "Seals";

            Assert.IsTrue(beginWithSTenLongOrBeginWithRFiveLong.IsSatisfiedBy(stringOne));
            Assert.IsFalse(beginWithSTenLongOrBeginWithRFiveLong.IsSatisfiedBy(stringTwo));
            Assert.IsTrue(beginWithSTenLongOrBeginWithRFiveLong.IsSatisfiedBy(stringThree));
            Assert.IsFalse(beginWithSTenLongOrBeginWithRFiveLong.IsSatisfiedBy(stringFour));



        }

        /// <summary>
        /// Ensure the overload for the And method works
        /// </summary>
        [TestMethod]
        public void AndMethodOverload_Test()
        {
            var beginWithSOrR = new Specification<string>(s => s[0] == 'R')
                .Or(s => s[0] == 'S');

            var lengthFiveOrTen = new Specification<string>(s => s.Count() == 10)
                .Or(s => s.Count() == 5);

            var mustBeginWithSOrRAndBeFiveOrTenLong = beginWithSOrR.And(lengthFiveOrTen);

            var stringOne = "SteakTasty";
            var stringTwo = "RigsFloats";
            var stringThree = "Reals";
            var stringFour = "Seals";
            var stringFive = "Feels";
            var stringSix = "FeelsWeird";
            var stringSeven = "KillBill";

            Assert.IsTrue(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringOne));
            Assert.IsTrue(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringTwo));
            Assert.IsTrue(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringThree));
            Assert.IsTrue(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringFour));
            Assert.IsFalse(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringFive));
            Assert.IsFalse(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringSix));
            Assert.IsFalse(mustBeginWithSOrRAndBeFiveOrTenLong.IsSatisfiedBy(stringSeven));
           
        }


    }
}