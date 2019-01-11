using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserLastGroupManagerRequestBuilder"/>
    /// </summary>
    [TestClass]
    public class DeleteUserLastGroupManagerRequestBuilderTest
    {
        /// <summary>
        /// The <see cref="DeleteUserLastGroupManagerRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserLastGroupManagerRequestBuilder _builderToTest;

        /// <summary>
        /// A mock <see cref="IGroupService"/> to use in tests.
        /// </summary>
        private Mock<IGroupService> _mockGroupService;

        /// <summary>
        /// A mock <see cref="IAccountService"/> to use in tests.
        /// </summary>
        private Mock<IAccountService> _mockAccountService;

        /// <summary>
        /// The last group manager of all the <see cref="Group"/>(s) for use in tests.
        /// </summary>
        private User _lastGroupManager;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _lastGroupManager = UserModels.GetValidUser(2);
            _mockGroupService = new Mock<IGroupService>();
            _mockAccountService = new Mock<IAccountService>();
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

            _mockGroupService.Setup(s => s.GetAll(true)).Returns(groups.AsQueryable());
            _mockAccountService.Setup(s => s.GetGroupsWithLastInRoleForUser(_lastGroupManager, AccountRole.GroupManager)).Returns(groups.AsQueryable());
            _builderToTest = new DeleteUserLastGroupManagerRequestBuilder(_mockGroupService.Object, _mockAccountService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerRequestBuilder"/> and giving it null <see cref="IGroupService"/> it throws as <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIGroupService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastGroupManagerRequestBuilder(null, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("groupService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerRequestBuilder"/> and giving it null <see cref="IUserService"/> it throws as <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastGroupManagerRequestBuilder(_mockGroupService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var request = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerRequestBuilder.Build"/> given a <see cref="User"/> who is a last group manager, it returns an invalid <see cref="DeleteUserLastGroupManagerRequestBuilder"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsLastGroupManager_ReturnsInvalidRequestObject()
        {
            var request = _builderToTest
                .SetUser(_lastGroupManager)
                .Build();
            Assert.IsFalse(request.CanBeDeleted);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerRequestBuilder.Build"/> given a <see cref="User"/> who is a not last group manager, it returns a valid <see cref="DeleteUserLastGroupManagerRequestBuilder"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotLastGroupManager_ReturnsValidRequestObject()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var request = _builderToTest
                .SetUser(user)
                .Build();
            Assert.IsTrue(request.CanBeDeleted);
        }
    }
}
