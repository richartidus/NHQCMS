using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the Community model
    /// </summary>
    [TestClass]
    public class Community_Tests
    {
        /// <summary>
        /// Ensure that Community is constructed with name
        /// </summary>
        [TestMethod]
        public void CommunityConstructorTest()
        {
            const string COMMUNITY_NAME = "Partnership for Peace";
            const string COMMUNITY_ABBREVIATION = "PfP";

            var community = new Community(COMMUNITY_NAME, COMMUNITY_ABBREVIATION);

            Assert.AreEqual(COMMUNITY_NAME, community.Name);
            Assert.AreEqual(COMMUNITY_ABBREVIATION, community.Abbreviation);
        }

        /// <summary>
        /// Make sure valid names are set on communities
        /// </summary>
        [TestMethod]
        public void SetCommunityName_Test()
        {
            var communityNames = new[] { "European Atlantic Partnership Council", "Partnership for Peace" };
            var community = new Community("Test", "Abbrev");
            TestHelpers.AssignValidValuesToProperty_TestHelper(community, communityNames, x => x.Name);
        }

        /// <summary>
        /// Make sure that white space is correctly removed from ends of name
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnNameSet_Test()
        {
            var expectedValue = "EAPC";
            var testValues = new[]
            {
                " EAPC ",
                " EAPC",
                "EAPC ",
                "  EAPC "
            };

            foreach (var testValue in testValues)
            {
                var community = new Community(testValue, "Abbrev");
                Assert.AreEqual(expectedValue, community.Name);
            }
        }

        /// <summary>
        /// Make sure an exception is thrown if a blank name is passed
        /// </summary>
        [TestMethod]
        public void BlankNameException_Test()
        {
            var testStrings = new[]
            {
                string.Empty,
                string.Empty,
                "      "
            };

            foreach (var test in testStrings)
            {
                try
                {
                    var community = new Community(test, "Abbrev");
                    Assert.Fail("Exception not thrown!");
                }
                catch (ArgumentException)
                {
                }
            }
        }

        /// <summary>
        /// Make sure valid abbreviations are set on communities.
        /// </summary>
        [TestMethod]
        public void SetCommunityAbbreviation_Test()
        {
            var communityAbbreviations = new[] { "EAPC", "PfP" };
            var community = new Community("Test", "Abbrev");
            TestHelpers.AssignValidValuesToProperty_TestHelper(community, communityAbbreviations, x => x.Abbreviation);
        }

        /// <summary>
        /// Make sure that white space is correctly removed from ends of abbreviations.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAbbreviationSet_Test()
        {
            const string EXPECTED_ABBREVIATION = "EAPC";
            var testValues = new[]
            {
                " EAPC ",
                " EAPC",
                "EAPC ",
                "  EAPC "
            };

            foreach (var testValue in testValues)
            {
                var community = new Community("Name", testValue);
                Assert.AreEqual(EXPECTED_ABBREVIATION, community.Abbreviation);
            }
        }

        /// <summary>
        /// Make sure an exception is thrown if the abbreviation is too long.
        /// </summary>
        [TestMethod]
        public void AbbreviationLengthException_Test()
        {
            var invalidAbbreviations = new[]
            {
                "Far Too Long",
                "TOOOOOO LONG",
                "Wayyyyyyyy to long.",
                "AB"
            };

            foreach (var test in invalidAbbreviations)
            {
                try
                {
                    var community = new Community("Name", test);
                    Assert.Fail("Exception not thrown.");
                }
                catch (ArgumentException)
                {
                }

                // This exception is expected.
            }
        }

        /// <summary>
        /// Make sure an exception is thrown if a blank abbreviation is passed.
        /// </summary>
        [TestMethod]
        public void BlankAbbreviationException_Test()
        {
            var emptyStrings = new[]
            {
                string.Empty,
                string.Empty,
                "      "
            };

            foreach (var test in emptyStrings)
            {
                try
                {
                    var community = new Community("Name", test);
                    Assert.Fail("Exception not thrown.");
                }
                catch (ArgumentException)
                {
                }

                // This exception is expected.
            }
        }
    }
}
