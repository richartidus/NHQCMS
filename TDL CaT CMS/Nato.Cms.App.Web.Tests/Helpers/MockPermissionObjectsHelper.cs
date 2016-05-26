using System;
using System.Collections.Generic;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Contains helpers to get objects and repositories for passing permission checks.
    /// </summary>
    public static class MockPermissionObjectsHelper
    {
        /// <summary>
        /// Gets a unit of work with mocked repositories to pass permission checks.
        /// </summary>
        /// <returns>MockUnitOfWork with minimum mocked objects to pass permission checks.</returns>
        public static Mock<UnitOfWork> GetMockUnitOfWork()
        {
            var facade = UnitOfWorkMocker.MockUnitOfWork();

            facade.RegisterMockRepository(GetMockGroupRepository().Object);
            facade.RegisterMockRepository(GetMockUserRepository().Object);
            facade.RegisterMockRepository(GetMockAccountRepository().Object);
            facade.RegisterMockRepository(GetMockAccountPermissionRepository().Object);
            facade.RegisterMockRepository(GetMockGlobalPermissionRepository().Object);

            return facade;
        }

        /// <summary>
        /// Gets mocked Group repository with sample data to pass permission checks.
        /// </summary>
        private static Mock<GenericRepository<Group>> GetMockGroupRepository()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new List<Group> { GetSampleTdlCatGroup() });
        }

        /// <summary>
        /// Gets mocked User repository with sample data to pass permission checks.
        /// </summary>
        private static Mock<GenericRepository<User>> GetMockUserRepository()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User> { GetSampleLoggedInUser() });
        }

        /// <summary>
        /// Gets mocked Account repository with sample data to pass permission checks.
        /// </summary>
        private static Mock<GenericRepository<Account>> GetMockAccountRepository()
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                new List<Account> { GetSampleLoggedInAccount() });
        }

        /// <summary>
        /// Gets mocked AccountPermission repository with sample data to pass permission checks.
        /// </summary>
        private static Mock<GenericRepository<AccountPermission>> GetMockAccountPermissionRepository()
        {
            return new Mock<GenericRepository<AccountPermission>>();
        }

        /// <summary>
        /// Gets mocked GlobalPermission repository with sample data to pass permission checks.
        /// </summary>
        private static Mock<GenericRepository<GlobalPermission>> GetMockGlobalPermissionRepository()
        {
            return new Mock<GenericRepository<GlobalPermission>>();
        }

        /// <summary>
        /// Gets a sample CMS user.
        /// </summary>
        /// <returns>Sample CMS user.</returns>
        private static User GetSampleLoggedInUser()
        {
            return new User(1)
            {
                AssociatedBody = GetSampleNation(),
                Email = UserModels.GetValidUser().Email
            };
        }

        private static Nation GetSampleNation()
        {
            return new Nation("UK", 1);
        }

        /// <summary>
        /// Gets a sample TDL CaT group.
        /// </summary>
        /// <returns>Group called TDL CaT.</returns>
        private static CapabilityTeam GetSampleTdlCatGroup()
        {
            return new CapabilityTeam("TDL CaT", 1)
            {
                Accounts = new[] { AccountModels.GetValidAccount() }
            };
        }

        /// <summary>
        /// Gets a sample account for the user returned by <see cref="GetSampleLoggedInUser"/>.
        /// </summary>
        /// <returns>Sample account for the mock logged in user.</returns>
        private static Account GetSampleLoggedInAccount()
        {
            return new Account
            {
                UserId = GetSampleLoggedInUser().Id,
                GroupId = GetSampleTdlCatGroup().Id,
                User = GetSampleLoggedInUser(),
                Group = GetSampleTdlCatGroup(),
                Status = Account.AccountStatus.Activated
            };
        }
    }
}
