using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentCheckedOutRequestBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDocumentService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentService> _mockDocumentService;

        /// <summary>
        /// Mock <see cref="IDeleteUserBackgroundTaskService"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserBackgroundTaskService> _mockDeleteUserBackgroundTaskService;

        /// <summary>
        /// A <see cref="User"/> with <see cref="Document"/>(s) checked out to them for use in tests.
        /// </summary>
        private User _checkOutUser;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Intialise()
        {
            _mockDocumentService = new Mock<IDocumentService>();
            _mockDeleteUserBackgroundTaskService = new Mock<IDeleteUserBackgroundTaskService>();
            _checkOutUser = UserModels.GetValidUserWithAccount(5);
            var documents = new List<Document>()
            {
                DocumentModels.GetValidChangeProposal(1),
                DocumentModels.GetValidChangeProposal(2),
                DocumentModels.GetValidChangeProposal(3),
                DocumentModels.GetValidChangeProposal(4),
                DocumentModels.GetValidChangeProposal(5)
            };
            _mockDocumentService.Setup(s => s.GetCheckedOutDocumentsForUser(_checkOutUser)).Returns(documents.AsEnumerable());
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/>, given a null <see cref="IDocumentService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentCheckedOutRequestBuilder(null, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutRequestBuilder.SetUser(User)"/>, given null, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void SetUser_GivenNull_ThrowsBuilderException()
        {
            var builder = GetInstantiatedBuilder();
            try
            {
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
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutRequestBuilder.SetUser(User)"/>, given a <see cref="User"/>, it sets the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void SetUser_GivenUser_SetsUser()
        {
            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(_checkOutUser)
                .Build();

            Assert.AreEqual(_checkOutUser.Id, model.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutRequestBuilder.SetUser(User)"/>, given a <see cref="User"/> that has <see cref="Document"/>(s) checked out to them, it returns an invalid <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatHasDocumentsCheckedOut_ReturnsInvalidModel()
        {
            var backgroundTask = new Models.BackgroundTasks.DeleteUserBackgroundTask();
            backgroundTask.CheckedOutDocuments.Add(new DeleteUserDocumentCheckedOutRecord());
            _mockDeleteUserBackgroundTaskService.Setup(s => s.HasActiveBackgroundTask(_checkOutUser)).Returns(true);
            _mockDeleteUserBackgroundTaskService.Setup(s => s.GetBackgroundTaskForUserPendingDeletion(_checkOutUser)).Returns(backgroundTask);

            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(_checkOutUser)
                .Build();

            Assert.IsFalse(model.CanBeDeleted);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutRequestBuilder.SetUser(User)"/>, given a <see cref="User"/> that has no <see cref="Document"/>(s) checked out to them, it returns a valid <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatHasNoDocumentsCheckedOut_ReturnsValidModel()
        {
            _mockDeleteUserBackgroundTaskService.Setup(s => s.HasActiveBackgroundTask(UserModels.GetValidUserWithAccount(2))).Returns(true);
            _mockDeleteUserBackgroundTaskService.Setup(s => s.GetBackgroundTaskForUserPendingDeletion(UserModels.GetValidUserWithAccount(2))).Returns(new Models.BackgroundTasks.DeleteUserBackgroundTask());

            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(UserModels.GetValidUserWithAccount(2))
                .Build();

            Assert.IsTrue(model.CanBeDeleted);
        }

        /// <summary>
        /// Gets an instantiated <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/>.</returns>
        private DeleteUserDocumentCheckedOutRequestBuilder GetInstantiatedBuilder()
        {
            _mockDeleteUserBackgroundTaskService.Setup(s => s.HasActiveBackgroundTask(_checkOutUser)).Returns(true);
            return new DeleteUserDocumentCheckedOutRequestBuilder(_mockDocumentService.Object, _mockDeleteUserBackgroundTaskService.Object);
        }
    }
}
