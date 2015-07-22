using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Common.Tests
{
    /// <summary>
    /// Tests for extension methods to string
    /// </summary>
    [TestClass]
    public class StringExtensions_Tests
    {
        /// <summary>
        /// Tests if the contains extension works with up and lower case values
        /// </summary>
        [TestMethod]
        public void ContainsExtensionLowerCase_Test()
        {
            var sourceString = "Internet Of Things";

            var goodValues= new string[]
            {
                "INTERNET",
                "Things",
                "ThIngS",
                "of"
            };

            foreach (var value in goodValues)
            {
                    Assert.IsTrue(sourceString.Contains(value,StringComparison.OrdinalIgnoreCase));
            }

            Assert.IsFalse(sourceString.Contains("Lolz", StringComparison.OrdinalIgnoreCase));

        }

        /// <summary>
        /// Ensures the IsWhiteSpace method returns true for strings which are not null and contain whitespace.
        /// </summary>
        [TestMethod]
        public void IsWhiteSpace_WithWhiteSpace_Test()
        {
            var testValues = new[]
            {
                " ",
                "\n",
                "      ",
                "\t",
                "\n\t  \n\n \r\n"
            };

            foreach (var testValue in testValues)
            {
                Assert.IsTrue(testValue.IsWhiteSpace());
            }
        }

        /// <summary>
        /// Ensures that IsWhiteSpace returns false if a string is not null and does not contain whitespace.
        /// </summary>
        [TestMethod]
        public void IsWhiteSpace_WithoutWhiteSpace_Test()
        {
            var testValues = new[]
            {
                "This should be allowed.",
                " Should also be allowed. ",
                "Should",
                "be, ",
                " good."
            };

            foreach (var testValue in testValues)
            {
                Assert.IsFalse(testValue.IsWhiteSpace());
            }
        }

        /// <summary>
        /// Ensures that IsWhiteSpace returns true if a string is null.
        /// </summary>
        [TestMethod]
        public void IsWhiteSpace_Null_Test()
        {
            const string NULL_STRING = null;
            Assert.IsFalse(NULL_STRING.IsWhiteSpace());
        }
    }
}
