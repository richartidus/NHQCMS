using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the Service model
    /// </summary>
    [TestClass]
    public class Service_Tests
    {
        /// <summary>
        /// Make sure invalid services cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidService_Test()
        {
            var invalidValues = new string[]
            {
                "Army!",
                "Coast_Guard",
                "£g094au094",
                "Air.Force",
                "Marine3"
            };

            foreach (var value in invalidValues)
            {
                try
                {
                    var service = new Service() { Name = value };
                    Assert.Fail("Exception not thrown on service: " + value);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Makes sure valid services can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidService_Test()
        {
            var validValues = new string[]
            {
                "Army",
                "Navy",
                "Air Force",
                "Marines",
                "Coast Guard",
                "Civilian"
            };

            foreach (var value in validValues)
            {
                var service = new Service() { Name = value };
                Assert.AreEqual(value, service.Name);
            }
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the NatoRankTitle property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnService_Test()
        {
            var expectedValue = "Air Force";
            var untrimmedValues = new string[]
                {
                    " Air Force",
                    "Air Force ",
                    " Air Force ",
                    "   Air Force  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var service = new Service() { Name = untrimmedValue };
                Assert.AreEqual(expectedValue, service.Name);
            }
        }
    }
}
