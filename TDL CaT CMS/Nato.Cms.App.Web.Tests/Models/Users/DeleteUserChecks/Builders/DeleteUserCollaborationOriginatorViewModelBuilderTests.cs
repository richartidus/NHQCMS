using System;
using System.Collections.Generic;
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
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserCollaborationOriginatorViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDocumentCollaborationService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentCollaborationService> _mockCollaborationService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockCollaborationService = new Mock<IDocumentCollaborationService>();
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/> and giving it a null <see cref="IDocumentCollaborationService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDocumentCollaborationService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserCollaborationOriginatorViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentCollaborationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorViewModelBuilder.Build"/>, without setting the <see cref="DeleteUserCollaborationOriginatorRequest"/> it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorViewModelBuilder.Build"/>, given a <see cref="User"/> that is not an <see cref="DocumentCollaboration.OriginatorUser"/>, it returns the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with no actions required.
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
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorViewModelBuilder.Build"/>, given an invalid <see cref="DeleteUserCollaborationOriginatorRequest"/>, it returns the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidDomainModel_ReturnsViewModelWithRequiredActions()
        {
            var collaborations = new List<DocumentCollaboration>()
            {
                DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddDays(1), 1),
                DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddDays(1), 2),
                DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddDays(1), 3)
            };

            _mockCollaborationService.Setup(s => s.GetAll(false))
                    .Returns(collaborations.AsQueryable());
            var user = collaborations[1].OriginatorUser;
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
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserCollaborationOriginatorRequest"/>, it returns the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with no actions required.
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
        /// Instantiates and returns the <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/>.</returns>
        private DeleteUserCollaborationOriginatorViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserCollaborationOriginatorViewModelBuilder(_mockCollaborationService.Object);
        }
    }
}