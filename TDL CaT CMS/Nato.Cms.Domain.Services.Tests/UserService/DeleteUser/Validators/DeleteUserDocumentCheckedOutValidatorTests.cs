using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentCheckedOutValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentCheckedOutValidatorTests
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
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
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
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentCheckedOutValidator"/>, given a null <see cref="IDocumentService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullIDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserDocumentCheckedOutValidator(null, _mockDeleteUserBackgroundTaskService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutValidator.CanBeDeleted(User)"/> given a <see cref="User"/> that has <see cref="Document"/>(s) checked out, it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatHasDocumentsCheckedOut_ReturnsFalse()
        {
            var backgroundTask = new Models.BackgroundTasks.DeleteUserBackgroundTask();
            backgroundTask.CheckedOutDocuments.Add(new DeleteUserDocumentCheckedOutRecord());
            _mockDeleteUserBackgroundTaskService.Setup(s => s.HasActiveBackgroundTask(_checkOutUser)).Returns(true);
            _mockDeleteUserBackgroundTaskService.Setup(s => s.GetBackgroundTaskForUserPendingDeletion(_checkOutUser)).Returns(backgroundTask);
            var validator = GetInstantiatedValidator();
            Assert.IsFalse(validator.CanBeDeleted(_checkOutUser));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentCheckedOutValidator.CanBeDeleted(User)"/> given a <see cref="User"/> that has no <see cref="Document"/>(s) checked out, it returns <see langword="true"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatHasNoDocumentsCheckedOut_ReturnsTrue()
        {
            var backgroundTask = new Models.BackgroundTasks.DeleteUserBackgroundTask();
            _mockDeleteUserBackgroundTaskService.Setup(s => s.HasActiveBackgroundTask(UserModels.GetValidUserWithAccount(1))).Returns(true);
            _mockDeleteUserBackgroundTaskService.Setup(s => s.GetBackgroundTaskForUserPendingDeletion(UserModels.GetValidUserWithAccount(1))).Returns(backgroundTask);
            var validator = GetInstantiatedValidator();
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Method for getting the instantiated <see cref="DeleteUserDocumentCheckedOutValidator"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserDocumentCheckedOutValidator"/>.</returns>
        private DeleteUserDocumentCheckedOutValidator GetInstantiatedValidator()
        {
            return new DeleteUserDocumentCheckedOutValidator(_mockDocumentService.Object, _mockDeleteUserBackgroundTaskService.Object);
        }
    }
}
