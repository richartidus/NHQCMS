using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;
using Nato.Cms.Domain.Repositories.Exceptions;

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
    }
}
