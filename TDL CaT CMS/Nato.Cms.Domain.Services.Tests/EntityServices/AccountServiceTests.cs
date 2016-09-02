using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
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
        /// Ensures the <see cref="AccountService.Delete"/> method throws if a null <see cref="Account"/> is provided.
        /// </summary>
        [TestMethod]
        public void Delete_Null_Throws()
        {
            var accountService = new AccountService(new Mock<UnitOfWork>().Object);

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
            var accountService = new AccountService(mockUnitOfWork.Object);

            accountService.Delete(accountToDelete);

            mockAccountRepository.Verify(repository => repository.Delete(accountToDelete.Id));
        }
    }
}
