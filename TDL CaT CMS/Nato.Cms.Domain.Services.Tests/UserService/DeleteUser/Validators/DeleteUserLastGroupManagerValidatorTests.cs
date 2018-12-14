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
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserLastGroupManagerValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserLastGroupManagerValidatorTests
    {
        /// <summary>
        /// Validator to test.
        /// </summary>
        private DeleteUserLastGroupManagerValidator _validatorToTest;

        /// <summary>
        /// The last manager of the <see cref="Group"/>(s) for the use in tests.
        /// </summary>
        private User _lastGroupManager;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _lastGroupManager = UserModels.GetValidUser(2);
            var groupService = new Mock<IGroupService>();
            var groups = new List<Group>();
            for (int i = 0; i < 3; i++)
            {
                var group = new Group("group" + i)
                {
                    Accounts = new List<Account>()
                };
                var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.GroupManager, _lastGroupManager.Id);
                _lastGroupManager.Accounts.Add(account);
                groups.Add(group);
            }

            groupService.Setup(s => s.GetAll(true)).Returns(groups.AsQueryable());
            _validatorToTest = new DeleteUserLastGroupManagerValidator(groupService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerValidator"/> with null <see cref="GroupService"/> it throws an <see cref="ArgumentNullException"/>
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullGroupService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserLastGroupManagerValidator(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("groupService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerValidator.IsValid(User)"></see> given <see cref="User"/> that is the last manager of the <see cref="Group"/>(s) it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsGroupLastManager_ReturnsFalse()
        {
            Assert.IsFalse(_validatorToTest.IsValid(_lastGroupManager));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerValidator.IsValid(User)"></see> given <see cref="User"/> that is not the last manager of any <see cref="Group"/> it returns <see langword="true"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsNotGroupLastManager_ReturnsTrue()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(_validatorToTest.IsValid(user));
        }
    }
}
