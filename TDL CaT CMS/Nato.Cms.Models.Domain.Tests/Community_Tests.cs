using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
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
            var communityName = "PfP";

            var community = new Community(communityName);
            Assert.AreEqual(communityName, community.Name);
        }

        /// <summary>
        /// Make sure valid names are set on communities
        /// </summary>
        [TestMethod]
        public void SetCommunityName_Test()
        {
            var communityNames = new string[] { "EAPC", "PfP" };
            var community = new Community("Test");
            TestHelpers.AssignValidValuesToProperty_TestHelper(community, communityNames, x => x.Name);
        }

        /// <summary>
        /// Make sure that white space is correctly removed from ends of name
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnNameSet_Test()
        {
            var expectedValue = "EAPC";
            var testValues = new string[]
            {
                " EAPC ",
                " EAPC",
                "EAPC ",
                "  EAPC "
            };

            foreach (var testValue in testValues)
            {
                var community = new Community(testValue);
                Assert.AreEqual(expectedValue, community.Name);
            }
        }

        /// <summary>
        /// Make sure an exception is thrown if a blank name is passed
        /// </summary>
        [TestMethod]
        public void BlankNameException_Test()
        {
            var testStrings = new string[]{
                string.Empty,
                "",
                "      "
            };

            foreach (var test in testStrings)
            {
                try
                {
                    var community = new Community(test);
                    Assert.Fail("Exception not thrown!");
                }
                catch (ArgumentException) { }
            }
        }
    }
}
