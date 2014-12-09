using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the NatoRankTitle domain object
    /// </summary>
    [TestClass]
    public class NatoRankTitle_Tests
    {
        /// <summary>
        /// Make sure invalid Ranks or Titles cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidNatoRankTitle_Test()
        {
            var invalidValues = new string[]
            {
                "OR-1!",
                "OR 2",
                "Mr.",
                "Prof.",
                "B 1"
            };

            foreach (var value in invalidValues)
            {
                try
                {
                    var natoRankTitle = new NatoRankTitle() { Name = value };
                    Assert.Fail("Exception not thrown on rank: " + value);
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Makes sure valid ranks can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidNatoRankTitle_Test()
        {
            var validValues = new string[]
            {
                "Mr",
                "Mrs",
                "OR-1",
                "OR-5",
                "OR-8",
                "WO",
                "B1",
                "A7"
            };

            foreach (var value in validValues)
            {
                var natoRankTitle = new NatoRankTitle() { Name = value };
                Assert.AreEqual(value, natoRankTitle.Name);
            }
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the NatoRankTitle property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnNatoRankTitle_Test()
        {
            var expectedValue = "OR-1";
            var untrimmedValues = new string[]
                {
                    " OR-1",
                    "OR-1 ",
                    " OR-1 ",
                    "   OR-1  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var natoRankTitle = new NatoRankTitle() { Name = untrimmedValue };
                Assert.AreEqual(expectedValue, natoRankTitle.Name);
            }
        }

        /// <summary>
        /// Makes sure the RankOrTitle property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetRankOrTitle_Test()
        {
            var expectedValue = NatoRankTitle.RankTitle.Title;

            var natoRankTitle = new NatoRankTitle { RankOrTitle = expectedValue };

            Assert.AreEqual(expectedValue, natoRankTitle.RankOrTitle);
        }
    }
}
