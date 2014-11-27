using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the AccountRejection class.
    /// </summary>
    [TestClass]
    public class AccountRejection_Tests
    {
        /// <summary>
        /// Make sure valid reasons can be set.
        /// </summary>
        [TestMethod]
        public void ValidReason_Test()
        {
            var validReasons = new string[] {
                "I don't know this person.",
                "User does not have clearance to join this group.",
                "Registration contains invalid information.",
                "This person is an evildoer!"
            };

            var accountRejection = new AccountRejection();
            TestHelpers.AssignValidValuesToProperty_TestHelper(accountRejection, validReasons, x => x.Reason);
        }

        /// <summary>
        /// Make sure that white space is correctly removed from ends of reasons.
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnReason_Test()
        {
            var expectedValue = "This is my rejection reason. It is a very interesting reason.";
            var testValues = new string[]
            {
                " This is my rejection reason. It is a very interesting reason. ",
                " This is my rejection reason. It is a very interesting reason.",
                "This is my rejection reason. It is a very interesting reason. ",
                "  This is my rejection reason. It is a very interesting reason. ",
                "This is my rejection reason. It is a very interesting reason." + Environment.NewLine + Environment.NewLine
            };

            foreach (var testValue in testValues)
            {
                var accountRejection = new AccountRejection(){
                    Reason = testValue
                };

                Assert.AreEqual(expectedValue, accountRejection.Reason);
            }
        }

        /// <summary>
        /// Make sure an exception is thrown if a blank reason is passed
        /// </summary>
        [TestMethod]
        public void BlankReasonException_Test()
        {
            var testStrings = new string[] {
                string.Empty,
                "",
                "      ",
                Environment.NewLine
            };

            foreach (var test in testStrings)
            {
                try
                {
                    var accountRejection = new AccountRejection
                    {
                        Reason = test
                    };

                    Assert.Fail("Exception not thrown!");
                }
                catch (ArgumentException) { }
            }
        }

        /// <summary>
        /// Make sure an exception is thrown if a null reason is passed
        /// </summary>
        [TestMethod]
        public void NullReasonException_Test()
        {
            try
            {
                var accountRejection = new AccountRejection
                {
                    Reason = null
                };

                Assert.Fail("Exception not thrown!");
            }
            catch (ArgumentNullException) { }
        }

        /// <summary>
        /// Makes sure that RejectorRole can be set without exception.
        /// </summary>
        [TestMethod]
        public void SetRejectorRole_Test()
        {
            var accountRejection = new AccountRejection();

            foreach (Account.Roles role in Enum.GetValues(typeof(Account.Roles)))
            {
                accountRejection.RejectorRole = role;
            }
        }

        /// <summary>
        /// Makes sure the Account role property can be set.
        /// </summary>
        [TestMethod]
        public void SetAccount_Test()
        {
            var testAccount = new Account();

            var accountRejection = new AccountRejection
            {
                Account = testAccount
            };

            Assert.IsNotNull(accountRejection.Account);
        }

        /// <summary>
        /// Makes sure a rejector can be assigned to this AccountRejection.
        /// </summary>
        [TestMethod]
        public void SetRejector_Test()
        {
            var testRejector = new User();

            var accountRejection = new AccountRejection
            {
                Rejector = testRejector
            };

            Assert.IsNotNull(accountRejection.Rejector);
        }
    }
}
