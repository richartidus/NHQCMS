using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Data.Tests;
using Nato.Cms.Data;
using System.Linq;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Test class for the <see cref="SupportGroupHelper"/> class.
    /// </summary>
    [TestClass]
    public class SupportGroupHelperTests
    {
        /// <summary>
        /// Ensure that the helper has a way to return <see cref="SupportStaff"/>
        /// that do not have a <see cref="Group"/> association.
        /// </summary>
        [TestMethod]
        public void GetSupportStaffWithoutGroups_GivenListWithGroups_FiltersOutGroups()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var supportStaffWithGroup = new SupportStaff("Example Support Staff", 1);
            var groupsWithSupportStaff = GetGroupsWithSupportStaff(supportStaffWithGroup);
            var supportStaffs = GetSupportStaffs();
            supportStaffs.Add(supportStaffWithGroup);

            var supportStaffRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(supportStaffs);
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groupsWithSupportStaff);
            mockUnitOfWork.RegisterMockRepository(supportStaffRepo.Object);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);

            var supportStaffHelper = new SupportGroupHelper(mockUnitOfWork.Object);

            var supportStaffWithoutGroups = supportStaffHelper.GetSupportStaffWithoutGroups();

            Assert.IsFalse(supportStaffWithoutGroups.Contains(supportStaffWithGroup));
        }

        /// <summary>
        /// Ensure that Support Staff without group associations are filtered out.
        /// </summary>
        [TestMethod]
        public void GetSupportStaffWithGroups_GivenListWithoutGroups_FiltersOutSupportStaffWithoutGroupAssociation()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var supportStaffWithGroup = new SupportStaff("Example Support Staff", 1);
            var groupsWithSupportStaff = GetGroupsWithSupportStaff(supportStaffWithGroup);
            var supportStaffs = GetSupportStaffs();
            supportStaffs.Add(supportStaffWithGroup);

            var supportStaffRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(supportStaffs);
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groupsWithSupportStaff);
            mockUnitOfWork.RegisterMockRepository(supportStaffRepo.Object);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);

            var supportStaffHelper = new SupportGroupHelper(mockUnitOfWork.Object);

            var supportStaffsWithGroups = supportStaffHelper.GetSupportStaffWithGroups();

            Assert.IsFalse(supportStaffsWithGroups.Contains(supportStaffs.First()));
        }

        /// <summary>
        /// Get a list of <see cref="Group"/> entities that have <see cref="SupportStaff"/> association.
        /// </summary>
        /// <param name="supportStaff">Support Staff to use as associated entity for the groups.</param>
        /// <returns>List of <see cref="Group"/> entities that have <see cref="SupportStaff"/> association.</returns>
        private IEnumerable<Group> GetGroupsWithSupportStaff(SupportStaff supportStaff)
        {
            var groupsWithSupportStaff = new List<Group>
            {
                new NhqGroup(1, "Test Group") { SupportStaff = supportStaff, SupportStaffId = supportStaff.Id }
            };

            return groupsWithSupportStaff;
        }

        /// <summary>
        /// Get a list of <see cref="SupportStaff"/> entities.
        /// </summary>
        /// <returns>New list of <see cref="SupportStaff"/> entities.</returns>
        private List<SupportStaff> GetSupportStaffs()
        {
            var supportStaffs = new List<SupportStaff>
            {
                new SupportStaff("New Support Staff", 2)
            };

            return supportStaffs;
        }
    }
}
