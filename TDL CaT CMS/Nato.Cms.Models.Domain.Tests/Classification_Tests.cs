using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the Classification model
    /// </summary>
    [TestClass]
    public class Classification_Tests
    {
        /// <summary>
        /// Makes sure the constructor correctly sets values
        /// </summary>
        [TestMethod]
        public void ClassificationConstructor_Test()
        {
            var expectedName = "Unclassified";
            var expectedTransmissible = true;

            var classification = new Classification(expectedName, expectedTransmissible);

            Assert.AreEqual(expectedName, classification.Name);
            Assert.AreEqual(expectedTransmissible, classification.InternetTransmissible);
        }

        /// <summary>
        /// Make sure blank names throw an exception
        /// </summary>
        [TestMethod]
        public void InvalidName_Test()
        {
            var invalidNames = new[] { string.Empty, string.Empty };

            foreach (var name in invalidNames)
            {
                try
                {
                    var classification = new Classification(name, false);
                    Assert.Fail("Exception not thrown!");
                }
                catch (ArgumentException)
                {
                }
            }
        }

        /// <summary>
        /// Makes sure the Name property can be changed
        /// </summary>
        [TestMethod]
        public void SetName_Test()
        {
            var expectedNewName = "Classified";

            var classification = new Classification("Unclassified", false);
            classification.Name = expectedNewName;

            Assert.AreEqual(expectedNewName, classification.Name);
        }

        /// <summary>
        /// Makes sure the InternetTransmissible property can be changed
        /// </summary>
        [TestMethod]
        public void SetInternetTransmissible_Test()
        {
            var expectedNewTransmissible = true;

            var classification = new Classification("Unclassified", false);
            classification.InternetTransmissible = expectedNewTransmissible;

            Assert.AreEqual(expectedNewTransmissible, classification.InternetTransmissible);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Name property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnName_Test()
        {
            var expectedValue = "Unclassified";
            var untrimmedValues = new[]
            {
                " Unclassified", 
                "Unclassified ", 
                " Unclassified ", 
                "   Unclassified  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var classification = new Classification("Test", false);
                classification.Name = untrimmedValue;
                Assert.AreEqual(expectedValue, classification.Name);
            }
        }
    }
}
