using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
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
            var mockLogger = new Mock<ILogger>();
            var mockUnitOfWork = new Mock<GenericRepository<User>>();
            var listOfUsers = new List<User>
            {
                new User { Email = "example@example.com" }
            };
            mockUnitOfWork.Setup(unitOfWork => unitOfWork
                .Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(listOfUsers);
            var key = Guid.NewGuid();
            var expireTime = DateTime.UtcNow;
            MockRepositoryFacade.RegisterMockRepository(mockUnitOfWork.Object);
            var userPasswordReset = new UserPasswordReset(mockLogger.Object, MockRepositoryFacade.Object);

            userPasswordReset.SendPasswordResetEmail("example@example.com", key, expireTime);

            mockUnitOfWork.Verify(
                unitOfWork =>
                    unitOfWork.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()));
        }

        /// <summary>
        /// Check that only users who exist are sent emails.
        /// </summary>
        [TestMethod]
        public void SendPasswordResetEmail_GivenInvalidEmailAddress_ThrowsUserNotFoundException()
        {
            var mockLogger = new Mock<ILogger>();
            var mockUnitOfWork = new Mock<GenericRepository<User>>();
            var listOfUsers = new List<User>();
            mockUnitOfWork
                .Setup(unitOfWork => unitOfWork
                    .Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(listOfUsers);
            var key = Guid.NewGuid();
            var expireTime = DateTime.UtcNow;
            MockRepositoryFacade.RegisterMockRepository(mockUnitOfWork.Object);
            var userPasswordReset = new UserPasswordReset(mockLogger.Object, MockRepositoryFacade.Object);

            try
            {
                userPasswordReset.SendPasswordResetEmail("example@example.com", key, expireTime);

                Assert.Fail("UserNotFoundException was not thrown!");
            }
            catch (UserNotFoundException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }
    }
}
