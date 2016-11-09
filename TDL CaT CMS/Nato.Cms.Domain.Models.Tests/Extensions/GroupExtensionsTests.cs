using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Unit tests for <see cref="GroupExtensions"/>.
    /// </summary>
    [TestClass]
    public class GroupExtensionsTests
    {
        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveHod(Group, Nation)"/> returns
        /// true if there is an active Head of Delegation for the provided Nation in the group.
        /// </summary>
        [TestMethod]
        public void GroupHasActiveHod_ContainsHod_ReturnsTrue()
        {
            var nation = NationModels.GetValidNation();
            var group = GroupModels.GetValidGroup();
            var sampleHodAccount = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            sampleHodAccount.User.Nationality = nation;
            group.Accounts = new[] { sampleHodAccount };

            var groupHasActiveHod = group.HasActiveHeadOfDelegation(nation);
            Assert.IsTrue(groupHasActiveHod);
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveHod(Group, Nation)"/> returns
        /// false if there is not an active Head of Delegation for the provided Nation in the group.
        /// </summary>
        [TestMethod]
        public void GrouphasActiveHod_DoesNotContainHod_ReturnsFalse()
        {
            var nation = NationModels.GetValidNation();
            var group = GroupModels.GetValidGroup();
            var sampleGroupManagerAccount = AccountModels.GetValidAccount(AccountRole.GroupManager);
            sampleGroupManagerAccount.User.Nationality = nation;
            group.Accounts = new[] { sampleGroupManagerAccount };

            var groupHasActiveHod = group.HasActiveHeadOfDelegation(nation);
            Assert.IsFalse(groupHasActiveHod);
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveHod(Group, Nation)"/> returns
        /// false if there is not an active Head of Delegation for the provided Nation in the group.
        /// </summary>
        [TestMethod]
        public void GrouphasActiveHod_ContainsHodOfDifferentNation_ReturnsFalse()
        {
            var nation = NationModels.GetValidNation();
            var group = GroupModels.GetValidGroup();
            var sampleHodAccount = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation);
            sampleHodAccount.Setup(account => account.User.Nationality).Returns(new Nation("Example Nationality", 66));
            group.Accounts = new[] { sampleHodAccount.Object };

            var groupHasActivated = group.HasActiveHeadOfDelegation(nation);
            Assert.IsFalse(groupHasActivated);
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveGroupManager"/> returns
        /// false if there is no active manager in the associated group.
        /// </summary>
        [TestMethod]
        public void HasActiveManager_NoManager_ReturnsFalse()
        {
            var group = GroupModels.GetInvalidGroup();

            Assert.IsFalse(group.HasActiveGroupManager());
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveGroupManager"/> returns
        /// true if there is an active manager in the associated group.
        /// </summary>
        [TestMethod]
        public void HasActiveManager_HasManager_ReturnsTrue()
        {
            var group = GroupModels.GetValidGroup();
            group.Accounts = new List<Account>
            {
                AccountModels.GetValidAccount(AccountRole.GroupManager)
            };

            Assert.IsTrue(group.HasActiveGroupManager());
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveGroupManager"/> returns
        /// false if there is a manager that is not activated in the associated group.
        /// </summary>
        [TestMethod]
        public void HasActiveManager_HasManagerNotActivated_ReturnsFalse()
        {
            var group = GroupModels.GetValidGroup();
            var account = AccountModels.GetValidAccount(AccountRole.GroupManager);
            account.Status = AccountStatus.AwaitingActivation;
            group.Accounts = new List<Account> { account };

            Assert.IsFalse(group.HasActiveGroupManager());
        }
    }
}
