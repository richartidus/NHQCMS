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
        /// A null string for use in tests.
        /// </summary>
        private const string NULL_STRING = null;

        /// <summary>
        /// Tests if the contains extension works with up and lower case values
        /// </summary>
        [TestMethod]
        public void ContainsExtensionLowerCase_Test()
        {
            var sourceString = "Internet Of Things";

            var goodValues = new[]
            {
                "INTERNET", 
                "Things", 
                "ThIngS", 
                "of"
            };

            foreach (var value in goodValues)
            {
                Assert.IsTrue(sourceString.Contains(value, StringComparison.OrdinalIgnoreCase));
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
            Assert.IsFalse(NULL_STRING.IsWhiteSpace());
        }

        /// <summary>
        /// Ensures that TrimIfNotNull returns a trimmed string when a valid string is passed.
        /// </summary>
        [TestMethod]
        public void TrimIfNotNull_TrimmableString_Test()
        {
            const string EXPECTED_VALUE = "Sample value.";

            var untrimmedValues = new[]
            {
                "     Sample value.      ", 
                "\nSample value.", 
                "\r\t\nSample value.\r", 
                "      Sample value."
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                Assert.AreEqual(EXPECTED_VALUE, untrimmedValue.TrimIfNotNull());
            }
        }

        /// <summary>
        /// Ensures that TrimIfNotNull returns null if null is passed in.
        /// </summary>
        [TestMethod]
        public void TrimIfNotNull_NullString_Test()
        {
            Assert.AreEqual(null, NULL_STRING.TrimIfNotNull());
        }
    }
}
