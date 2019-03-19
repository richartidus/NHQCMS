using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentOriginatorRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentOriginatorRequestBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserDocumentOriginatorRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserDocumentOriginatorRequestBuilder _builderToTest;

        /// <summary>
        /// A mock <see cref="IImsDocumentService"/> for use in tests.
        /// </summary>
        private Mock<IImsDocumentService> _mockDocumentService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mockDocumentService = new Mock<IImsDocumentService>();
            _builderToTest = new DeleteUserDocumentOriginatorRequestBuilder(_mockDocumentService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentOriginatorRequestBuilder"/> and giving it a null <see cref="IImsDocumentService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIImsDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentOriginatorRequestBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocumentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorRequestBuilder.Build"/> given a <see cref="User"/> that is not an <see cref="ImsDocument.OriginatingUser"/>, it returns a valid <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotOriginator_ReturnsValidRequestObject()
        {
            var user = UserModels.GetValidSupportStaffUser();
            var request = _builderToTest
                .SetUser(user)
                .Build()
                as DeleteUserDocumentOriginatorRequest;

            Assert.IsTrue(request.CanBeDeleted);
            Assert.AreEqual(0, request.OriginatorsDocuments.Count());
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorRequestBuilder.Build"/> given a <see cref="User"/> that is an <see cref="ImsDocument.OriginatingUser"/>, it returns an invalid <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsAnOriginator_ReturnsInvalidRequestObject()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockDocumentService.Setup(s => s.GetOriginatorUserDocuments(user)).Returns(new[]
            {
                DocumentModels.GetValidImsmDocument(1),
                DocumentModels.GetValidImsmDocument(2),
                DocumentModels.GetValidImsmDocument(3)
            });

            var request = _builderToTest
                .SetUser(user)
                .Build()
                as DeleteUserDocumentOriginatorRequest;

            Assert.IsFalse(request.CanBeDeleted);
            Assert.IsTrue(request.OriginatorsDocuments.Count() == 3);
        }
    }
}
