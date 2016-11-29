using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="AccountRoleExtensions"/> class.
    /// </summary>
    [TestClass]
    public class AccountRoleExtensionsTests
    {
        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.Administrator"/> returns
        /// a <see cref="PermissionRole.Administrator"/>.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenAdministrator_ReturnsAdministrator()
        {
            const PermissionRole expectedRole = PermissionRole.Administrator;
            var account = AccountModels.GetValidAccount();
            var accountRole = AccountRole.Administrator;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.GroupManager"/> returns
        /// a <see cref="PermissionRole.GroupManager"/>.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenGroupManager_ReturnsGroupManager()
        {
            const PermissionRole expectedRole = PermissionRole.GroupManager;
            var account = AccountModels.GetValidAccount();
            var accountRole = AccountRole.GroupManager;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.HeadOfDelegation"/> returns
        /// a <see cref="PermissionRole.HeadOfDelegation"/>, if the <see cref="Nation.IsNatoNation"/> is set.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenHeadOfDelegationAndIsNatoNation_ReturnsHeadOfDelegation()
        {
            const PermissionRole expectedRole = PermissionRole.HeadOfDelegation;
            var account = AccountModels.GetValidAccountMock();
            account.Setup(mockAccount => mockAccount.User.Nationality.Communities).Returns(
                new List<Community>() { new Community("Example", "EXC") { IsNatoCommunity = true } });
            var accountRole = AccountRole.HeadOfDelegation;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account.Object));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.HeadOfDelegation"/> returns
        /// a <see cref="PermissionRole.LimitedHeadOfDelegation"/>, if the <see cref="Nation.IsNatoNation"/> is not set.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenHeadOfDelegationAndIsNotNatoNation_ReturnsLimitedHeadOfDelegation()
        {
            const PermissionRole expectedRole = PermissionRole.LimitedHeadOfDelegation;
            var account = AccountModels.GetValidAccountMock();
            account.Setup(mockAccount => mockAccount.User.Nationality.Communities).Returns(
                new List<Community>() { new Community("Example", "EXC") { IsNatoCommunity = false } });
            var accountRole = AccountRole.HeadOfDelegation;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account.Object));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.User"/> returns
        /// a <see cref="PermissionRole.Industry"/>, if the <see cref="User.Status"/> is set to
        /// <see cref="Statuses.Industry"/>.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenIndustryUser_ReturnsIndustry()
        {
            const PermissionRole expectedRole = PermissionRole.Industry;
            var user = UserModels.GetValidUser(1);
            user.Status = Statuses.Industry;

            var account = AccountModels.GetValidAccountMock();
            account.Setup(mockAccount => mockAccount.User).Returns(user);
            var accountRole = AccountRole.User;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account.Object));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.User"/> returns
        /// a <see cref="PermissionRole.User"/>, if the <see cref="Nation.IsNatoNation"/> is set.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenNationalNatoNationUser_ReturnsUser()
        {
            const PermissionRole expectedRole = PermissionRole.User;
            var account = AccountModels.GetValidAccountMock();
            account.Setup(mockAccount => mockAccount.User.Nationality.Communities).Returns(
                new List<Community>() { new Community("Example", "EXC") { IsNatoCommunity = true } });
            var accountRole = AccountRole.User;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account.Object));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.User"/> returns
        /// a <see cref="PermissionRole.LimitedUser"/>, if the <see cref="Nation.IsNatoNation"/> is not set.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenNationalNotNatoNation_ReturnsLimitedUser()
        {
            const PermissionRole expectedRole = PermissionRole.LimitedUser;
            var account = AccountModels.GetValidAccountMock();
            account.Setup(mockAccount => mockAccount.User.Nationality.Communities).Returns(
                new List<Community>() { new Community("Example", "EXC") { IsNatoCommunity = false } });
            var accountRole = AccountRole.User;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account.Object));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AccountRole.Chairperson"/> returns
        /// a <see cref="PermissionRole.Chairperson"/>.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenChairperson_ReturnsChairperson()
        {
            const PermissionRole expectedRole = PermissionRole.Chairperson;
            var account = AccountModels.GetValidAccount();
            var accountRole = AccountRole.Chairperson;

            Assert.AreEqual(expectedRole, accountRole.AccountPermissionRole(account));
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.Chairperson"/> is considered
        /// an additional role.
        /// </summary>
        [TestMethod]
        public void IsAdditionalRole_GivenChairPerson_ReturnsTrue()
        {
            Assert.IsTrue(AccountRole.Chairperson.IsAdditionalRole());
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.Administrator"/> is not considered
        /// an additional role.
        /// </summary>
        [TestMethod]
        public void IsAdditionalRole_GivenAdministrator_ReturnsFalse()
        {
            Assert.IsFalse(AccountRole.Administrator.IsAdditionalRole());
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.GroupManager"/> is not considered
        /// an additional role.
        /// </summary>
        [TestMethod]
        public void IsAdditionalRole_GivenGroupManager_ReturnsFalse()
        {
            Assert.IsFalse(AccountRole.GroupManager.IsAdditionalRole());
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.HeadOfDelegation"/> is not considered
        /// an additional role.
        /// </summary>
        [TestMethod]
        public void IsAdditionalRole_GivenHeadOfDelegation_ReturnsFalse()
        {
            Assert.IsFalse(AccountRole.HeadOfDelegation.IsAdditionalRole());
        }

        /// <summary>
        /// Ensures that <see cref="AccountRole.User"/> is not considered
        /// an additional role.
        /// </summary>
        [TestMethod]
        public void IsAdditionalRole_GivenUser_ReturnsFalse()
        {
            Assert.IsFalse(AccountRole.User.IsAdditionalRole());
        }
    }
}
