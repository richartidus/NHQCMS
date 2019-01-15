using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserOriginatorOfCollaborationViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDocumentCollaborationService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentCollaborationService> _mockCollaborationService;

        /// <summary>
        /// Mock <see cref="IDeleteUserOriginatorOfCollaborationValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserOriginatorOfCollaborationValidator> _mockValidator;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockCollaborationService = new Mock<IDocumentCollaborationService>();
            _mockValidator = new Mock<IDeleteUserOriginatorOfCollaborationValidator>();
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/> and giving it a null <see cref="IDocumentCollaborationService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDocumentCollaborationService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserOriginatorOfCollaborationViewModelBuilder(
                    null,
                    _mockValidator.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentCollaborationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/> and giving it a null <see cref="IDeleteUserOriginatorOfCollaborationValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserOriginatorOfCollaborationValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserOriginatorOfCollaborationViewModelBuilder(
                    _mockCollaborationService.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("originatorOfCollaborationValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder.Build"/> without setting the <see cref="User"/> it throws a <see cref="BuilderException"/>
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder.Build"/> without setting the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> it throws a <see cref="BuilderException"/>
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }


        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder.Build"/>, given a <see cref="User"/> that is not an <see cref="DocumentCollaboration.OriginatorUser"/>, it returns the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotCollaborationOriginator_ReturnsViewModelWithNoActionsRequired()
        {
            var viewModel = GetInstantiatedBuilder()
                .SetUser(UserModels.GetValidUserWithAccount(1))
                .Build();

            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(0, viewModel.Collaborations.Count());
            Assert.IsTrue(viewModel.CanBeDeleted);
            Assert.AreEqual(1, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder.Build"/>, given an invalid <see cref="DeleteUserOriginatorOfCollaborationRequest"/>, it returns the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidDomainModel_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetCollaborationtOriginatorRequest(false))
                .Build();

            Assert.AreEqual(3, viewModel.ActionsRequired);
            Assert.AreEqual(3, viewModel.Collaborations.Count());
            Assert.IsFalse(viewModel.CanBeDeleted);
            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserOriginatorOfCollaborationRequest"/>, it returns the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidDomainModel_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetCollaborationtOriginatorRequest())
                .Build();

            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(0, viewModel.Collaborations.Count());
            Assert.IsTrue(viewModel.CanBeDeleted);
            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Instantiates and returns the <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/></returns>
        private DeleteUserOriginatorOfCollaborationViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserOriginatorOfCollaborationViewModelBuilder(
                _mockCollaborationService.Object,
                _mockValidator.Object);
        }
    }
}
