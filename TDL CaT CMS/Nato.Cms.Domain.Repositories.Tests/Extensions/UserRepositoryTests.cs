using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.Domain.Repositories.Tests.Extensions
{
    /// <summary>
    /// Unit tests for extension methods of <see cref="GenericRepository{User}"/>.
    /// </summary>
    [TestClass]
    public class UserRepositoryTests
    {
        /// <summary>
        /// Ensures <see cref="UserRepository.GetSuperUsers"/> returns an empty enumerable if
        /// there are no super users within the repository.
        /// </summary>
        [TestMethod]
        public void GetSuperUsers_NoSuperUsers_Empty()
        {
            // This user shouldn't be returned.
            var nonSuperUser = UserModels.GetValidUser();
            nonSuperUser.SuperUser = false;
            var userRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                    new[] { nonSuperUser }).Object;

            var superUsers = userRepository.GetSuperUsers();

            Assert.IsFalse(superUsers.Any());
        }

        /// <summary>
        /// Ensures <see cref="UserRepository.GetSuperUsers"/> returns existing super
        /// user accounts within the repository.
        /// </summary>
        [TestMethod]
        public void GetSuperUsers_ExistingSuperUsers_Returns()
        {
            var superUser = UserModels.GetValidUser();
            superUser.SuperUser = true;
            var userRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                    new[] { superUser }).Object;

            var superUsers = userRepository.GetSuperUsers();

            Assert.AreEqual(superUser, superUsers.Single());
        }
    }
}
