using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentOriginatorValidator"/>
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentOriginatorValidatorTests
    {
        /// <summary>
        /// The validator to test.
        /// </summary>
        private IDeleteUserDocumentOriginatorValidator _validatorToTest;

        /// <summary>
        /// The <see cref="ImsDocument.OriginatingUser"/> of all the <see cref="ImsDocument"/> for use in tests.
        /// </summary>
        private User _originatorUser;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _originatorUser = UserModels.GetValidUserWithAccount(25);
            var service = new Mock<IImsDocumentService>();
            var documents = new List<ImsDocument>()
            {
                DocumentModels.GetValidImsmDocument(1).AssignNewOriginatorUser(_originatorUser),
                DocumentModels.GetValidImsmDocument(2).AssignNewOriginatorUser(_originatorUser),
                DocumentModels.GetValidImsmDocument(3).AssignNewOriginatorUser(_originatorUser)
            };
            service.Setup(s => s.GetOriginatorUserDocuments(_originatorUser)).Returns(documents);
            _validatorToTest = new DeleteUserDocumentOriginatorValidator(service.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentOriginatorValidator"/> given a null <see cref="IImsDocumentService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IntantiateValidator_GivenNullImsDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserDocumentOriginatorValidator(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocumentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorValidator.IsValid(User)"/> given a <see cref="User"/> that is an <see cref="ImsDocument.OriginatingUser"/>, it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsOriginator_ReturnsFalse()
        {
            Assert.IsFalse(_validatorToTest.IsValid(_originatorUser));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentOriginatorValidator.IsValid(User)"/> given a <see cref="User"/> that is not an <see cref="ImsDocument.OriginatingUser"/>, it returns <see langword="true"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsNotOriginator_ReturnsTrue()
        {
            var user = UserModels.GetValidUserWithAccount();
            Assert.IsTrue(_validatorToTest.IsValid(user));
        }
    }
}
