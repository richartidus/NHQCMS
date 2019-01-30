using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserCollaborationOriginatorRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserCollaborationOriginatorRequestBuilderTests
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

            _mockCollaborationService.Setup(service => service.GetAllOpenCollaborationsForOriginator(_collaborationOriginatorUser)).Returns(collaborations.AsQueryable);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserCollaborationOriginatorRequestBuilder"/> with null <see cref="IDocumentCollaborationService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDocumentCollaborationService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserCollaborationOriginatorRequestBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorRequestBuilder.SetUser(User)"/>, given null, it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorRequestBuilder.SetUser(User)"/>, given a <see cref="User"/>, it sets the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void SetUser_GivenUser_SetsUser()
        {
            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(_collaborationOriginatorUser)
                .Build();

            Assert.AreEqual(_collaborationOriginatorUser.Id, model.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorRequestBuilder.SetUser(User)"/>, given a <see cref="User"/> that is an <see cref="DocumentCollaboration.OriginatorUser"/>, it returns an invalid <see cref="DeleteUserCollaborationOriginatorRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsCollaborationOriginator_ReturnsInvalidModel()
        {
            var builder = GetInstantiatedBuilder();
            var model = builder
                .SetUser(_collaborationOriginatorUser)
                .Build();

            Assert.IsFalse(model.CanBeDeleted);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserCollaborationOriginatorRequestBuilder.SetUser(User)"/>, given a <see cref="User"/> that is not <see cref="DocumentCollaboration.OriginatorUser"/> of any <see cref="DocumentCollaboration"/>, it returns a valid <see cref="DeleteUserCollaborationOriginatorRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotCollaborationOriginator_ReturnsInvalidModel()
        {
            var builder = GetInstantiatedBuilder();
            var user = UserModels.GetValidUserWithAccount(1);
            var model = builder
                .SetUser(user)
                .Build();

            Assert.IsTrue(model.CanBeDeleted);
        }

        /// <summary>
        /// Gets an instantiated <see cref="DeleteUserCollaborationOriginatorRequestBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserCollaborationOriginatorRequestBuilder"/>.</returns>
        private DeleteUserCollaborationOriginatorRequestBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserCollaborationOriginatorRequestBuilder(_mockCollaborationService.Object);
        }
    }
}
