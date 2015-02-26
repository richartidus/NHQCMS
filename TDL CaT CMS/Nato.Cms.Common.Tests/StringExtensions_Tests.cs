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
    }
}
