using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Tests for the permission checker class.
    /// </summary>
    [TestClass]
    public class PermissionChecker_Tests
    {
        /// <summary>
        /// Ensures that RequirePermission throws a permission exception if account doesn't have permission.
        /// </summary>
        [TestMethod]
        public void RequirePermission_MissingPermission_ThrowsPermissionException()
        {
            const AccountRole TEST_ROLE = AccountRole.GroupManager;

            var testAccount = new Account { Role = TEST_ROLE };
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>());
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());

            var permissionChecker = new PermissionChecker(
                mockGlobalPermissionRepository,
                mockAccountPermissionRepository);
            try
            {
                permissionChecker.RequirePermission(testAccount, Permission.ChangeProposalPublishReject);
                Assert.Fail("Permission exception not thrown.");
            }
            catch (MissingPermissionException)
            {
            }

            // Expected exception
        }

        /// <summary>
        /// Ensures that RequirePermisssion does not throw a permission exception if the account has the permission via a role.
        /// </summary>
        [TestMethod]
        public void RequirePermission_RoleHasPermission_NoPermissionException()
        {
            const AccountRole TEST_ACCOUNT_ROLE = AccountRole.GroupManager;
            const PermissionRole TEST_PERMISSION_ROLE = PermissionRole.GroupManager;
            const Permission TEST_PERMISSION = Permission.ChangeProposalSearch;

            var testAccount = new Account { Role = TEST_ACCOUNT_ROLE };
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(
                new List<GlobalPermission>
                {
                    new GlobalPermission(TEST_PERMISSION_ROLE, TEST_PERMISSION)
                });
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());

            var permissionChecker = new PermissionChecker(
                mockGlobalPermissionRepository,
                mockAccountPermissionRepository);
            permissionChecker.RequirePermission(testAccount, TEST_PERMISSION);
        }

        /// <summary>
        /// Ensures that RequirePermisssion does not throw a permission exception if the account has the permission via a account permission.
        /// </summary>
        [TestMethod]
        public void RequirePermission_AccountHasPermission_NoPermissionException()
        {
            const Permission TEST_PERMISSION = Permission.VotingVoteOnChangeProposals;

            var testAccount = new Account();
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>());
            var mockAccountPermissionRepository = MockAccountPermissionRepository(
                new List<AccountPermission>
                {
                    new AccountPermission(testAccount, TEST_PERMISSION)
                });

            var permissionChecker = new PermissionChecker(
                mockGlobalPermissionRepository,
                mockAccountPermissionRepository);
            permissionChecker.RequirePermission(testAccount, TEST_PERMISSION);
        }

        /// <summary>
        /// Ensures that HasPermission returns true if the account has the correct permission.
        /// </summary>
        [TestMethod]
        public void HasPermission_AccountHasPermissions_ReturnsTrue()
        {
            const AccountRole TEST_ACCOUNT_ROLE = AccountRole.GroupManager;
            const PermissionRole TEST_PERMISSION_ROLE = PermissionRole.GroupManager;
            const Permission TEST_PERMISSION = Permission.ChangeProposalSearch;

            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(
                new List<GlobalPermission>
                {
                    new GlobalPermission(TEST_PERMISSION_ROLE, TEST_PERMISSION)
                });
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());
            var testAccount = new Account { Role = TEST_ACCOUNT_ROLE };

            var permissionChecker = new PermissionChecker(
                mockGlobalPermissionRepository,
                mockAccountPermissionRepository);

            Assert.IsTrue(permissionChecker.HasPermission(testAccount, TEST_PERMISSION));
        }

        /// <summary>
        /// Ensures that HasPermission returns false if the account does not have permission.
        /// </summary>
        [TestMethod]
        public void HasPermission_MissingPermission_ReturnsFalse()
        {
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>());
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());
            var testAccount = new Account();

            var permissionChecker = new PermissionChecker(
                mockGlobalPermissionRepository,
                mockAccountPermissionRepository);

            Assert.IsFalse(permissionChecker.HasPermission(testAccount, Permission.ChangeProposalPublishReject));
        }

        /// <summary>
        /// Gets a mock repository of GlobalPermission.
        /// </summary>
        /// <param name="samplePermissions">The sample permissions to use in the repository.</param>
        /// <returns>Mocked repository containing passed permissions.</returns>
        private static GenericRepository<GlobalPermission> MockGlobalPermissionRepository(
            IEnumerable<GlobalPermission> samplePermissions)
        {
            return RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<GlobalPermission>, GlobalPermission>(
                    samplePermissions).Object;
        }

        /// <summary>
        /// Gets a mock AccountPermission repository
        /// </summary>
        /// <param name="samplePermissions">The sample permissions to use in the repository.</param>
        /// <returns>Mocked repository containing passed permissions.</returns>
        private static GenericRepository<AccountPermission> MockAccountPermissionRepository(
            IEnumerable<AccountPermission> samplePermissions)
        {
            return RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<AccountPermission>, AccountPermission>(
                    samplePermissions).Object;
        }
    }
}
