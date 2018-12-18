using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Mock account repository.
        /// </summary>
        private Mock<GenericRepository<Account>> _mockAccountRepository;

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
            var accountService = GetAccountService(null, null);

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
            var accountService = GetAccountService(mockUnitOfWork.Object, null);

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
        /// Ensures that when calling DeleteAll, it deletes all the accounts of the given user iteratively.
        /// </summary>
        [TestMethod]
        public void DeleteAll_GivenUserWithFiveAccounts_DeletesAllFiveAccounts()
        {
            _mockAccountRepository = UnitOfWorkMocker.MockAccountSetup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(_mockAccountRepository.Object);

            var accountService = new Mock<AccountService>(mockUnitOfWork.Object, new Mock<INotificationService>().Object).As<IAccountService>();
            accountService.CallBase = true;

            var userWithAccounts = UserModels.GetValidUser();
            userWithAccounts.Accounts = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.User, 1),
                AccountModels.GetValidAccount(AccountRole.User, 2),
                AccountModels.GetValidAccount(AccountRole.User, 3),
                AccountModels.GetValidAccount(AccountRole.User, 4),
                AccountModels.GetValidAccount(AccountRole.User, 5)
            };

            accountService.Object.DeleteAll(userWithAccounts);
            foreach (var account in userWithAccounts.Accounts)
            {
                _mockAccountRepository.Verify(service => service.Delete(account.Id), Times.Once, $"Delete was not called for the account with the Id of: {account.Id}");
            }
        }

        /// <summary>
        /// Ensures the <see cref="AccountService.DeleteWithNewHod(Account, Account)"/> throws an <see cref="ArgumentNullException"/>
        /// if null is provided as the Head of Delegation account.
        /// </summary>
        [TestMethod]
        public void DeleteWithNewHod_GivenNullHodAccount_ThrowsArgumentNullException()
        {
            var service = GetAccountService(null, null);
            try
            {
                service.DeleteWithNewHod(AccountModels.GetValidAccount(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("userAccount", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the <see cref="AccountService.DeleteWithNewHod(Account, Account)"/> throws an <see cref="ArgumentNullException"/>
        /// if null is provided as the new account.
        /// </summary>
        [TestMethod]
        public void DeleteWithHod_GivenNullAccount_ThrowsArgumentNullException()
        {
            var service = GetAccountService(null, null);
            try
            {
                service.DeleteWithNewHod(null, AccountModels.GetValidAccount());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("accountToDelete", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures a <see cref="ModelInvalidException"/> is thrown when an invalid account is provided as a new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void DeleteWithHod_GivenInvalidHodAccount_ThrowsModelInvalidException()
        {
            var service = GetAccountService(null, null);
            var accountToDelete = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            var userAccount = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation, 2);
            try
            {
                service.DeleteWithNewHod(accountToDelete, userAccount);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("SelectedHod"));
            }
        }

        /// <summary>
        /// Ensures that providing valid <see cref="Account"/> objects will call the <see cref="GenericRepository{TEntity}.Delete(int)"/>
        /// method.
        /// </summary>
        [TestMethod]
        public void DeleteWithHod_GivenAccounts_DeletesAccount()
        {
            var service = GetAccountService(null, null);
            var accountToDelete = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            var userAccount = AccountModels.GetValidAccount(AccountRole.User, 2);

            service.DeleteWithNewHod(accountToDelete, userAccount);

            _mockAccountRepository.Verify(repo => repo.Delete(accountToDelete.Id), Times.Once);
        }

        /// <summary>
        /// Ensures that providing valid <see cref="Account"/> objects will call the <see cref="GenericRepository{TEntity}.Save(TEntity)"/>
        /// method, with the <see cref="Account.Role"/> set to <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [TestMethod]
        public void DeleteWithHod_GivenAccounts_SetsNewHod()
        {
            var service = GetAccountService(null, null);
            var accountToDelete = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            var userAccount = AccountModels.GetValidAccount(AccountRole.User, 2);

            service.DeleteWithNewHod(accountToDelete, userAccount);

            userAccount.Role = AccountRole.HeadOfDelegation;

            _mockAccountRepository.Verify(repo => repo.Save(userAccount), Times.Once);
        }

        /// <summary>
        /// Ensures that providing valid <see cref="Account"/> objects will send the user that the account was deleted for
        /// a notification.
        /// </summary>
        [TestMethod]
        public void DeleteWithHod_GivenAccounts_NotifiesUserOfDelete()
        {
            var mockNotificationService = new Mock<INotificationService>();
            var service = GetAccountService(null,mockNotificationService.Object);
            var accountToDelete = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            var userAccount = AccountModels.GetValidAccount(AccountRole.User, 2);

            service.DeleteWithNewHod(accountToDelete, userAccount);

            mockNotificationService.Verify(notificationService => notificationService.SendNotification(
              accountToDelete.User,
              accountToDelete.Group,
              Notification.Categories.Information,
              It.IsAny<string>(),
              It.IsAny<string>(),
              It.IsAny<string>(),
              It.IsAny<int?>()));
        }

        /// <summary>
        /// Ensures that providing valid <see cref="Account"/> objects will send the user that the account was modified for
        /// a notification.
        /// </summary>
        [TestMethod]
        public void DeleteWithHod_GivenAccounts_NotifiesUserOfAccountRoleChange()
        {
            var mockNotificationService = new Mock<INotificationService>();
            var service = GetAccountService(null,mockNotificationService.Object);
            var accountToDelete = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation);
            var userAccount = AccountModels.GetValidAccount(AccountRole.User, 2);

            service.DeleteWithNewHod(accountToDelete, userAccount);

            mockNotificationService.Verify(notificationService => notificationService.SendNotification(
              userAccount.User,
              userAccount.Group,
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
            var accountService = GetAccountService(null, null);
            var group = new Mock<Group>();
            var account = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation, 2);
            var accounts = new List<Account>
            {
                AccountModels.GetValidAccount(AccountRole.User),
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
            var accountService = GetAccountService(null,null);
            var group = new Mock<Group>();
            var account = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation, 2);
            var accounts = new List<Account>
            {
                AccountModels.GetValidAccount(AccountRole.User),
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
            var accountService = GetAccountService(null,null);
            var group = new Mock<Group>();
            var account = AccountModels.GetValidAccountMock(AccountRole.HeadOfDelegation, 2);
            var accounts = new List<Account>
            {
                AccountModels.GetValidAccount(AccountRole.HeadOfDelegation),
                account.Object
            };

            group.Setup(mockGroup => mockGroup.Accounts).Returns(accounts);
            account.Setup(accountMock => accountMock.Group).Returns(group.Object);

            Assert.IsFalse(accountService.IsLastHodOfParticipatingEntity(account.Object));
        }


        /// <summary>
        /// Ensures that given <see cref="User"/> with no accounts in given role, returns empty collection.
        /// </summary>
        [TestMethod]
        public void GetGroupsWithLastInRoleForUser_GivenUserWithNoAccountsInRole_ReturnsEmptyCollection()
        {
            var accountService = GetAccountService(null, null);
            var user = UserModels.GetValidUserWithAccount(1);
            var emptyCollectionForTest = new List<Group>();
            var groups = accountService.GetGroupsWithLastInRoleForUser(user, AccountRole.HeadOfDelegation);
            Assert.IsTrue(groups.Count() == 0);
        }

        /// <summary>
        /// Ensures that given <see cref="User"/> with no accounts in given role, returns empty collection.
        /// </summary>
        [TestMethod]
        public void GetGroupsWithLastInRoleForUser_GivenUserWithValidAccountsInRole_ReturnsCorrectResults()
        {
            var accountService = GetAccountService(null, null);
            var userWithAccounts = UserModels.GetValidUser();
            userWithAccounts.Accounts = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.GroupManager, 1),
                AccountModels.GetValidAccount(AccountRole.GroupManager, 2),
                AccountModels.GetValidAccount(AccountRole.GroupManager, 3),
                AccountModels.GetValidAccount(AccountRole.GroupManager, 4),
                AccountModels.GetValidAccount(AccountRole.GroupManager, 5)
            };
            var groupsAsManager = accountService.GetGroupsWithLastInRoleForUser(userWithAccounts, AccountRole.GroupManager);
            Assert.IsTrue(groupsAsManager.Count() == 5);
        }

        /// <summary>
        /// Creates a <see cref="AccountService"/> for use in tests.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to pass to the service. Null to use a populated mock.</param>
        /// <param name="notificationService">Notification service to pass to the service. Null to use a mock.</param>
        /// <returns>Created service.</returns>
        private AccountService GetAccountService(
            UnitOfWork unitOfWork,
            INotificationService notificationService)
        {
            var work = unitOfWork;
            var notification = notificationService;
            // If a unit of work has not been provided, use a populated mock one.
            if (unitOfWork == null)
            {
                _mockAccountRepository = UnitOfWorkMocker.MockAccountSetup();
                var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
                mockUnitOfWork.RegisterMockRepository(_mockAccountRepository.Object);
                work = mockUnitOfWork.Object;
            }

            // If a notification service has not been provided, use a mock one.
            if (notificationService == null)
            {
                notification = new Mock<INotificationService>().Object;
            }

            return new AccountService(work, notification);
        }
    }
}

