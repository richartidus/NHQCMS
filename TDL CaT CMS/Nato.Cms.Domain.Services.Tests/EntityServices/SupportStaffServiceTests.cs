using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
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
            var supportStaffWithGroup = new SupportStaff("Example Support Staff", "ESS", 1);
            var groupsWithSupportStaff = GetGroupsWithSupportStaff(supportStaffWithGroup);
            var supportStaffs = GetSupportStaffs();
            supportStaffs.Add(supportStaffWithGroup);
            var supportStaffRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(supportStaffs);
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groupsWithSupportStaff);
            mockUnitOfWork.RegisterMockRepository(supportStaffRepo.Object);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);
            var supportStaffService = new SupportStaffService(mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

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
            var supportStaffWithGroup = new SupportStaff("Example Support Staff", "ESS", 1);
            var groupsWithSupportStaff = GetGroupsWithSupportStaff(supportStaffWithGroup);
            var supportStaffs = GetSupportStaffs();
            supportStaffs.Add(supportStaffWithGroup);
            var groupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groupsWithSupportStaff);
            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);
            var supportStaffHelper = new SupportStaffService(mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

            var supportStaffsWithGroups = supportStaffHelper.GetSupportStaffWithGroups();

            Assert.IsFalse(supportStaffsWithGroups.Contains(supportStaffs.First()));
            Assert.IsTrue(supportStaffsWithGroups.Contains(supportStaffWithGroup));
        }

        /// <summary>
        /// Ensure that <see cref="SupportStaffService.SupportStaffIsAssignedToGroup"/> returns true if a
        /// group has the same support staff provided.
        /// </summary>
        [TestMethod]
        public void SupportStaffIsAssignedToGroup_Assigned_True()
        {
            var supportStaffService = new SupportStaffService(UnitOfWorkMocker.MockUnitOfWork().Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var supportStaff = new SupportStaff("Test Support Staff", "TSS", 1);
            var group = new Group("Test Group", 1)
            {
                SupportStaff = supportStaff
            };

            Assert.IsTrue(supportStaffService.SupportStaffIsAssignedToGroup(group, supportStaff));
        }

        /// <summary>
        /// Ensure that <see cref="SupportStaffService.SupportStaffIsAssignedToGroup"/> returns false if a
        /// group has a different support staff provided.
        /// </summary>
        [TestMethod]
        public void SupportStaffIsAssignedToGroup_NotAssigned_False()
        {
            var supportStaffService = new SupportStaffService(UnitOfWorkMocker.MockUnitOfWork().Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var supportStaff = new SupportStaff("Test Support Staff", "TSS", 1);
            var group = new Group("Test Group", 1)
            {
                SupportStaff = new SupportStaff("Different Support Staff", "DSS", 2)
            };

            Assert.IsFalse(supportStaffService.SupportStaffIsAssignedToGroup(group, supportStaff));
        }

        /// <summary>
        /// Ensure that <see cref="SupportStaffService.SupportStaffIsAssignedToGroup"/> returns false if a
        /// null group is provided.
        /// </summary>
        [TestMethod]
        public void SupportStaffIsAssignedToGroup_NullGroup_False()
        {
            var supportStaffService = new SupportStaffService(UnitOfWorkMocker.MockUnitOfWork().Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var supportStaff = new SupportStaff("Test Support Staff", "TSS");

            Assert.IsFalse(supportStaffService.SupportStaffIsAssignedToGroup(null, supportStaff));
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
                new Group("Test Group", 1) { SupportStaff = supportStaff }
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
                new SupportStaff("New Support Staff", "NSS", 2)
            };

            return supportStaffs;
        }
    }
}
