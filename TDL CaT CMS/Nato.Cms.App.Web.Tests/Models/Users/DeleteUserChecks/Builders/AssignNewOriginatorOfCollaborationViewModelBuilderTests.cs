using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewOriginatorOfCollaborationViewModelBuilderTests
    {
        /// <summary>
        /// The mocked <see cref="IDeleteUserService"/> to instantiate the <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder"/> with.
        /// </summary>
        private Mock<IDeleteUserService> _mockDeleteUserService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockDeleteUserService = new Mock<IDeleteUserService>();
            _mockDeleteUserService.Setup(s => s.GetUsersForNewOriginatorOfCollaboration(It.IsAny<DocumentCollaboration>(), It.IsAny<User>()))
                .Returns(GetListOfUsers());
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder"/> and give it a null <see cref="IDeleteUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewOriginatorOfCollaborationViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder.Build"/>, without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewOriginatorOfCollaborationViewModelBuilder(_mockDeleteUserService.Object)
                    .SetCollaboration(DocumentCollaborationModels.GetCollaboration(DateTime.Today))
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = new AssignNewOriginatorOfCollaborationViewModelBuilder(_mockDeleteUserService.Object)
                .SetCollaboration(DocumentCollaborationModels.GetCollaboration(DateTime.Today))
                .SetUserBeingDeleted(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder.Build"/>, without setting the <see cref="DocumentCollaboration"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDocument_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewOriginatorOfCollaborationViewModelBuilder(_mockDeleteUserService.Object)
                    .SetUserBeingDeleted(UserModels.GetValidUserWithAccount(1))
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder.Build"/> and setting the <see cref="DocumentCollaboration"/>, it sets the <see cref="DocumentCollaboration"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingCollaboration_SetsDocument()
        {
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.Today);
            var viewModel = new AssignNewOriginatorOfCollaborationViewModelBuilder(_mockDeleteUserService.Object)
                .SetCollaboration(collaboration)
                .SetUserBeingDeleted(UserModels.GetValidUserWithAccount(1))
                .Build();

            Assert.AreEqual(collaboration.Id, viewModel.ContextId);
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder.Build"/>, given all the correct parameters, it returns a built <see cref="AssignNewUserViewModel"/> with the <see cref="SelectList"/> built as well.
        /// </summary>
        [TestMethod]
        public void Build_GivenAllParameters_BuildsViewModelSelectList()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = new AssignNewOriginatorOfCollaborationViewModelBuilder(_mockDeleteUserService.Object)
                .SetCollaboration(DocumentCollaborationModels.GetCollaboration(DateTime.Today))
                .SetUserBeingDeleted(user)
                .Build();

            Assert.IsNotNull(viewModel.NewUsers);
        }

        /// <summary>
        /// Gets a list of <see cref="User"/>s for use in tests.
        /// </summary>
        /// <returns>A list of <see cref="User"/>s for use in tests.</returns>
        private List<User> GetListOfUsers()
        {
            return new List<User>()
            {
                UserModels.GetValidUserWithAccount(1),
                UserModels.GetValidUserWithAccount(2),
                UserModels.GetValidUserWithAccount(3)
            };
        }
    }
}
