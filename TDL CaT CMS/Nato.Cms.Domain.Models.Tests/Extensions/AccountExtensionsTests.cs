using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Class tests for the <see cref="Account"/> class.
    /// </summary>
    [TestClass]
    public class AccountExtensionsTests
    {
        /// <summary>
        /// Ensures that if an account has the <see cref="Role.NatoHeadOfDelegation"/> role returns true
        /// when the <see cref="AccountExtensions.IsHeadOfDelegation(Account)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenAccountWithHeadOfDelegation_ReturnsTrue()
        {
            var account = AccountModels.GetValidAccount(Role.NatoHeadOfDelegation);
            Assert.IsTrue(account.IsHeadOfDelegation());
        }

        /// <summary>
        /// Ensures that if an account has the <see cref="Role.LimitedHeadOfDelegation"/> role returns true
        /// When the <see cref="AccountExtensions.IsHeadOfDelegation(Account)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenAccountWithLimitedHeadOfDelegation_ReturnsTrue()
        {
            var account = AccountModels.GetValidAccount(Role.LimitedHeadOfDelegation);
            Assert.IsTrue(account.IsHeadOfDelegation());
        }

        /// <summary>
        /// Ensures that if an account does not have the <see cref="Role.NatoHeadOfDelegation"/> or <see cref="Role.LimitedHeadOfDelegation"/>
        /// roles returns false when the <see cref="AccountExtensions.IsHeadOfDelegation(Account)"/> method is called.
        /// </summary>
        [TestMethod]
        public void IsHeadOfDelegation_GivenAccountWithNoHeadOfDelegation_ReturnsFalse()
        {
            var account = AccountModels.GetValidAccount(Role.NatoUser);
            Assert.IsFalse(account.IsHeadOfDelegation());
        }
    }
}
