using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Accounts
{
    /// <summary>
    /// Tests for the <see cref="DeleteAccountViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class DeleteAccountViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// as a constructor argument.
        /// </summary>
        [TestMethod]
        public void DeleteAccountViewModelBuilder_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteAccountViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a view model will construct the new view model using it.
        /// </summary>
        [TestMethod]
        public void Build_WithViewModel_CreatesWithViewModel()
        {
            var viewModel = new DeleteAccountViewModel()
            {
                AccountId = 2,
                GroupName = "Example Group",
                Role = AccountRole.GroupManager
            };

            var builder = new DeleteAccountViewModelBuilder(MockObject.Get<UnitOfWork>());

            var builtViewModel = builder.WithViewModel(viewModel).Build();

            Assert.AreEqual(viewModel, builtViewModel);
        }

        /// <summary>
        /// Ensures that providing an <see cref="Account"/> associates the properties correctly.
        /// </summary>
        [TestMethod]
        public void Build_WithAccount_CreatesWithAccountDetails()
        {
            var account = AccountModels.GetValidAccount();
            var builder = new DeleteAccountViewModelBuilder(MockObject.Get<UnitOfWork>());

            var builtViewModel = builder.WithAccount(account).Build();

            Assert.AreEqual(account.Id, builtViewModel.AccountId);
            Assert.AreEqual(account.Group.Name, builtViewModel.GroupName);
            Assert.AreEqual(account.Role, builtViewModel.Role);
            Assert.AreEqual(account.User.DisplayName, builtViewModel.UserDisplayName);
            Assert.AreEqual(account.User.Email, builtViewModel.UserEmail);
            Assert.AreEqual(account.User.Id, builtViewModel.UserId);
        }

        /// <summary>
        /// Ensures that providing a value to the <see cref="DeleteAccountViewModelBuilder.IsLastHod(bool)"/> method
        /// sets the <see cref="DeleteAccountViewModel.IsLastHod"/> property.
        /// </summary>
        [TestMethod]
        public void Build_WithLastHod_SetsLastHod()
        {
            var builder = new DeleteAccountViewModelBuilder(MockObject.Get<UnitOfWork>());

            var builtViewModel = builder.IsLastHod(true).Build();

            Assert.IsTrue(builtViewModel.IsLastHod);
        }

        /// <summary>
        /// Ensures that the <see cref="DeleteAccountViewModel.AvailableHods"/> select list is built, based on the
        /// number of suitable <see cref="AccountRole.User"/> accounts within the database.
        /// </summary>
        [TestMethod]
        public void Build_GivenAccount_BuildsAvailableHods()
        {
            var account = AccountModels.GetValidAccount(AccountRole.HeadOfDelegation, 1);
            var accounts = new List<Account>()
            {
                account,
                AccountModels.GetValidAccount(AccountRole.User, 2),
                AccountModels.GetValidAccount(AccountRole.User, 3),
                AccountModels.GetValidAccount(AccountRole.GroupManager, 4)
            };
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var mockAccountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts);
            mockUnitOfWork.RegisterMockRepository(mockAccountRepo.Object);
            var builder = new DeleteAccountViewModelBuilder(mockUnitOfWork.Object);

            var builtViewModel = builder.WithAccount(account).IsLastHod(true).Build();

            Assert.IsTrue(builtViewModel.AvailableHods.Count() == 2);
            Assert.IsFalse(builtViewModel.AvailableHods.Any(hod => hod.Value == account.Id.ToString()));
         }
    }
}
