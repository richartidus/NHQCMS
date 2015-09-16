using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Tests for the permission checker class.
    /// </summary>
    [TestClass]
    public class PermissionChecker_Tests
    {
        /// <summary>
        /// Ensures that RequirePermission throws a permission exception if the user doesn't have permission.
        /// </summary>
        [TestMethod]
        public void RequirePermission_RoleMissingPermission_ThrowsPermissionException()
        {
            var testAccount = new Account();
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>());
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());

            var permissionChecker = new PermissionChecker(mockGlobalPermissionRepository, mockAccountPermissionRepository);
            try
            {
                permissionChecker.RequirePermission(testAccount, Permission.ChangeProposalPublish);
                Assert.Fail("Permission exception not thrown.");
            }
            catch (MissingPermissionException) { } //Expected exception
        }

        /// <summary>
        /// Ensures that RequirePermisssion does not throw a permission exception if the account has the permission.
        /// </summary>
        [TestMethod]
        public void RequirePermission_RoleHasPermission_NoPermissionException()
        {
            const Account.Roles TEST_ROLE = Account.Roles.User;
            const Permission TEST_PERMISSION = Permission.ChangeProposalSearch;

            var testAccount = new Account { Role = TEST_ROLE };
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>
            {
                new GlobalPermission(TEST_ROLE, TEST_PERMISSION)
            });
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());

            var permissionChecker = new PermissionChecker(mockGlobalPermissionRepository, mockAccountPermissionRepository);
            permissionChecker.RequirePermission(testAccount, TEST_PERMISSION);
        }

        /// <summary>
        /// Ensures that RequirePermission throws a permission exception if an account does not have an explicit permission.
        /// </summary>
        [TestMethod]
        public void RequirePermission_AccountMissingPermission_ThrowsPermissionException()
        {
            const Permission TEST_PERMISSION = Permission.VoteOnChangeProposals;

            var testAccount = new Account();
            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>());
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>
            {
                new AccountPermission(testAccount, TEST_PERMISSION)
            });

            var permissionChecker = new PermissionChecker(mockGlobalPermissionRepository, mockAccountPermissionRepository);
            try
            {
                permissionChecker.RequirePermission(testAccount, TEST_PERMISSION);
                Assert.Fail("Permission exception not thrown.");
            }
            catch (MissingPermissionException) { } //Expected exception
        }

        /// <summary>
        /// Ensures that HasPermission returns true if the account has the correct permission.
        /// </summary>
        [TestMethod]
        public void HasPermission_AccountHasPermissions_ReturnsTrue()
        {
            const Account.Roles TEST_ROLE = Account.Roles.User;
            const Permission TEST_PERMISSION = Permission.ChangeProposalSearch;

            var mockGlobalPermissionRepository = MockGlobalPermissionRepository(new List<GlobalPermission>
            {
                new GlobalPermission(TEST_ROLE, TEST_PERMISSION)
            });
            var mockAccountPermissionRepository = MockAccountPermissionRepository(new List<AccountPermission>());
            var testAccount = new Account { Role = TEST_ROLE };

            var permissionChecker = new PermissionChecker(mockGlobalPermissionRepository, mockAccountPermissionRepository);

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

            var permissionChecker = new PermissionChecker(mockGlobalPermissionRepository, mockAccountPermissionRepository);
            
            Assert.IsFalse(permissionChecker.HasPermission(testAccount, Permission.ChangeProposalPublish));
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
                .GetMockedRepositoryWithSamples<GenericRepository<GlobalPermission>, GlobalPermission>(samplePermissions).Object;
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
                .GetMockedRepositoryWithSamples<GenericRepository<AccountPermission>, AccountPermission>(samplePermissions).Object;
        }
    }
}
