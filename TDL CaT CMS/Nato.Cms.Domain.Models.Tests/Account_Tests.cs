using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the Account domain object.
    /// </summary>
    [TestClass]
    public class Account_Tests
    {
        /// <summary>
        /// Make sure the User property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetUser_Test()
        {
            var testUser = new User { FirstName = "Test", LastName = "User" };

            var account = new Account();

            account.User = testUser;

            Assert.AreEqual(testUser.FirstName, account.User.FirstName);
            Assert.AreEqual(testUser.LastName, account.User.LastName);
        }

        /// <summary>
        /// Make sure the Group property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetGroup_Test()
        {
            var testGroup = new CapabilityTeam("TestGroup");

            var account = new Account();

            account.Group = testGroup;

            Assert.AreEqual(testGroup.Name, account.Group.Name);
        }

        /// <summary>
        /// Make sure the Role property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetRole_Test()
        {
            var account = new Account();
            var role = Role.NatoUser;

            account.Role = role;

            Assert.AreEqual(role, account.Role);
        }

        /// <summary>
        /// Ensures that the RequestReason property throws if an invalid value is passed in.
        /// </summary>
        [TestMethod]
        public void RequestReasonInvalidThrows_Test()
        {
            var invalidValues = new[]
            {
                " ",
                "\t",
                "\n",
                " \t \n \r "
            };

            // RequestReason can only be set on accounts awaiting approval/activation.
            var account = GetAccountAwaitingApproval();

            foreach (var invalidValue in invalidValues)
            {
                try
                {
                    account.RequestReason = invalidValue;
                    Assert.Fail("ArgumentException not thrown.");
                }
                catch (ArgumentException)
                {
                }

                // Expected exception
            }
        }

        /// <summary>
        /// Ensures the request reason property does not throw if the passed value is valid.
        /// </summary>
        [TestMethod]
        public void RequestReasonValid_Test()
        {
            var validValues = new[]
            {
                "A valid reason.",
                " Yet another valid reason. ",
                "Still valid.\n"
            };

            // RequestReason can only be set on accounts awaiting approval/activation.
            var account = GetAccountAwaitingApproval();

            foreach (var validValue in validValues)
            {
                account.RequestReason = validValue;
            }
        }

        /// <summary>
        /// Gets an account which has the status of AwaitingApproval.
        /// </summary>
        /// <returns>An account that is awaiting approval.</returns>
        private static Account GetAccountAwaitingApproval()
        {
            return new Account { Status = Account.AccountStatus.AwaitingApproval };
        }
    }
}
