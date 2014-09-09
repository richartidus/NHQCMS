using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Unit tests for the Membership model
    /// </summary>
    [TestClass]
    public class Membership_Tests
    {
        /// <summary>
        /// Ensure that Membership is constructed with name
        /// </summary>
        [TestMethod]
        public void MembershipConstructorTest()
        {
            var membershipName = "PfP";

            var membership = new Membership(membershipName);
            Assert.AreEqual(membershipName, membership.Name);
        }

        /// <summary>
        /// Make sure valid names are set on memberships
        /// </summary>
        [TestMethod]
        public void SetMembershipName_Test()
        {
            var membershipNames = new string[] { "EAPC", "PfP" };
            var membership = new Membership("Test");
            TestHelpers.AssignValidValuesToProperty_TestHelper(membership, membershipNames, x => x.Name);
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
                var membership = new Membership(testValue);
                Assert.AreEqual(expectedValue, membership.Name);
            }
        }
    }
}
