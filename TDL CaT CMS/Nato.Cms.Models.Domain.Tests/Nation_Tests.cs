using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains unit tests for the nation model class
    /// </summary>
    [TestClass]
    public class Nation_Tests:ParticipatingEntity_TestsBase<Nation>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public Nation_Tests()
            : base
                (
                    new ParticipatingEntitySpecifiction<Nation>()
                    {
                        PartcipatingEntityExampleFactoryMethod = () => new Nation("Portugal"),
                        ValidNameExamples = new []{ "United States", "United Kingdom", "Germany", "France", "The United States Of America"},
                        InvalidNameExamples = new[] { "!UnitedStates", "", " ", "1United Kingdom", "United>Kingdom", "United Kingdom)" },
                        ValidAbbreviationExamples = new[] { "USA", "GBR", "TUR", "POL" },
                        InvalidAbbreviationExamples = new[]
                        {
                            "!US", "US@", "U1K", "U K", " U ", "gBr", "gbr", //Invalid characters
                            "US", "USAA", "U", "GBRWER" //lengths are incorrect
                        },
                    }
            )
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
            var shortAbbreviations = new string[] { "US", "UK", "DA", "IT" };
            var nation = new Nation("Test");
            TestHelpers.AssignValidValuesToProperty_TestHelper(nation, shortAbbreviations, x => x.ShortAbbreviation);
        }

        /// <summary>
        /// Ensure setting incorrect short abbreviation length throws exception
        /// </summary>
        [TestMethod]
        public void InvalidShortAbbreviationLength_Test()
        {
            var invalidShortAbbreviations = new string[] { "U", "K", "GBR", "USA" };
            var nation = new Nation("Test");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException,string>(nation, invalidShortAbbreviations, x => nation.ShortAbbreviation);
        }

        /// <summary>
        /// Ensure setting illegal characters for short abbreviation fails 
        /// </summary>
        [TestMethod]
        public void IllgealCharactersShortAbbreviation_Test()
        {
            var invalidShortAbbreviations = new string[] { "U!", " K", "uk", "uK", "1K" };
            var nation = new Nation("Test");
            TestHelpers.AssignInvalidValuesToProperty_TestHelper<Nation, ArgumentException,string>(nation, invalidShortAbbreviations, x => x.ShortAbbreviation);
        }

        /// <summary>
        /// Ensures leading and trailing white space is trimmed from a short abbreviation
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnShortAbbreviationSet_Test()
        {
            var expectedValue = "US";
            var untrimmedValues = new string[]
                {
                    " US",
                    "US ",
                    " US ",
                    "   US  "
                };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var nation = new Nation("United States");
                nation.ShortAbbreviation = untrimmedValue;
                Assert.AreEqual(expectedValue,nation.ShortAbbreviation);
            }
        }

        /// <summary>
        /// Make sure that a community can be correctly assigned to the nation
        /// </summary>
        [TestMethod]
        public void SetCommunity_Test()
        {
            var nation = new Nation("Test");
            var community = new Community("EAPC");

            nation.Community = community;

            Assert.AreEqual(community.Name, nation.Community.Name);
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
    }
}
