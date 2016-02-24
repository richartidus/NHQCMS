using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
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
            var mockPasswordResetRepository = new Mock<GenericRepository<PasswordReset>>();
            mockPasswordResetRepository.Setup(repo => repo.Save(It.IsAny<PasswordReset>()));
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var mockUserRepository = GetMockUserRepository(listOfUsers);
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            var userPasswordReset = UserPasswordReset();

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
            var userPasswordReset = UserPasswordReset();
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
            var mockPasswordResetRepository = new Mock<GenericRepository<PasswordReset>>();
            mockPasswordResetRepository.Setup(repo => repo.Save(It.IsAny<PasswordReset>()));
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            var userPasswordReset = UserPasswordReset();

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
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            var userPasswordReset = UserPasswordReset();

            var key = Guid.NewGuid().ToString();
            var date = DateTime.UtcNow;

            userPasswordReset.SendPasswordResetEmail("example@example.com", key, date);

            mockPasswordResetRepository.Verify(repo => repo.Save(It.IsAny<PasswordReset>()), Times.Once);
        }

        /// <summary>
        /// Test that the date passed in is modified with the Password Reset Timeout.
        /// </summary>
        [TestMethod]
        public void SendPasswordResetEmail_GivenTime_AddPasswordResetTimeout()
        {
            var listOfUsers = new List<User>
            {
                new User { Email = "example@example.com" }
            };

            var key = Guid.NewGuid().ToString();
            var mins = GetPasswordResetTimeout();

            // Date passed in (representing DateTime.Now()).
            var expectedDate = new DateTime(1999, 12, 1, 0, mins, 0);

            var mockUserRepository = GetMockUserRepository(listOfUsers);
            var mockPasswordResetRepository = new Mock<GenericRepository<PasswordReset>>();
            mockPasswordResetRepository.Setup(repo => repo
                .Save(It.Is<PasswordReset>(passwordReset => passwordReset.Key == key && passwordReset.DateTime == expectedDate)));
            MockRepositoryFacade.RegisterMockRepository(mockUserRepository.Object);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = UserPasswordReset();

            // Date that we expect to be saved.
            userPasswordReset.SendPasswordResetEmail("example@example.com", key, new DateTime(1999, 12, 1, 0, 0, 0));

            mockPasswordResetRepository.Verify(repo => repo.Save(It.Is<PasswordReset>(i => i.Key == key && i.DateTime == expectedDate)), Times.Once);
        }

        /// <summary>
        /// Ensures that the <see cref="UserPasswordReset"/> ValidKey(key) method returns true on a valid key.
        /// </summary>
        [TestMethod]
        public void ValidateKey_GivenValidKey_ReturnsTrue()
        {
            var validKeys = new List<PasswordReset>
            {
                new PasswordReset(Guid.NewGuid().ToString(), DateTime.Now.AddMinutes(GetPasswordResetTimeout()), new User())
            };

            var mockPasswordResetRepository = GetMockPasswordResetRepository(validKeys);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = UserPasswordReset();

            Assert.IsTrue(userPasswordReset.ValidKey(validKeys.Single().Key));
        }

        /// <summary>
        /// Ensures that the <see cref="UserPasswordReset"/> ValidKey(key) method returns false on a valid key.
        /// </summary>
        [TestMethod]
        public void ValidateKey_GivenInvalidKey_ReturnsFalse()
        {
            var invalidKey = Guid.NewGuid().ToString();
            var mockPasswordResetRepository = GetMockPasswordResetRepository(new List<PasswordReset>());
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);

            var userPasswordReset = UserPasswordReset();

            Assert.IsFalse(userPasswordReset.ValidKey(invalidKey));
        }

        /// <summary>
        /// Ensure that given a key which has expired, return false.
        /// </summary>
        [TestMethod]
        public void ValidateKey_GivenKeyThatHasExpired_ReturnFalse()
        {
            var invalidKey = Guid.NewGuid().ToString();
            var list = new List<PasswordReset>
            {
                new PasswordReset(invalidKey, new DateTime(1997, 12, 12), new User())
            };
            var mockPasswordResetRepository = GetMockPasswordResetRepository(list);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);

            var userPasswordReset = UserPasswordReset();

            Assert.IsFalse(userPasswordReset.ValidKey(invalidKey));
        }

        /// <summary>
        /// Ensure that given a password, that the password is reset.
        /// </summary>
        [TestMethod]
        public void ResetPassword_GivenPassword_FetchesUserToResetPasswordFor()
        {
            var guid = Guid.NewGuid().ToString();
            var validKeys = new List<PasswordReset>
            {
                new PasswordReset(guid, DateTime.Now, new User())
            };
            var mockPasswordResetRepository = GetMockPasswordResetRepository(validKeys);
            mockPasswordResetRepository.Setup(
                mockPassword =>
                    mockPassword.Get(It.IsAny<Expression<Func<PasswordReset, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                    .Returns(validKeys);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = UserPasswordReset();

            userPasswordReset.ResetPassword("SomeNewPa55w0rd!", guid);

            mockPasswordResetRepository
                .Verify(repo => repo.Get(It.IsAny<Expression<Func<PasswordReset, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Ensure that given a password, that the password is reset.
        /// </summary>
        [TestMethod]
        public void ResetPassword_FetchingUser_HandlesNullReference()
        {
            var guid = Guid.NewGuid().ToString();
            var validKeys = new List<PasswordReset>
            {
                new PasswordReset(guid, DateTime.Now, new User())
            };
            var mockPasswordResetRepository = GetMockPasswordResetRepository(validKeys);
            mockPasswordResetRepository.Setup(
                mockPassword =>
                    mockPassword.Get(It.IsAny<Expression<Func<PasswordReset, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                    .Returns(validKeys);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = UserPasswordReset();

            try
            {
                userPasswordReset.ResetPassword("SomeNewPa55w0rd!", Guid.NewGuid().ToString());
            }
            catch (ArgumentNullException)
            {
                Assert.Fail($"{nameof(ArgumentNullException)} was thrown when no key was found.");
            }
        }

        /// <summary>
        /// Ensure that the password resets that have expired are cleaned up (set to archived).
        /// </summary>
        [TestMethod]
        public void ResetPassword_GivenExpiredResults_CleanUpBySettingToArchived()
        {
            var guid = Guid.NewGuid().ToString();
            var passwordReset = new PasswordReset(guid, new DateTime(1997, 1, 1), new User());
            var expiredKeys = new List<PasswordReset>
            {
                passwordReset
            };
            var mockPasswordResetRepository = GetMockPasswordResetRepository(expiredKeys);
            mockPasswordResetRepository
                .Setup((passwordResetRepository => passwordResetRepository
                .Save(It.IsAny<PasswordReset>())));
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = UserPasswordReset();

            userPasswordReset.ResetPassword("SomeNewPa55w0rd!", guid);

            mockPasswordResetRepository
                .Verify(repo => repo.Save(passwordReset), Times.AtLeastOnce);
        }

        /// <summary>
        /// Ensure that the null reference exception from a null list is handled.
        /// </summary>
        [TestMethod]
        public void ResetPassword_PasswordResetGet_HandlesNullReferenceException()
        {
            var guid = Guid.NewGuid().ToString();
            var passwordReset = new PasswordReset(guid, new DateTime(1997, 1, 1), new User());
            var expiredKeys = new List<PasswordReset>
            {
                passwordReset
            };
            var mockPasswordResetRepository = GetMockPasswordResetRepository(expiredKeys);
            MockRepositoryFacade.RegisterMockRepository(mockPasswordResetRepository.Object);
            var userPasswordReset = UserPasswordReset();

            try
            {
                userPasswordReset.ResetPassword("SomeNewPa55w0rd!", Guid.NewGuid().ToString());
            }
            catch (NullReferenceException)
            {
                Assert.Fail($"{nameof(NullReferenceException)} was not handled.");
            }
        }

        /// <summary>
        /// Get the Password Reset Timeout from the Web Configuration.
        /// </summary>
        /// <returns>Time to add in minuets.</returns>
        private static int GetPasswordResetTimeout()
        {
            return 30;
        }

        /// <summary>
        /// Mock a Password Reset Repository with a list of password resets.
        /// </summary>
        /// <param name="listOfPasswordResets">The list of password resets that the repository should return.</param>
        /// <returns>The mock unit of work for a PasswordReset.</returns>
        private static Mock<GenericRepository<PasswordReset>> GetMockPasswordResetRepository(
            IEnumerable<PasswordReset> listOfPasswordResets)
        {
            return RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<PasswordReset>,
                PasswordReset>(listOfPasswordResets);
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

        /// <summary>
        /// Creates a mock mail handler.
        /// </summary>
        /// <returns>Mocked mail handler.</returns>
        private static Mock<IMailHandler> GetMockMailHandler()
        {
            var mockMailHandler = new Mock<IMailHandler>();
            mockMailHandler
                .Setup(mailHandler => mailHandler.NewMailMessageFromSystem(It.IsAny<string>(), null))
                .Returns(new MailMessage());
            return mockMailHandler;
        }

        /// <summary>
        /// Gets a mocked <see cref="UserPasswordReset"/>.
        /// </summary>
        /// <returns>A mocked user password reset model.</returns>
        private UserPasswordReset UserPasswordReset()
        {
            return new UserPasswordReset(
                MockRepositoryFacade.Object,
                GetMockMailHandler().Object,
                new Mock<IUrlService>().Object,
                new Mock<ILogger>().Object,
                new Mock<IMembershipService>().Object,
                new Mock<IProfileService>().Object);
        }
    }
}
