using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Data.Tests;
using Nato.Cms.Data;
using System.Linq;
using Nato.Cms.Domain.Services.SupportStaffServices;

namespace Nato.Cms.Domain.Services.Tests.SupportStaffServiceTests
{
    /// <summary>
    /// Test class for the <see cref="SupportStaffService"/> class.
    /// </summary>
    [TestClass]
    public class SupportStaffServiceTests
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
            var supportStaffService = new SupportStaffService(mockUnitOfWork.Object);

            var supportStaffWithoutGroups = supportStaffService.GetSupportStaffWithoutGroups();

            Assert.IsFalse(supportStaffWithoutGroups.Contains(supportStaffWithGroup));
            Assert.IsTrue(supportStaffWithoutGroups.Contains(supportStaffs.First()));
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
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groupsWithSupportStaff);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);
            var supportStaffHelper = new SupportStaffService(mockUnitOfWork.Object);

            var supportStaffsWithGroups = supportStaffHelper.GetSupportStaffWithGroups();

            Assert.IsFalse(supportStaffsWithGroups.Contains(supportStaffs.First()));
            Assert.IsTrue(supportStaffsWithGroups.Contains(supportStaffWithGroup));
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
                new NhqGroup("Test Group", 1) { SupportStaff = supportStaff, SupportStaffId = supportStaff.Id }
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
