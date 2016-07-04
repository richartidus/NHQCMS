using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="PendingAccountsViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class PendingAccountsViewModelBuilderTests
    {
        /// <summary>
        /// Test that providing a list of hod accounts stores the hod accounts in the view model constructed.
        /// </summary>
        [TestMethod]
        public void Build_GivenHodAccounts_ReturnsViewModelWithHodAccounts()
        {
            var account = new Account
            {
                User = UserModels.GetValidUser(),
                Status = AccountStatus.AwaitingApproval
            };
            var hodAccounts = new List<Account>
            {
                account,
                account,
                account
            };
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var accountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(new List<Account>());
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(accountRepository.Object);
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .WithHodAccounts(hodAccounts)
                .Build();

            foreach (var approvalRequest in viewModel.PendingHoDApprovals)
            {
                Assert.IsTrue(hodAccounts.Contains(approvalRequest.Account));
            }
        }

        /// <summary>
        /// Test that providing a null value for the hod accounts returns an empty list of <see cref="PendingAccountApprovalViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNullHodAccounts_ReturnsViewModelWithEmptyHodAccountsList()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .WithHodAccounts(new List<Account>())
                .Build();

            CollectionAssert.AreEqual(viewModel.PendingHoDApprovals, new List<Account>());
        }

        /// <summary>
        /// Test that not  calling the <see cref="PendingAccountsViewModelBuilder.WithHodAccounts(IEnumerable{Account})"/> before the
        /// <see cref="PendingAccountsViewModelBuilder.Build"/> method returns an empty list of <see cref="PendingAccountsViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNotCallingWithHodAccounts_ReturnsEmptyHodAccountsList()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .Build();

            CollectionAssert.AreEqual(viewModel.PendingHoDApprovals, new List<Account>());
        }

        /// <summary>
        /// Test that providing a list of manager accounts stores the manager accounts in the view model constructed.
        /// </summary>
        [TestMethod]
        public void Build_GivenManagerAccounts_ReturnsViewModelWithManagerAccounts()
        {
            var account = new Account
            {
                User = UserModels.GetValidUser(),
                Status = AccountStatus.AwaitingApproval
            };
            var managerAccounts = new List<Account>
            {
                account,
                account,
                account
            };
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var accountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(new List<Account>());
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(accountRepository.Object);
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .WithManagerAccounts(managerAccounts)
                .Build();

            foreach (var approvalRequest in viewModel.PendingManagerActivations)
            {
                Assert.IsTrue(managerAccounts.Contains(approvalRequest.Account));
            }
        }

        /// <summary>
        /// Test that providing a null value for the Manager accounts returns an empty list of <see cref="PendingAccountApprovalViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNullManagerAccounts_ReturnsViewModelWithEmptyManagerAccountsList()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .WithManagerAccounts(new List<Account>())
                .Build();

            CollectionAssert.AreEqual(viewModel.PendingManagerActivations, new List<Account>());
        }

        /// <summary>
        /// Test that not  calling the <see cref="PendingAccountsViewModelBuilder.WithManagerAccounts(IEnumerable{Account})"/> before the
        /// <see cref="PendingAccountsViewModelBuilder.Build"/> method returns an empty list of <see cref="PendingAccountsViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNotCallingWithManagerAccounts_ReturnsEmptyManagerAccountsList()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .Build();

            CollectionAssert.AreEqual(viewModel.PendingManagerActivations, new List<Account>());
        }

        /// <summary>
        /// Test that providing a list of support staff accounts stores the accounts in the view model constructed.
        /// </summary>
        [TestMethod]
        public void Build_GivenSupportStaffAccounts_ReturnsViewModelWithSupportStaffAccounts()
        {
            var account = new Account
            {
                User = UserModels.GetValidUser(),
                Status = AccountStatus.AwaitingApproval
            };
            var supportStaffAccounts = new List<Account>
            {
                account,
                account,
                account
            };
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var accountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(new List<Account>());
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(accountRepository.Object);
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .WithSuperUserAccounts(supportStaffAccounts)
                .Build();

            foreach (var approvalRequest in viewModel.PendingSuperUserActivations)
            {
                Assert.IsTrue(supportStaffAccounts.Contains(approvalRequest.Account));
            }
        }

        /// <summary>
        /// Test that providing a null value for the Support Staff accounts returns an empty list of <see cref="PendingAccountApprovalViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNullSupportStaffAccounts_ReturnsViewModelWithEmptySupportStaffAccountsList()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .WithSuperUserAccounts(new List<Account>())
                .Build();

            CollectionAssert.AreEqual(viewModel.PendingSuperUserActivations, new List<Account>());
        }

        /// <summary>
        /// Test that not  calling the <see cref="PendingAccountsViewModelBuilder.WithSuperUserAccounts(IEnumerable{Account})"/> before the
        /// <see cref="PendingAccountsViewModelBuilder.Build"/> method returns an empty list of <see cref="PendingAccountsViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNotCallingWithSupportStaffAccounts_ReturnsEmptySupportStaffAccountsList()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);

            var viewModel = builder
                .Build();

            CollectionAssert.AreEqual(viewModel.PendingSuperUserActivations, new List<Account>());
        }
    }
}
