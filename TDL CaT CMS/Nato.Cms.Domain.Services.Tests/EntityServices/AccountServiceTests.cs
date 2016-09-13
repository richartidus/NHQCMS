using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Unit tests for <see cref="AccountService"/>.
    /// </summary>
    [TestClass]
    public class AccountServiceTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="AccountService"/> throws if a null <see cref="INotificationService"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullNotificationService_Throws()
        {
            try
            {
                new AccountService(UnitOfWorkMocker.MockUnitOfWork().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("notificationService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the <see cref="AccountService.Delete"/> method throws if a null <see cref="Account"/> is provided.
        /// </summary>
        [TestMethod]
        public void Delete_Null_Throws()
        {
            var accountService = GetAccountService();

            try
            {
                accountService.Delete(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("account", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the <see cref="AccountService.Delete"/> method correctly calls delete on the repository.
        /// </summary>
        [TestMethod]
        public void Delete_Valid_Deletes()
        {
            var mockAccountRepository = UnitOfWorkMocker.MockAccountSetup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockAccountRepository.Object);

            var accountToDelete = AccountModels.GetValidAccount();
            var accountService = GetAccountService(mockUnitOfWork.Object);

            accountService.Delete(accountToDelete);

            mockAccountRepository.Verify(repository => repository.Delete(accountToDelete.Id));
        }

        /// <summary>
        /// Ensures the <see cref="AccountService.Delete"/> method notifies the user that their account has been
        /// deleted.
        /// </summary>
        [TestMethod]
        public void Delete_Valid_NotifiesUser()
        {
            var mockNotificationService = new Mock<INotificationService>();
            var accountService = GetAccountService(null, mockNotificationService.Object);
            var accountToDelete = AccountModels.GetValidAccount();

            accountService.Delete(accountToDelete);

            mockNotificationService.Verify(service => service.SendNotification(
                accountToDelete.User,
                accountToDelete.Group,
                Notification.Categories.Information,
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int?>()));
        }

        /// <summary>
        /// Ensures that if the user is the last <see cref="AccountRole.HeadOfDelegation"/> within a <see cref="Group"/>,
        /// true is returned.
        /// </summary>
        [TestMethod]
        public void IsLastHodOfParticipatingEntity_GivenLastHod_ReturnsTrue()
        {
            var mockNotificationService = new Mock<INotificationService>();
            var accountService = GetAccountService();
            var group = new Mock<Group>();
            var account = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation, 2);
            var accounts = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.User, 1),
                account.Object
            };

            group.Setup(mockGroup => mockGroup.Accounts).Returns(accounts);
            account.Setup(accountMock => accountMock.Group).Returns(group.Object);

            Assert.IsTrue(accountService.IsLastHodOfParticipatingEntity(account.Object));
        }

        /// <summary>
        /// Ensures that if the user is the last <see cref="AccountRole.HeadOfDelegation"/> within a <see cref="Group"/>,
        /// but is inactive, false is returned.
        /// </summary>
        [TestMethod]
        public void IsLastHodOfParticipatingEntity_GivenInactiveHod_ReturnsFalse()
        {
            var mockNotificationService = new Mock<INotificationService>();
            var accountService = GetAccountService();
            var group = new Mock<Group>();
            var account = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation, 2);
            var accounts = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.User, 1),
                account.Object
            };

            group.Setup(mockGroup => mockGroup.Accounts).Returns(accounts);
            account.Setup(accountMock => accountMock.Group).Returns(group.Object);
            account.Object.Status = AccountStatus.AwaitingActivation;

            Assert.IsFalse(accountService.IsLastHodOfParticipatingEntity(account.Object));
        }

        /// <summary>
        /// Ensures that if the user is one of multiple <see cref="AccountRole.HeadOfDelegation"/> within a <see cref="Group"/>
        /// </summary>
        [TestMethod]
        public void IsLastHodOfParticipatingEntity_GivenMultipleHods_ReturnsFalse()
        {
            var mockNotificationSevice = new Mock<INotificationService>();
            var accountService = GetAccountService();
            var group = new Mock<Group>();
            var account = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation, 2);
            var accounts = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.HeadOfDelegation, 1),
                account.Object
            };

            group.Setup(mockGroup => mockGroup.Accounts).Returns(accounts);
            account.Setup(accountMock => accountMock.Group).Returns(group.Object);

            Assert.IsFalse(accountService.IsLastHodOfParticipatingEntity(account.Object));
        }

        /// <summary>
        /// Creates a <see cref="AccountService"/> for use in tests.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to pass to the service. Null to use a populated mock.</param>
        /// <param name="notificationService">Notification service to pass to the service. Null to use a mock.</param>
        /// <returns>Created service.</returns>
        private static AccountService GetAccountService(
            UnitOfWork unitOfWork = null,
            INotificationService notificationService = null)
        {
            // If a unit of work has not been provided, use a populated mock one.
            if (unitOfWork == null)
            {
                var mockAccountRepository = UnitOfWorkMocker.MockAccountSetup();
                var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
                mockUnitOfWork.RegisterMockRepository(mockAccountRepository.Object);
                unitOfWork = mockUnitOfWork.Object;
            }

            // If a notification service has not been provided, use a mock one.
            if (notificationService == null)
            {
                notificationService = new Mock<INotificationService>().Object;
            }

            return new AccountService(unitOfWork, notificationService);
        }
    }
}
