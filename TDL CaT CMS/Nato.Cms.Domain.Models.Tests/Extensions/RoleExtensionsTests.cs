using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Class tests for the <see cref="AccountRole"/> enum.
    /// </summary>
    [TestClass]
    public class RoleExtensionsTests
    {
        /// <summary>
        /// Ensures that <see cref="AccountRole.HeadOfDelegation"/> role returns true
        /// when the <see cref="RoleExtensions.IsHeadOfDelegation(AccountRole)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenRoleHeadOfDelegation_ReturnsTrue()
        {
            var role = AccountRole.HeadOfDelegation;
            Assert.IsTrue(role.IsHeadOfDelegation());
        }

        /// <summary>
        /// Ensures that a value other than <see cref="AccountRole.HeadOfDelegation"/> or <see cref="AccountRole.LimitedHeadOfDelegation"/> role returns false
        /// when the <see cref="RoleExtensions.IsHeadOfDelegation(AccountRole)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenRoleNoHeadOfDelegation_ReturnsFalse()
        {
            var role = AccountRole.User;
            Assert.IsFalse(role.IsHeadOfDelegation());
        }
    }
}
