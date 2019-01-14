using System;
using System.Collections.Generic;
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
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentCheckedOutViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDeleteUserDocumentCheckedOutValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentCheckedOutValidator> _mockDocumentCheckedOutValidator;

        /// <summary>
        /// Mock <see cref="IDocumentService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentService> _mockDocumentService;

        /// <summary>
        /// <see cref="User"/> with <see cref="Document"/>(s) checked out to them.
        /// </summary>
        private User _checkOutUser;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _checkOutUser = UserModels.GetValidUserWithAccount(5);
            _mockDocumentCheckedOutValidator = new Mock<IDeleteUserDocumentCheckedOutValidator>();
            _mockDocumentService = new Mock<IDocumentService>();
            var documents = new List<Document>()
            {
                DocumentModels.GetValidChangeProposal(1),
                DocumentModels.GetValidChangeProposal(2),
                DocumentModels.GetValidChangeProposal(3),
                DocumentModels.GetValidChangeProposal(4),
                DocumentModels.GetValidChangeProposal(5)
            };
            _mockDocumentService.Setup(s => s.GetCheckedOutDocumentsForUser(_checkOutUser)).Returns(documents);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/>, given a <see langword="null"/> <see cref="IDeleteUserDocumentCheckedOutValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserDocumentCheckedOutValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentCheckedOutViewModelBuilder(null, _mockDocumentService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserDocumentCheckedOutValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/> given a <see langword="null"/> <see cref="IDocumentService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentCheckedOutViewModelBuilder(_mockDocumentCheckedOutValidator.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.SetUser(User)"/>, given a <see langword="null"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void SetUser_GivenNull_ThrowsBuilderException()
        {
            try
            {
                var builder = GetInstantiatedBuilder();
                var model = builder
                    .SetUser(null)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.SetUser(User)"/>, given a <see cref="User"/>, it sets the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void SetUser_GivenUser_SetsUser()
        {
            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(UserModels.GetValidUserWithAccount(4))
                .Build();

            Assert.AreEqual(4, model.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.Build()"/> without calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.SetUser(User)"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutCallingSetUser_ThrowsBuilderException()
        {
            try
            {
                var builder = GetInstantiatedBuilder();
                var model = builder
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.Build()"/>, given a <see cref="User"/> that has <see cref="Document"/>(s) checked out to them, it returns a <see cref="DeleteUserDocumentCheckedOutViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatHasDocumentsCheckedOut_ReturnsViewModelWithActionsRequired()
        {
            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(_checkOutUser)
                .Build();

            Assert.AreEqual(_checkOutUser.Id, model.UserId);
            Assert.AreEqual(5, model.ActionsRequired);
            Assert.IsFalse(model.CanBeDeleted);
            Assert.AreEqual(5, model.Documents.Count());
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.Build()"/>, given a <see cref="User"/> that has no <see cref="Document"/>(s) checked out to them, it returns a <see cref="DeleteUserDocumentCheckedOutViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatHasNoDocumentsCheckedOut_ReturnsViewModelWithNoActionsRequired()
        {
            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(UserModels.GetValidUserWithAccount(3))
                .Build();

            Assert.AreEqual(3, model.UserId);
            Assert.AreEqual(0, model.ActionsRequired);
            Assert.IsTrue(model.CanBeDeleted);
            Assert.AreEqual(0, model.Documents.Count());
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutViewModelBuilder.SetDomainModel(DeleteUserDocumentCheckedOutRequest)"/>, given a domain model, it builds the <see cref="DeleteUserDocumentCheckedOutViewModel"/> using the <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenDomainModel_BuildsViewModelUsingDomainModel()
        {
            var builder = GetInstantiatedBuilder();
            var domainModel = DeleteUserModels.GetDocumentCheckedOutRequest(false);
            var model = builder
                .SetUser(UserModels.GetValidUserWithAccount(1))
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.CheckedOutDocuments.Count(), model.Documents.Count());
            Assert.AreEqual(domainModel.UserId, model.UserId);
        }

        /// <summary>
        /// Method for getting an instantiated <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/>.</returns>
        private DeleteUserDocumentCheckedOutViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserDocumentCheckedOutViewModelBuilder(_mockDocumentCheckedOutValidator.Object, _mockDocumentService.Object);
        }
    }
}
