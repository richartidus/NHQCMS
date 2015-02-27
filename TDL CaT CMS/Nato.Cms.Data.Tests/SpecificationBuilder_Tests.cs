using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Data.Tests
{
    /// <summary>
    /// Tests for the <see cref="SpecificationBuilder"/> class
    /// </summary>
    [TestClass]
    public class SpecificationBuilder_Tests
    {
        /// <summary>
        /// Ensure expression constructor argument is used for specification
        /// </summary>
        [TestMethod]
        public void SpecificationBuilderConstructor_ExpressionSupplied_Test()
        {
            var specificationBuilder = new SpecificationBuilder<int>(i => i <= 10);
            
            var lessThanTenSpecifcation = specificationBuilder.ToSpecification();
            Assert.IsTrue(lessThanTenSpecifcation.IsSatisfiedBy(9));
        }

        /// <summary>
        /// Simple test to ensure And functionality for Specification works
        /// </summary>
        [TestMethod]
        public void BuildSimpleAndSpecificationWithBuilder_Test()
        {
            var specificationBuilder = new SpecificationBuilder<string>(s => s.Length == 10);
            specificationBuilder.AddAnd(s => s[0] == 'S');
        
            var stringLengthTenAndBeginsWithS = specificationBuilder.ToSpecification();

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";

            Assert.IsTrue(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsFalse(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringTwo));
        }

        /// <summary>
        /// Simple test to ensure Or functionality for Specification works
        /// </summary>
        [TestMethod]
        public void BuildSimpleOrSpecificationWithBuilder_Test()
        {
            var specificationBuilder = new SpecificationBuilder<string>(s => s.Length == 10);
            specificationBuilder.AddOr(s => s[0] == 'S');

            var stringLengthTenOrBeginsWithS = specificationBuilder.ToSpecification();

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
        /// Ensure the builder can handle calls to AddAnd when the parameterless constructor was called
        /// </summary>
        [TestMethod]
        public void CallingAddAndAfterParameterlessConstructorNoError_TesT()
        {
            var specificationBuilder = new SpecificationBuilder<string>();
            specificationBuilder.AddAnd(s => s.Length == 10);
            specificationBuilder.AddAnd(s => s[0] == 'S');

            var stringLengthTenAndBeginsWithS = specificationBuilder.ToSpecification();

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";

            Assert.IsTrue(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsFalse(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringTwo));
        }

        /// <summary>
        /// Ensure the builder can handle calls to AddOr when the parameterless constructor was called
        /// </summary>
        [TestMethod]
        public void CallingAddOrAfterParameterlessConstructorNoError_TesT()
        {
            var specificationBuilder = new SpecificationBuilder<string>();
            specificationBuilder.AddOr(s => s.Length == 10);
            specificationBuilder.AddOr(s => s[0] == 'S');

            var stringLengthTenOrBeginsWithS = specificationBuilder.ToSpecification();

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
            var specificationBuilder = new SpecificationBuilder<string>(s => s[0] == 'S');
            specificationBuilder.AddOr(s => s[0] == 'R');
            specificationBuilder.AddAnd(s => s.Length == 10);

            var stringMustBeginWithSOrRAndBeLengthTenTen = specificationBuilder.ToSpecification();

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
        /// Simple test to ensure And functionality for Specification works
        /// </summary>
        [TestMethod]
        public void BuildSpecificationWithAddAndOverload_Test()
        {
            var specificationBuilder = new SpecificationBuilder<string>(s => s.Length == 10);
            specificationBuilder.AddAnd(new Specification<string>(s => s[0] == 'S'));

            var stringLengthTenAndBeginsWithS = specificationBuilder.ToSpecification();

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";

            Assert.IsTrue(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsFalse(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringTwo));
        }

        /// <summary>
        /// Simple test to ensure Or functionality for Specification works
        /// </summary>
        [TestMethod]
        public void BuildSpecificationWithAddOrOverload_Test()
        {
            var specificationBuilder = new SpecificationBuilder<string>(s => s.Length == 10);
            specificationBuilder.AddOr(new Specification<string>(s=> s[0] == 'S'));

            var stringLengthTenOrBeginsWithS = specificationBuilder.ToSpecification();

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
        /// Ensure the builder can handle calls to AddAnd when the parameterless constructor was called
        /// </summary>
        [TestMethod]
        public void CallingAddAndOverloadWhenParameterlessConstructorNoError_TesT()
        {
            var specificationBuilder = new SpecificationBuilder<string>();
            specificationBuilder.AddAnd(new Specification<string>(s => s.Length == 10));
            specificationBuilder.AddAnd(new Specification<string>(s => s[0] == 'S'));

            var stringLengthTenAndBeginsWithS = specificationBuilder.ToSpecification();

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";

            Assert.IsTrue(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsFalse(stringLengthTenAndBeginsWithS.IsSatisfiedBy(testStringTwo));
        }

        /// <summary>
        /// Ensure the builder can handle calls to AddOr when the parameterless constructor was called
        /// </summary>
        [TestMethod]
        public void CallingAddOrOverloadAfterParameterlessConstructorNoError_TesT()
        {
            var specificationBuilder = new SpecificationBuilder<string>();
            specificationBuilder.AddOr(new Specification<string>(s => s.Length == 10));
            specificationBuilder.AddOr(new Specification<string>(s => s[0] == 'S'));

            var stringLengthTenOrBeginsWithS = specificationBuilder.ToSpecification();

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
        /// Ensure lambda and specifications can be supplied to the builder to build a new specification
        /// </summary>
        [TestMethod]
        public void MixingAddSpecificationAndExpressionMethodCalls_Test()
        {
            var specificationBuilder = new SpecificationBuilder<string>();
            specificationBuilder.AddOr(s => s.Length == 10);
            specificationBuilder.AddOr(new Specification<string>(s => s[0] == 'S'));

            var stringLengthTenOrBeginsWithS = specificationBuilder.ToSpecification();

            var testStringOne = "SteakTasty";
            var testStringTwo = "WigsRNasty";
            var testStringThree = "S";
            var testStringFour = "C";

            Assert.IsTrue(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringOne));
            Assert.IsTrue(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringTwo));
            Assert.IsTrue(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringThree));
            Assert.IsFalse(stringLengthTenOrBeginsWithS.IsSatisfiedBy(testStringFour));
        }



    }
}
