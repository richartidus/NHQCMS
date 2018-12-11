using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentOriginatorViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDeleteUserService"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserService> _mockDeleteUserService;

        /// <summary>
        /// Mock <see cref="IDeleteUserDocumentOriginatorValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentOriginatorValidator> _mockDocumentOriginatorValidator;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockDocumentOriginatorValidator = new Mock<IDeleteUserDocumentOriginatorValidator>();
            _mockDeleteUserService = new Mock<IDeleteUserService>();
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/> and giving it a null <see cref="IDeleteUserDocumentOriginatorValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserDocumentOriginatorValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentOriginatorViewModelBuilder(null, new Mock<IDeleteUserService>().Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserDocumentOriginatorValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/> and giving it a null <see cref="IDeleteUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentOriginatorViewModelBuilder(new Mock<IDeleteUserDocumentOriginatorValidator>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorViewModelBuilder.Build"/> without setting the <see cref="User"/> it throws a <see cref="BuilderException"/>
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
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorViewModelBuilder.Build"/> without setting the <see cref="DeleteUserDocumentOriginatorRequest"/> it throws a <see cref="BuilderException"/>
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
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorViewModelBuilder.Build"/>, given a <see cref="User"/> that is an <see cref="ImsDocument.OriginatingUser"/>, it returns the <see cref="DeleteUserDocumentOriginatorViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsDocumentOriginator_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockDocumentOriginatorValidator.Setup(v => v.IsValid(user)).Returns(false);
            _mockDeleteUserService.Setup(s => s.GetOriginatorUserDocuments(user)).Returns(new[]
            {
                DocumentModels.GetValidImsmDocument(1),
                DocumentModels.GetValidImsmDocument(2),
                DocumentModels.GetValidImsmDocument(3)
            });

            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.AreEqual(3, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Documents);
            Assert.IsTrue(viewModel.RequiresAction);
            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorViewModelBuilder.Build"/>, given a <see cref="User"/> that is not an <see cref="ImsDocument.OriginatingUser"/>, it returns the <see cref="DeleteUserDocumentOriginatorViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotDocumentOriginator_ReturnsViewModelWithNoActionsRequired()
        {
            var viewModel = GetInstantiatedBuilder()
                .SetUser(UserModels.GetValidUserWithAccount(1))
                .Build();

            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(0, viewModel.Documents.Count());
            Assert.IsFalse(viewModel.RequiresAction);
            Assert.AreEqual(1, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorViewModelBuilder.Build"/>, given an invalid <see cref="DeleteUserDocumentOriginatorRequest"/>, it returns the <see cref="DeleteUserDocumentOriginatorViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidDomainModel_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetDocumentOriginatorRequest(false))
                .Build();

            Assert.AreEqual(3, viewModel.ActionsRequired);
            Assert.AreEqual(3, viewModel.Documents.Count());
            Assert.IsTrue(viewModel.RequiresAction);
            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserDocumentOriginatorRequest"/>, it returns the <see cref="DeleteUserDocumentOriginatorViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidDomainModel_ReturnsViewModelNoActionsRequired()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetDocumentOriginatorRequest())
                .Build();

            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(0, viewModel.Documents.Count());
            Assert.IsFalse(viewModel.RequiresAction);
            Assert.AreEqual(1, viewModel.UserId);
        }

        /// <summary>
        /// Instantiates and returns the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/></returns>
        private DeleteUserDocumentOriginatorViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserDocumentOriginatorViewModelBuilder(_mockDocumentOriginatorValidator.Object, _mockDeleteUserService.Object);
        }
    }
}
