using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserOriginatorOfCollaborationValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserOriginatorOfCollaborationValidatorTests
    {
        /// <summary>
        /// Mock <see cref="IDocumentCollaborationService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentCollaborationService> _mockCollaborationService;

        /// <summary>
        /// A <see cref="User"/> that is <see cref="DocumentCollaboration.OriginatorUser"/> for use in tests.
        /// </summary>
        private User _collaborationOriginatorUser;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mockCollaborationService = new Mock<IDocumentCollaborationService>();
            _collaborationOriginatorUser = UserModels.GetValidUserWithAccount(5);
            var collaborations = new List<DocumentCollaboration>()
            {
                DocumentCollaborationModels.GetCollaboration(DateTime.Today, 1),
                DocumentCollaborationModels.GetCollaboration(DateTime.Today, 2),
                DocumentCollaborationModels.GetCollaboration(DateTime.Today, 3),
                DocumentCollaborationModels.GetCollaboration(DateTime.Today, 4),
                DocumentCollaborationModels.GetCollaboration(DateTime.Today, 5),
            };

            foreach (var collaboration in collaborations)
            {
                collaboration.OriginatorUser = _collaborationOriginatorUser;
            }

            _mockCollaborationService.Setup(service => service.GetAll(false)).Returns(collaborations.AsQueryable);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserOriginatorOfCollaborationValidator"/> with null <see cref="IDocumentCollaborationService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullIDocumentCollaborationService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserOriginatorOfCollaborationValidator(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationValidator.CanBeDeleted(User)"/> given a <see cref="User"/> that is <see cref="DocumentCollaboration.OriginatorUser"/>, it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsCollaborationOriginator_ReturnsFalse()
        {
            var validator = GetInstantiatedValidator();
            Assert.IsFalse(validator.CanBeDeleted(_collaborationOriginatorUser));
        }


        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserOriginatorOfCollaborationValidator.CanBeDeleted(User)"/> given a <see cref="User"/> that is not <see cref="DocumentCollaboration.OriginatorUser"/> of any <see cref="DocumentCollaboration"/>, it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsCollaborationOriginator_ReturnsTrue()
        {
            var validator = GetInstantiatedValidator();
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Method for getting the instantiated <see cref="DeleteUserOriginatorOfCollaborationValidator"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserOriginatorOfCollaborationValidator"/>.</returns>
        private DeleteUserOriginatorOfCollaborationValidator GetInstantiatedValidator()
        {
            return new DeleteUserOriginatorOfCollaborationValidator(_mockCollaborationService.Object);
        }
    }
}
