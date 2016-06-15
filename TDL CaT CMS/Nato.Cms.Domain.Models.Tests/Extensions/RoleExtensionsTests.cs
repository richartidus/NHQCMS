using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Class tests for the <see cref="Role"/> enum.
    /// </summary>
    [TestClass]
    public class RoleExtensionsTests
    {
        /// <summary>
        /// Ensures that <see cref="Role.NatoHeadOfDelegation"/> role returns true
        /// when the <see cref="RoleExtensions.IsHeadOfDelegation(Role)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenRoleHeadOfDelegation_ReturnsTrue()
        {
            var role = Role.NatoHeadOfDelegation;
            Assert.IsTrue(role.IsHeadOfDelegation());
        }

        /// <summary>
        /// Ensures that <see cref="Role.LimitedHeadOfDelegation"/> role returns true
        /// when the <see cref="RoleExtensions.IsHeadOfDelegation(Role)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenRoleLimitedHeadOfDelegation_ReturnsTrue()
        {
            var role = Role.LimitedHeadOfDelegation;
            Assert.IsTrue(role.IsHeadOfDelegation());
        }

        /// <summary>
        /// Ensures that a value other than <see cref="Role.NatoHeadOfDelegation"/> or <see cref="Role.LimitedHeadOfDelegation"/> role returns false
        /// when the <see cref="RoleExtensions.IsHeadOfDelegation(Role)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenRoleNoHeadOfDelegation_ReturnsFalse()
        {
            var role = Role.NatoUser;
            Assert.IsFalse(role.IsHeadOfDelegation());
        }
    }
}
