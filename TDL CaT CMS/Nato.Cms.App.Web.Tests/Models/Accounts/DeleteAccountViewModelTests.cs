using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Accounts
{
    /// <summary>
    /// Unit tests for <see cref="DeleteAccountViewModel"/>.
    /// </summary>
    [TestClass]
    public class DeleteAccountViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="DeleteAccountViewModel"/> throws if a null <see cref="Account"/> is
        /// provided.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new DeleteAccountViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("account", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DeleteAccountViewModel"/> correctly populates properties when a valid
        /// <see cref="Account"/> is passed in.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            // Arrange.
            var testAccount = AccountModels.GetValidAccount();

            // Act.
            var viewModel = new DeleteAccountViewModel(testAccount);

            // Assert.
            Assert.AreEqual(testAccount.Id, viewModel.AccountId);
            Assert.AreEqual(testAccount.User.Id, viewModel.UserId);
            Assert.AreEqual(testAccount.User.DisplayName, viewModel.UserDisplayName);
            Assert.AreEqual(testAccount.User.Email, viewModel.UserEmail);
            Assert.AreEqual(testAccount.Group.Name, viewModel.GroupName);
            Assert.AreEqual(testAccount.Role, viewModel.Role);
        }
    }
}
