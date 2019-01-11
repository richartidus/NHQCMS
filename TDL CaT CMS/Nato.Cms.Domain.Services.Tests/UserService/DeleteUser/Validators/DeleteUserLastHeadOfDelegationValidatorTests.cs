using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserLastGroupManagerValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserLastHeadOfDelegationValidatorTests
    {
        /// <summary>
        /// Validator to test.
        /// </summary>
        private DeleteUserLastHeadOfDelegationValidator _validatorToTest;

        /// <summary>
        /// The last manager of the <see cref="Group"/>(s) for the use in tests.
        /// </summary>
        private User _lastHeadOfDelegation;

        /// <summary>
        /// Mock <see cref="IAccountService"/> for the user in tests.
        /// </summary>
        private Mock<IAccountService> _accountService;

        /// <summary>
        /// Mock <see cref="IGroupService"/> for the user in tests.
        /// </summary>
        private Mock<IGroupService> _groupService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _lastHeadOfDelegation = UserModels.GetValidUser(2);
            _groupService = new Mock<IGroupService>();
            _accountService = new Mock<IAccountService>();
            var groups = new List<Group>();
            for (int i = 0; i < 3; i++)
            {
                var group = new Group("group" + i)
                {
                    Accounts = new List<Account>()
                };
                var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.HeadOfDelegation, _lastHeadOfDelegation.Id);
                _lastHeadOfDelegation.Accounts.Add(account);
                groups.Add(group);
            }

            _groupService.Setup(s => s.GetAll(true)).Returns(groups.AsQueryable());
            _accountService.Setup(s => s.GetGroupsWithLastInRoleForUser(_lastHeadOfDelegation, AccountRole.HeadOfDelegation)).Returns(groups.AsQueryable);
            _validatorToTest = new DeleteUserLastHeadOfDelegationValidator(_groupService.Object, _accountService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastHeadOfDelegationValidator"/> with null <see cref="GroupService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullGroupService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserLastHeadOfDelegationValidator(null, _accountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("groupService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastHeadOfDelegationValidator"/> with null <see cref="AccountService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserLastHeadOfDelegationValidator(_groupService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerValidator.CanBeDeleted(User)"/> given <see cref="User"/> that is last <see cref="AccountRole.HeadOfDelegation"/> of any <see cref="Group"/> it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsGroupLastManager_ReturnsFalse()
        {
            Assert.IsFalse(_validatorToTest.CanBeDeleted(_lastHeadOfDelegation));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerValidator.CanBeDeleted(User)"></see> given <see cref="User"/> that is not last <see cref="AccountRole.HeadOfDelegation"/> of any <see cref="Group"/> it returns <see langword="true"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsNotGroupLastManager_ReturnsTrue()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(_validatorToTest.CanBeDeleted(user));
        }
    }
}
