using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the Releasability model
    /// </summary>
    [TestClass]
    public class Releasability_Tests
    {
        /// <summary>
        /// Makes sure the constructor correctly sets values
        /// </summary>
        [TestMethod]
        public void ReleasabilityConstructor_Test()
        {
            var expectedName = "Releasable to EAPC";

            var releasability = new Releasability(expectedName);

            Assert.AreEqual(expectedName, releasability.Name);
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
                    var releasability = new Releasability(name);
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
            var expectedNewName = "Releasable to EAPC";

            var releasability = new Releasability("Releasable to PfP");
            releasability.Name = expectedNewName;

            Assert.AreEqual(expectedNewName, releasability.Name);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Name property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnName_Test()
        {
            var expectedValue = "Releasable to EAPC";
            var untrimmedValues = new[]
            {
                " Releasable to EAPC", 
                "Releasable to EAPC ", 
                " Releasable to EAPC ", 
                "   Releasable to EAPC  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var releasability = new Releasability("Test");
                releasability.Name = untrimmedValue;
                Assert.AreEqual(expectedValue, releasability.Name);
            }
        }
    }
}
