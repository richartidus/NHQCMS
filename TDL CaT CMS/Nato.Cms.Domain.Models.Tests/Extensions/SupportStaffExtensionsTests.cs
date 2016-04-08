using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;
using Nato.Cms.Models.Domain.Extensions;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Models.Domain.Tests.Extensions
{
    /// <summary>
    /// Unit tests for <see cref="SupportStaffExtensions"/>.
    /// </summary>
    [TestClass]
    public class SupportStaffExtensionsTests
    {
        /// <summary>
        /// Ensures that <see cref="SupportStaffExtensions.HasManager"/> returns
        /// true if there is an active manager in the associated group.
        /// </summary>
        [TestMethod]
        public void HasManager_ContainsManager_ReturnsTrue()
        {
            var supportStaff = DocumentOwnerModels.GetValidSupportStaff();
            var groupManagerUser = UserModels.GetValidUser();
            groupManagerUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            supportStaff.Group.Accounts = new List<Account>
            {
                new Account
                {
                    Status = Account.AccountStatus.Activated,
                    Role = Role.GroupManager,
                    User = groupManagerUser
                }
            };

            Assert.IsTrue(supportStaff.HasManager());
        }

        /// <summary>
        /// Ensures that <see cref="SupportStaffExtensions.HasManager"/> returns
        /// false if there is no active manager in the associated group.
        /// </summary>
        [TestMethod]
        public void HasManager_NoManager_ReturnsFalse()
        {
            var supportStaff = DocumentOwnerModels.GetValidSupportStaff();
            supportStaff.Group.SupportStaff = supportStaff;
            Assert.IsFalse(supportStaff.HasManager());
        }

        /// <summary>
        /// Ensures that <see cref="SupportStaffExtensions.HasManager"/> throws
        /// if the support staff team does not have a group associated with it.
        /// </summary>
        [TestMethod]
        public void HasManager_NoGroup_Throws()
        {
            var supportStaff = DocumentOwnerModels.GetValidSupportStaff();
            supportStaff.Group = null;

            try
            {
                supportStaff.HasManager();
            }
            catch (MissingGroupException)
            {
                // Expected.
            }
        }
    }
}
