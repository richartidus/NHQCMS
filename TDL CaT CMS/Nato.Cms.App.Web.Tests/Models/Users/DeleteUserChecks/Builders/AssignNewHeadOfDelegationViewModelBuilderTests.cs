using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewHeadOfDelegationViewModelBuilderTests
    {
        /// <summary>
        /// Mocked <see cref="IUserService"/> to instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> with.
        /// </summary>
        private Mock<IUserService> _mockUserService;

        /// <summary>
        /// Mocked <see cref="IAccountService"/> to instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> with.
        /// </summary>
        private Mock<IAccountService> _mockAccountService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUserService = new Mock<IUserService>();
            _mockAccountService = new Mock<IAccountService>();
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> given null <see cref="IUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewHeadOfDelegationViewModelBuilder(null, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> given null <see cref="IAccountService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }
    }
}
