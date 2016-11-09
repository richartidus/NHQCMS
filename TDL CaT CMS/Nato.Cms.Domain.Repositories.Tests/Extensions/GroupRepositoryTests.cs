using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Repositories.Tests.Extensions
{
    /// <summary>
    /// Unit tests for the <see cref="GroupRepository"/> extension methods.
    /// </summary>
    [TestClass]
    public class GroupRepositoryTests
    {
        /// <summary>
        /// Ensures <see cref="GroupRepository.GetBySupportStaff"/> throws if the supportStaff
        /// argument is null.
        /// </summary>
        [TestMethod]
        public void GetBySupportStaff_NullArgument_Throws()
        {
            const string supportStaffParamName = "supportStaff";

            var groupRepository = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<Group>, Group>()
                .Object;

            try
            {
                groupRepository.GetBySupportStaff(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(supportStaffParamName, exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="GroupRepository.GetBySupportStaff"/> throws if the passed
        /// <see cref="SupportStaff"/> is not assigned to any groups.
        /// </summary>
        [TestMethod]
        public void GetBySupportStaff_NoGroup_Throws()
        {
            var groupRepository = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<Group>, Group>()
                .Object;

            try
            {
                groupRepository.GetBySupportStaff(DocumentOwnerModels.GetValidSupportStaff());
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures <see cref="GroupRepository.GetBySupportStaff"/> returns the
        /// <see cref="Group"/> the support staff team is assigned to.
        /// </summary>
        [TestMethod]
        public void GetBySupportStaff_MatchingGroup_Returns()
        {
            var sampleSupportStaff = DocumentOwnerModels.GetValidSupportStaff();
            var expectedGroup = GroupModels.GetValidGroup();
            expectedGroup.SupportStaff = sampleSupportStaff;
            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new List<Group> { expectedGroup });

            var returnedGroup = groupRepository.Object.GetBySupportStaff(sampleSupportStaff);

            Assert.AreEqual(expectedGroup, returnedGroup);
        }

        /// <summary>
        /// Ensures <see cref="GroupRepository.GetJoinable"/> does not return
        /// <see cref="Group"/> that cannot be joined.
        /// </summary>
        [TestMethod]
        public void GetJoinable_NonJoinable_Ignored()
        {
            var nonJoinableGroup = GroupModels.GetValidGroup();

            // Make group un-joinable by removing all accounts.
            nonJoinableGroup.Accounts = new List<Account>();

            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new List<Group> { nonJoinableGroup });

            Assert.IsFalse(groupRepository.Object.GetJoinable().Any());
        }

        /// <summary>
        /// Ensures <see cref="GroupRepository.GetJoinable"/> returns
        /// <see cref="Group"/> that can be joined.
        /// </summary>
        [TestMethod]
        public void GetJoinable_Joinable_Returns()
        {
            var joinableGroup = GroupModels.GetValidGroup();

            // Add a manager account to the group to make it joinable.
            var managerAccount = AccountModels.GetValidAccount();
            managerAccount.Role = AccountRole.GroupManager;
            managerAccount.Group = joinableGroup;
            joinableGroup.Accounts = new List<Account> { managerAccount };

            var groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new List<Group> { joinableGroup });

            CollectionAssert.Contains(groupRepository.Object.GetJoinable().ToList(), joinableGroup);
        }
    }
}
