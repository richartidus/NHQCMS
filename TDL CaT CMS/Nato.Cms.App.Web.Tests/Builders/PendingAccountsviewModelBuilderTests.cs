using Nato.Cms.App.Web.Builders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="PendingAccountsViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class PendingAccountsviewModelBuilderTests
    {
        [TestMethod]
        public void Build_GivenHodAccounts_ReturnsViewModelWithHodAccounts()
        {
            var hodAccounts = new List<Account>()
            {
                new Account(),
                new Account(),
                new Account()
            };
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var builder = new PendingAccountsViewModelBuilder(mockUnitOfWork.Object);
            var viewModel = builder
                .CreateViewModel()
                .WithHodAccounts(hodAccounts)
                .Build();

            Assert.AreEqual(hodAccounts, viewModel.PendingHoDApprovals);
        }
    }
}
