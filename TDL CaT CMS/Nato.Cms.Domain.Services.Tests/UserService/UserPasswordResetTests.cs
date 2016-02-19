using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.Tests.UserService
{
    /// <summary>
    /// Unit tests for <see cref="UserPasswordReset"/>.
    /// </summary>
    [TestClass]
    public class UserPasswordResetTests
    {
        /// <summary>
        /// Gets or sets access the <see cref="UnitOfWork"/>.
        /// </summary>
        private Mock<UnitOfWork> MockRepositoryFacade { get; set; }

        /// <summary>
        /// Ran before each test is executed.
        /// </summary>
        [TestInitialize]
        public void InitaliseTests()
        {
            MockRepositoryFacade = UnitOfWorkMocker.MockUnitOfWork();
        }

        /// <summary>
        /// Ensure that the user is fetched from the database.
        /// </summary>
        [TestMethod]
        public void SendPasswordResetEmail_GivenEmailAddress_CheckUserIsFetchedFromDatabase()
        {
            var listOfUsers = new List<User>
            {
                new User { Email = "example@example.com" }
            };
            var mockUserRepository = GetMockUserRepository(listOfUsers);
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            var userPasswordReset = new UserPasswordReset(MockRepositoryFacade.Object);

            userPasswordReset.SendPasswordResetEmail("example@example.com", Guid.NewGuid().ToString(), DateTime.UtcNow);

            mockUserRepository.Verify(
                unitOfWork =>
                    unitOfWork.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()));
        }

        /// <summary>
        /// Check that only users who exist are sent emails.
        /// </summary>
        [TestMethod]
        public void SendPasswordResetEmail_GivenInvalidEmailAddress_ThrowsUserNotFoundException()
        {
            var mockUserRepository = GetMockUserRepository(new List<User>());
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            var userPasswordReset = new UserPasswordReset(MockRepositoryFacade.Object);

            try
            {
                userPasswordReset.SendPasswordResetEmail("example@example.com", Guid.NewGuid().ToString(), DateTime.UtcNow);

                Assert.Fail("UserNotFoundException was not thrown!");
            }
            catch (UserNotFoundException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Check that the case is not evaluated when selecting the user from the database by email address.
        /// </summary>
        [TestMethod]
        public void SendPasswordResetEmail_GivenCaseSensitiveEmailAddress_DoesNotThrowException()
        {
            var listOfUsers = new List<User>
            {
                // Capital "E".
                new User { Email = "Example@example.com" }
            };
            var mockUserRepository = GetMockUserRepository(listOfUsers);
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            var userPasswordReset = new UserPasswordReset(MockRepositoryFacade.Object);

            userPasswordReset.SendPasswordResetEmail("example@example.com", Guid.NewGuid().ToString(), DateTime.UtcNow);
        }

        /// <summary>
        /// Ensure that the random key and timestamp is stored in the database.
        /// </summary>
        [TestMethod]
        public void SendPasswordResetEmail_GivenEmailAddress_StoresReferenceInDatabase()
        {
            var listOfUsers = new List<User>
            {
                new User { Email = "example@example.com" }
            };
            var mockUserRepository = GetMockUserRepository(listOfUsers);
            var mockPasswordResetRepository = new Mock<GenericRepository<PasswordReset>>();
            mockPasswordResetRepository.Setup(repo => repo.Save(It.IsAny<PasswordReset>()));
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = new UserPasswordReset(MockRepositoryFacade.Object);

            var key = Guid.NewGuid().ToString();
            var date = DateTime.UtcNow;

            userPasswordReset.SendPasswordResetEmail("example@example.com", key, date);

            mockPasswordResetRepository.Verify(repo => repo.Save(It.IsAny<PasswordReset>()), Times.Once);
        }

        /// <summary>
        /// Mock a User Repository with a list of users.
        /// </summary>
        /// <param name="listOfUsers">The list of users that the repository should return.</param>
        /// <returns>The mock unit of work for a User.</returns>
        private static Mock<GenericRepository<User>> GetMockUserRepository(IEnumerable<User> listOfUsers)
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(listOfUsers);
        }
    }
}
