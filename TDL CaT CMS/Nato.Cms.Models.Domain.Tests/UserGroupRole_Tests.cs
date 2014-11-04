using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the UserGroupRole domain object.
    /// </summary>
    [TestClass]
    public class UserGroupRole_Tests
    {
        /// <summary>
        /// Make sure the User property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetUser_Test()
        {
            var testUser = new User { FirstName = "Test", LastName = "User" };

            var userGroupRole = new UserGroupRole();

            userGroupRole.User = testUser;

            Assert.AreEqual(testUser.FirstName, userGroupRole.User.FirstName);
            Assert.AreEqual(testUser.LastName, userGroupRole.User.LastName);
        }

        /// <summary>
        /// Make sure the Group property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetGroup_Test()
        {
            var testGroup = new Group("TestGroup");

            var userGroupRole = new UserGroupRole();

            userGroupRole.Group = testGroup;

            Assert.AreEqual(testGroup.Name, userGroupRole.Group.Name);
        }

        /// <summary>
        /// Make sure the Role property can be correctly set.
        /// </summary>
        [TestMethod]
        public void SetRole_Test()
        {
            var userGroupRole = new UserGroupRole();
            var role = UserGroupRole.Roles.Member;

            userGroupRole.Role = role;

            Assert.AreEqual(role, userGroupRole.Role);
        }
    }
}
