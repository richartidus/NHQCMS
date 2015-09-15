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
            var mockRepository = MockGlobalPermissionRepository(new List<GlobalPermission>());
            var testAccount = new Account
            {
                Role = Account.Roles.User
            };

            var permissionChecker = new PermissionChecker(mockRepository);
            try
            {
                permissionChecker.RequirePermission(testAccount, Permission.ChangeProposalPublish);
                Assert.Fail("Permission exception not thrown.");
            }
            catch (BasePermissionException) { } //Expected exception
        }

        private GenericRepository<GlobalPermission> MockGlobalPermissionRepository(
            IEnumerable<GlobalPermission> samplePermissions)
        {
            return RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<GlobalPermission>, GlobalPermission>(samplePermissions).Object;
        }
    }
}
