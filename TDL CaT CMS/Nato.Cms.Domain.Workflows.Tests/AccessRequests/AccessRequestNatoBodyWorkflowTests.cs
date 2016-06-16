using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Test class for the <see cref="AccessRequestNatoBodyWorkflow"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestNatoBodyWorkflowTests
    {
        /// <summary>
        /// Mock unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Perform processes at the start of each test.
        /// </summary>
        [TestInitialize]
        public void OnTestInitialize()
        {
            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);
            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoBodySetup().Object);
        }

        /// <summary>
        /// Ensure that retrieving the available roles returns only the <see cref="Role.NatoHeadOfDelegation"/> role
        /// if the target <see cref="NatoBody"/> and <see cref="Group"/> do not already have one.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_NoHods_ReturnsHod()
        {
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            accessRequest.OrganisationId = NatoBodyModels.GetValidNatoBody().Id;

            var availableRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(_mockUnitOfWork.Object, accessRequest);

            Assert.AreEqual(Role.NatoHeadOfDelegation, availableRoles.Single());
        }

        /// <summary>
        /// Ensure that retrieving the available roles returns the <see cref="Role.NatoHeadOfDelegation"/> and
        /// the <see cref="Role.NatoUser"/> role if the target <see cref="NatoBody"/> and <see cref="Group"/>
        /// already has a <see cref="Role.NatoHeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_ExistingHods_ReturnsHodAndUser()
        {
            // Create user who is assigned to the sample body.
            var existingUser = UserModels.GetValidUser();
            existingUser.AssociatedBody = NatoBodyModels.GetValidNatoBody();

            // Create HoD account for sample user.
            var hodAccount = AccountModels.GetValidAccountMock(Role.NatoHeadOfDelegation);
            hodAccount.Setup(account => account.User).Returns(existingUser);

            // Create group and assign HoD account to it.
            var groupWithExistingHod = GroupModels.GetValidCapabilityTeam();
            groupWithExistingHod.Accounts = new List<Account> { hodAccount.Object };

            // Update Group repository to use group with existing HoD.
            _mockUnitOfWork.RegisterMockRepository(
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                    new[] { groupWithExistingHod })
                .Object);

            // Create access request and use same body used in HoD account created above.
            var accessRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            accessRequest.OrganisationId = NatoBodyModels.GetValidNatoBody().Id;

            var availableRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(_mockUnitOfWork.Object, accessRequest).ToList();

            CollectionAssert.Contains(availableRoles, Role.NatoHeadOfDelegation);
            CollectionAssert.Contains(availableRoles, Role.NatoUser);
        }
    }
}
