using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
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
        /// Ensures that <see cref="GroupExtensions.GetDocumentOwnersWithActiveHods"/> returns an
        /// empty list when the group contains no Head of Delegations.
        /// </summary>
        [TestMethod]
        public void GetNationsWithActiveHod_GivenGroupWithNoHods_ReturnsNothing()
        {
            var sampleGroup = GroupModels.GetValidCapabilityTeam();
            sampleGroup.Accounts = new List<Account>();

            var nationsWithActiveHod = sampleGroup.GetDocumentOwnersWithActiveHods();

            Assert.IsFalse(nationsWithActiveHod.Any());
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.GetDocumentOwnersWithActiveHods"/> returns a
        /// nationality when there is an active Head of Delegation with that nationality.
        /// </summary>
        [TestMethod]
        public void GetNationsWithActiveHod_GivenGroupWithHod_ReturnsHodsNationality()
        {
            var sampleHodAccount = AccountModels.GetValidAccount();
            sampleHodAccount.Role = AccountRole.HeadOfDelegation;
            var expectedNationality = sampleHodAccount.User.Nationality;
            var sampleGroup = GroupModels.GetValidCapabilityTeam();
            sampleGroup.Accounts = new[] { sampleHodAccount };

            var nationsWithActiveHod = sampleGroup.GetDocumentOwnersWithActiveHods();

            var nation = nationsWithActiveHod.Single();
            Assert.AreEqual(expectedNationality, nation);
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.GetDocumentOwnersWithActiveHods"/> returns a
        /// nationality once if there are multiple Head of Delegations assigned to it.
        /// </summary>
        [TestMethod]
        public void GetNationsWithActiveHod_GivenGroupWithMultipleHodsForSameNationality_ReturnsNationalityOnce()
        {
            var sampleHodAccount = AccountModels.GetValidAccount();
            sampleHodAccount.Role = AccountRole.HeadOfDelegation;
            var expectedNationality = sampleHodAccount.User.Nationality;
            var sampleGroup = GroupModels.GetValidCapabilityTeam();
            sampleGroup.Accounts = new[] { sampleHodAccount, sampleHodAccount };

            var nationsWithActiveHod = sampleGroup.GetDocumentOwnersWithActiveHods();

            var nation = nationsWithActiveHod.Single();
            Assert.AreEqual(expectedNationality, nation);
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.GetDocumentOwnersWithActiveHods"/> returns all
        /// nationalities when there are multiple Head of Delegations in different nationalities.
        /// </summary>
        [TestMethod]
        public void GetNationsWithActiveHod_GivenGroupWithMultipleNationalitiesWithHods_ReturnsAllNationalities()
        {
            var expectedNationalities = new[]
            {
                new Nation("Nation A", 1),
                new Nation("Nation B", 2)
            };

            var sampleGroup = GroupModels.GetValidCapabilityTeam();
            sampleGroup.Accounts = new List<Account>();
            foreach (var expectedNationality in expectedNationalities)
            {
                var mockUser = new Mock<User>();
                mockUser.SetupGet(user => user.Nationality).Returns(expectedNationality);
                var sampleHodAccount = new Account
                {
                    Status = AccountStatus.Activated,
                    Role = AccountRole.HeadOfDelegation,
                    User = mockUser.Object
                };
                sampleGroup.Accounts.Add(sampleHodAccount);
            }

            var nationsWithActiveHod = sampleGroup.GetDocumentOwnersWithActiveHods();

            CollectionAssert.AreEquivalent(expectedNationalities, nationsWithActiveHod.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.GetDocumentOwnersWithActiveHods"/> returns an
        /// empty list when the Head of Delegations are awaiting approval.
        /// </summary>
        [TestMethod]
        public void GetNationsWithActiveHod_GivenGroupWithInactiveHods_IgnoresInactive()
        {
            var sampleHodAccount = AccountModels.GetValidAccount();
            sampleHodAccount.Role = AccountRole.HeadOfDelegation;
            sampleHodAccount.Status = AccountStatus.AwaitingApproval;
            var sampleGroup = GroupModels.GetValidCapabilityTeam();
            sampleGroup.Accounts = new[] { sampleHodAccount };

            var nationsWithActiveHod = sampleGroup.GetDocumentOwnersWithActiveHods();
            Assert.IsFalse(nationsWithActiveHod.Any());
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.SupportStaffHasManager"/> returns
        /// true if there is an active manager in the associated group.
        /// </summary>
        [TestMethod]
        public void SupportStaffHasManager_ContainsManager_ReturnsTrue()
        {
            var group = GroupModels.GetValidCapabilityTeam();
            var groupManagerUser = UserModels.GetValidUser();
            groupManagerUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            group.Accounts = new List<Account>
            {
                new Account
                {
                    Status = AccountStatus.Activated,
                    Role = AccountRole.GroupManager,
                    User = groupManagerUser
                }
            };

            Assert.IsTrue(group.SupportStaffHasManager());
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.HasActiveHod(Group, Nation)"/> returns
        /// true if there is an active Head of Delegation for the provided Nation in the group.
        /// </summary>
        [TestMethod]
        public void GroupHasActiveHod_ContainsHod_ReturnsTrue()
        {
            var nation = NationModels.GetValidNation();
            var group = GroupModels.GetValidCapabilityTeam();
            var sampleHodAccount = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            sampleHodAccount.User.Nationality = nation;
            group.Accounts = new[] { sampleHodAccount };

            var groupHasActiveHod = group.HasActiveHod(nation);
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
            var group = GroupModels.GetValidCapabilityTeam();
            var sampleGroupManagerAccount = AccountModels.GetValidAccount(AccountRole.GroupManager);
            sampleGroupManagerAccount.User.Nationality = nation;
            group.Accounts = new[] { sampleGroupManagerAccount };

            var groupHasActiveHod = group.HasActiveHod(nation);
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
            var group = GroupModels.GetValidCapabilityTeam();
            var sampleHodAccount = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation);
            sampleHodAccount.Setup(account => account.User.Nationality).Returns(new Nation("Example Nationality", 66));
            group.Accounts = new[] { sampleHodAccount.Object };

            var groupHasActivated = group.HasActiveHod(nation);
            Assert.IsFalse(groupHasActivated);
        }

        /// <summary>
        /// Ensures that <see cref="GroupExtensions.SupportStaffHasManager"/> returns
        /// false if there is no active manager in the associated group.
        /// </summary>
        [TestMethod]
        public void SupportStaffHasManager_NoManager_ReturnsFalse()
        {
            var group = GroupModels.GetValidCapabilityTeam();

            Assert.IsFalse(group.SupportStaffHasManager());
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
            var group = GroupModels.GetValidCapabilityTeam();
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
            var group = GroupModels.GetValidCapabilityTeam();
            var account = AccountModels.GetValidAccount(AccountRole.GroupManager);
            account.Status = AccountStatus.AwaitingActivation;
            group.Accounts = new List<Account> { account };

            Assert.IsFalse(group.HasActiveGroupManager());
        }
    }
}
