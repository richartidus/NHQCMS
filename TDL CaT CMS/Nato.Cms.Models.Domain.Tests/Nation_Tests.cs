using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains unit tests for the nation model class
    /// </summary>
    [TestClass]
    public class Nation_Tests : DocumentOwner_TestsBase<Nation>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public Nation_Tests()
            : base
                (
                new DocumentOwnerSpecification<Nation>()
                {
                    NatoWorkingStructureExampleFactoryMethod = () => new Nation("Portugal"),
                    ValidNameExamples =
                        new[] { "United States", "United Kingdom", "Germany", "France", "The United States Of America" },
                    InvalidNameExamples =
                        new[]
                        {
                            "!UnitedStates",
                            string.Empty,
                            " ",
                            "1United Kingdom",
                            "United>Kingdom",
                            "United Kingdom)"
                        },
                    ValidAbbreviationExamples = new[] { "USA", "GBR", "TUR", "POL" },
                    InvalidAbbreviationExamples = new[]
                    {
                        "!US",
                        "US@",
                        "U1K",
                        "U K",
                        " U ",
                        "gBr",
                        "gbr", // Invalid characters
                        "US",
                        "USAA",
                        "U",
                        "GBRWER" // lengths are incorrect
                    }
                })
        {
        }

        /// <summary>
        /// Ensure that Nation is constructed with name
        /// </summary>
        [TestMethod]
        public void NationConstructorTest()
        {
            var nationName = "United Kingdom";

            var nation = new Nation(nationName);

            Assert.AreEqual(nationName, nation.Name);
        }

        /// <summary>
        /// Ensure that valid short abbreviations pass validation
        /// </summary>
        [TestMethod]
        public void SetShortAbbreviation_Test()
        {
            var shortAbbreviations = new[] { "US", "UK", "DA", "IT" };
            var nation = new Nation("Test");
            TestHelpers.AssignValidValuesToProperty_TestHelper(nation, shortAbbreviations, x => x.ShortAbbreviation);
        }

        /// <summary>
        /// Ensure setting incorrect short abbreviation length throws exception
        /// </summary>
        [TestMethod]
        public void InvalidShortAbbreviationLength_Test()
        {
            var invalidShortAbbreviations = new[] { "U", "K", "GBR", "USA" };
            var nation = new Nation("Test");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException, string>(
                nation,
                invalidShortAbbreviations,
                x => nation.ShortAbbreviation);
        }

        /// <summary>
        /// Ensure setting illegal characters for short abbreviation fails
        /// </summary>
        [TestMethod]
        public void IllgealCharactersShortAbbreviation_Test()
        {
            var invalidShortAbbreviations = new[] { "U!", " K", "uk", "uK", "1K" };
            var nation = new Nation("Test");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException, string>(
                nation,
                invalidShortAbbreviations,
                x => x.ShortAbbreviation);
        }

        /// <summary>
        /// Ensures leading and trailing white space is trimmed from a short abbreviation
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnShortAbbreviationSet_Test()
        {
            var expectedValue = "US";
            AssertWhiteSpaceTrimmedOnPropertySet_Helper(m => m.ShortAbbreviation, expectedValue);
        }

        /// <summary>
        /// Make sure that a community can be correctly assigned to the nation
        /// </summary>
        [TestMethod]
        public void SetCommunity_Test()
        {
            var nation = new Nation("Test");
            var community = new Community("European Atlantic Partnership Council", "EAPC");

            nation.Communities.Add(community);

            Assert.IsTrue(nation.Communities.Contains(community));
        }

        /// <summary>
        /// Make sure the CommunityId property can be correctly set/retrieved
        /// </summary>
        [TestMethod]
        public void SetCommunityId_Test()
        {
            var communityId = 1;

            var nation = new Nation("Test");
            nation.CommunityId = communityId;

            Assert.AreEqual(communityId, nation.CommunityId);
        }

        /// <summary>
        /// Ensure that the IsInReleasability method in Nation works with a list of <see cref="Community"/>.
        /// </summary>
        [TestMethod]
        public void IsInReleasability_GivenReleasabilities_IsContainedInListOfCommunities()
        {
            var nation = GetNationWithValidCommunity();

            // A Releasability containing the same community as the nation.
            var releasability = new Releasability("Test Releasability")
            {
                Communities = new List<Community>
                {
                    CommunityModels.GetValidCommunity()
                }
            };

            Assert.IsTrue(nation.IsInReleasability(releasability));
        }

        /// <summary>
        /// Check if the Nation is contained in the Nations of the Releasability.
        /// </summary>
        [TestMethod]
        public void IsInReleasability_GivenReleasability_EnsuresThisNationIsContainedWithinReleasability()
        {
            var nation = GetNationWithValidCommunity();

            // Add the nation to the Releasability.
            var releasability = new Releasability("Test Releasability")
            {
                Nations = new List<Nation> { nation }
            };

            Assert.IsTrue(nation.IsInReleasability(releasability));
        }

        /// <summary>
        /// Gets a Nation with a valid community.
        /// </summary>
        /// <returns>Nation with a valid community.</returns>
        private Nation GetNationWithValidCommunity()
        {
            var communities = new List<Community>
            {
                CommunityModels.GetValidCommunity(),
                new Community("Second Community", "DEF")
            };

            var nation = new Nation("Test")
            {
                Communities = communities
            };

            return nation;
        }
    }
}
