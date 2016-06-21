using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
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
            var request = new AccessRequest
            {
                Status = Statuses.National,
                GroupId = GroupModels.GetValidCapabilityTeam().Id,
                NationId = NationModels.GetValidNation().Id
            };
            var builder = GetBuilderWithRepositories();

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(Role.NatoHeadOfDelegation, singleRole);
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns the
        /// Head of Delegation and User role if the request is non-NATO and there is
        /// an existing HoD for the nationality in the group.
        /// </summary>
        [TestMethod]
        public void Build_NonNatoRequestWithExistingHod_HodAndUser()
        {
            var expectedRoles = new List<Role>
            {
                Role.NatoHeadOfDelegation,
                Role.NatoUser
            };

            var builder = GetBuilderWithRepositories(groupRepository: GetGroupRepositoryWithHodAccount());
            var request = new AccessRequest
            {
                Status = Statuses.National,
                GroupId = GroupModels.GetValidCapabilityTeam().Id,
                NationId = NationModels.GetValidNation().Id
            };

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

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
            var natoRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(new NatoAgency[] { natoAgency });
            _unitOfWork.RegisterMockRepository(natoRepo.Object);
            var request = new AccessRequest
            {
                Status = Statuses.NATO,
                OrganisationId = natoAgency.Id
            };

            var builder = GetBuilderWithRepositories();

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(Role.NatoUser, singleRole);
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns the
        /// Group Manager role if the request is for an NHQC3S team that has no
        /// existing managers.
        /// </summary>
        [TestMethod]
        public void Build_Nhqc3sRequestWithNoManager_OnlyManager()
        {
            var request = new AccessRequest
            {
                Status = Statuses.NATO,
                OrganisationId = (int)NatoOrganisations.NHQC3S,
                AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id
            };
            var builder = GetBuilderWithRepositories();

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(Role.GroupManager, singleRole);
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns the
        /// Group Manager and User roles if the request is for an NHQC3S team that
        /// has existing managers.
        /// </summary>
        [TestMethod]
        public void Build_Nhqc3sRequestWithExistingManager_ManagerAndUser()
        {
            var expectedRoles = new List<Role>
            {
                Role.GroupManager,
                Role.NatoUser
            };

            var builder = GetBuilderWithRepositories(groupRepository: GetGroupRepositoryWithManagerAccount());
            var request = new AccessRequest
            {
                Status = Statuses.NATO,
                OrganisationId = (int)NatoOrganisations.NHQC3S,
                AssociatedBodyId = DocumentOwnerModels.GetValidSupportStaff().Id
            };

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            CollectionAssert.AreEquivalent(expectedRoles, allowedRoles.ToList());
        }

        /// <summary>
        /// Gets a repository with a support staff associated with a group containing a Group
        /// Manager user account in it.
        /// </summary>
        /// <returns>Support Staff repository.</returns>
        private static GenericRepository<Group> GetGroupRepositoryWithManagerAccount()
        {
            var groupWithManager = GroupModels.GetValidCapabilityTeam();
            var managerUser = UserModels.GetValidUser();
            managerUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            groupWithManager.Accounts = new List<Account>
            {
                new Account
                {
                    Role = Role.GroupManager,
                    Status = Account.AccountStatus.Activated,
                    User = managerUser
                }
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupWithManager });

            return mockGroupRepository.Object;
        }

        /// <summary>
        /// Gets a group repository with a group containing a Head of Delegation user account in it.
        /// </summary>
        /// <returns>Group repository.</returns>
        private static GenericRepository<Group> GetGroupRepositoryWithHodAccount()
        {
            var groupWithExistingHodForNationality = GroupModels.GetValidCapabilityTeam();
            groupWithExistingHodForNationality.Accounts = new List<Account>
            {
                new Account
                {
                    Role = Role.NatoHeadOfDelegation,
                    Status = Account.AccountStatus.Activated,
                    User = UserModels.GetValidUser()
                }
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { groupWithExistingHodForNationality });

            return mockGroupRepository.Object;
        }

        /// <summary>
        /// Gets a builder with mocked repositories.
        /// </summary>
        /// <param name="groupRepository">Repository to use as the mock group repository.</param>
        /// <param name="nationRepository">Repository to use as the mock nation repository.</param>
        /// <param name="supportStaffRepository">Repository to use as the mock support staff repository.</param>
        /// <returns>Builder with sample repositories.</returns>
        private AllowedRolesBuilder GetBuilderWithRepositories(
            GenericRepository<Group> groupRepository = null,
            GenericRepository<Nation> nationRepository = null,
            GenericRepository<SupportStaff> supportStaffRepository = null)
        {
            if (groupRepository == null)
            {
                // Change sample group to have no accounts in it so we can add them when required.
                var groupModel = GroupModels.GetValidCapabilityTeam();
                groupModel.Accounts = new List<Account>();

                groupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                    new[] { groupModel }).Object;
            }

            if (nationRepository == null)
            {
                nationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(
                    new[] { NationModels.GetValidNation() }).Object;
            }

            if (supportStaffRepository == null)
            {
                supportStaffRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(
                    new[] { DocumentOwnerModels.GetValidSupportStaff() }).Object;
            }

            _unitOfWork.RegisterMockRepository(groupRepository);
            _unitOfWork.RegisterMockRepository(nationRepository);
            _unitOfWork.RegisterMockRepository(supportStaffRepository);

            return new AllowedRolesBuilder(_unitOfWork.Object);
        }
    }
}
