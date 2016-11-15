using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Unit tests for <see cref="AllowedRolesBuilder"/>.
    /// </summary>
    [TestClass]
    public class AllowedRolesBuilderTests
    {
        /// <summary>
        /// Unit of work for accessing the database.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Ran on test initialization.
        /// </summary>
        [TestInitialize]
        public void OnTestInitialize()
        {
            _unitOfWork = new Mock<UnitOfWork>();
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns no
        /// roles if a blank or new request object is provided.
        /// </summary>
        [TestMethod]
        public void Build_BlankRequest_NoRoles()
        {
            var request = new AccessRequest();
            var builder = GetBuilderWithRepositories();

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            Assert.IsFalse(allowedRoles.Any());
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> throws an exception
        /// if <see cref="AllowedRolesBuilder.SetAccessRequest"/> has not been called
        /// or is set to null.
        /// </summary>
        [TestMethod]
        public void Build_NullRequest_Throws()
        {
            var builder = GetBuilderWithRepositories();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(AllowedRolesBuilder.SetAccessRequest)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> only returns the
        /// Head of Delegation role if the request is non-NATO and there is no
        /// existing HoD for the nationality in the group.
        /// </summary>
        [TestMethod]
        public void Build_NonNatoRequestWithNoExistingHod_OnlyHod()
        {
            var expectedRoles = new List<AccountRole>
            {
                AccountRole.HeadOfDelegation
            };

            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidGroupMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });

            // Create the role builder.
            var builder = GetBuilderWithRepositories(mockGroupRepo.Object);

            // Create the access request.
            var request = new AccessRequest
            {
                Status = Statuses.National,
                GroupId = GroupModels.GetValidGroup().Id,
                NationId = NationModels.GetValidNation().Id
            };

            // Fetch the allowed roles.
            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            // Assert the roles are as expected.
            CollectionAssert.AreEquivalent(expectedRoles, allowedRoles.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns the
        /// Head of Delegation and User role if the request is non-NATO and there is
        /// an existing HoD for the nationality in the group.
        /// </summary>
        [TestMethod]
        public void Build_NonNatoRequestWithExistingHod_HodAndUser()
        {
            var expectedRoles = new List<AccountRole>
            {
                AccountRole.HeadOfDelegation,
                AccountRole.User
            };

            // Setup a group which uses the accounts added.
            var groupMock = GroupModels.GetValidGroupMock(1);
            var groupAccounts = new List<Account>();
            groupMock.SetupGet(group => group.Accounts).Returns(groupAccounts);

            // Register for the group repo to return the list of group accounts.
            var mockGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(new List<Group> { groupMock.Object });

            // Create the approving account.
            var approvingAccount = AccountModels.CreateUserAccountLinkedToGroup(groupMock.Object, AccountRole.HeadOfDelegation, 2);

            // Create the role builder.
            var builder = GetBuilderWithRepositories(mockGroupRepo.Object);

            // Create the access request.
            var request = new AccessRequest
            {
                Status = Statuses.National,
                GroupId = GroupModels.GetValidGroup().Id,
                NationId = NationModels.GetValidNation().Id
            };

            // Fetch the allowed roles.
            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            // Assert the roles are as expected.
            CollectionAssert.AreEquivalent(expectedRoles, allowedRoles.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns the
        /// User role if the request is for a NATO Agency organisation (not NHQC3S).
        /// </summary>
        [TestMethod]
        public void Build_NatoRequestForNatoAgency_OnlyUser()
        {
            var natoAgency = NatoAgencyModels.GetValidNatoAgency();
            var request = new AccessRequest
            {
                Status = Statuses.NATO,
                OrganisationId = natoAgency.Id
            };

            var natoRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(new NatoAgency[] { natoAgency });
            var builder = GetBuilderWithRepositories(null, natoRepo.Object);

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(AccountRole.User, singleRole);
        }

        /// <summary>
        /// Gets a builder with mocked repositories.
        /// </summary>
        /// <param name="groupRepository">Repository to use as the mock group repository.</param>
        /// <param name="natoAgencyRepository">Repository to use as the mock agency repository.</param>
        /// <returns>Builder with sample repositories.</returns>
        private AllowedRolesBuilder GetBuilderWithRepositories(
            GenericRepository<Group> groupRepository = null,
            GenericRepository<NatoAgency> natoAgencyRepository = null)
        {
            _unitOfWork = AccessRequestTestShared.GetMockUnitOfWorkForAvailableRolesTests();

            if (groupRepository != null)
            {
                _unitOfWork.RegisterMockRepository(groupRepository);
            }

            if (natoAgencyRepository != null)
            {
                _unitOfWork.RegisterMockRepository(natoAgencyRepository);
            }

            return new AllowedRolesBuilder(_unitOfWork.Object);
        }
    }
}
