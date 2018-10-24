using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using CmsUserService = Nato.Cms.Domain.Services.EntityServices.UserService;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for <see cref="CmsUserService"/>
    /// </summary>
    [TestClass]
    public class UserServiceTests
    {
        /// <summary>
        /// Service to test.
        /// </summary>
        private Mock<CmsUserService> _userService;

        /// <summary>
        /// Mock service for use in test.
        /// </summary>
        private Mock<IAccountService> _mockAccountService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockAccountService = new Mock<IAccountService>();
            var unitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _userService = new Mock<CmsUserService>(unitOfWork.Object, _mockAccountService.Object, new Mock<IMembershipService>().Object);
        }

        /// <summary>
        /// Ensures that when calling DeleteUser(), it deletes the <see cref="User"/> along with any and all accounts.
        /// </summary>
        [TestMethod]
        public void DeleteUser_GivenUser_DeletesUserEntityAndAccounts()
        {
            var userToDelete = UserModels.GetValidUserWithAccount();
            _userService.Object.DeleteUser(userToDelete);
            _mockAccountService.Verify(service => service.DeleteAll(userToDelete), Times.Once, "Delete was not called for the number of times the user has accounts.");
            _userService.Verify(service => service.Archive(userToDelete, true), Times.Once, "Archive was not called.");
        }

        /// <summary>
        /// Ensures that when calling DeleteUser() and given a null <see cref="User"/> it throws an <see cref="ArgumentNullException"/>
        /// </summary>
        [TestMethod]
        public void DeleteUser_GivenNullUser_ThrowsArgumentNullException()
        {
            try
            {
                _userService.Object.DeleteUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)}, was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userToDelete", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling GetUserToDelete() given the Id of a valid <see cref="User"/> that passes validation, it returns the user.
        /// </summary>
        [TestMethod]
        public void GetUserToDelete_GivenIdOfEligibleUser_ReturnsUser()
        {
            var returnUser = UserModels.GetValidUserWithAccount(5);
            _userService.Setup(service => service.Get(returnUser.Id, false)).Returns(returnUser);

            // Will throw if the user being retrieved fails the ValidateUserCanBeDeleted check.
            var userToDelete = _userService.Object.GetUserToDelete(returnUser.Id);
        }

        /// <summary>
        /// Ensures that when calling GetUserToDelete() given the Id of a user that has no active account, it throws an <see cref="InvalidOperationException"/>.
        /// </summary>
        [TestMethod]
        public void GetUserToDelete_GivenIdOfUserWithNoAccounts_ThrowsInvalidOperationException()
        {
            var returnUser = UserModels.GetValidUser(5);
            _userService.Setup(service => service.Get(returnUser.Id, false)).Returns(returnUser);

            try
            {
                var userToDelete = _userService.Object.GetUserToDelete(5);
                Assert.Fail($"{nameof(InvalidOperationException)} was not thrown.");
            }
            catch (InvalidOperationException)
            {
                // Nothing to do, expected behaviour was observed.
            }
        }
    }
}
