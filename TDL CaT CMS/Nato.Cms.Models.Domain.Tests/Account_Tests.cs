using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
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
            var testGroup = new Group("TestGroup");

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
            var role = Account.Roles.Member;

            account.Role = role;

            Assert.AreEqual(role, account.Role);
        }
    }
}
