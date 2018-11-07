using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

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
        private DeleteUserDocumentOriginatorValidator _validatorToTest;

        /// <summary>
        /// The originator user.
        /// </summary>
        private User _originatorUser;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _originatorUser = UserModels.GetValidUserWithAccount(400);
            var documents = new List<ImsDocument>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            // Makes 5 documents.
            for (int i = 0; i < 5; i++)
            {
                // Newing up document so that the originator can be set.
                var doc = GetDocument();
                documents.Add(doc);
            }

            var mockUserRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User> {
                    UserModels.GetValidUserWithAccount(1),
                    UserModels.GetValidUserWithAccount(2),
                    UserModels.GetValidUserWithAccount(3),
                    UserModels.GetValidUserWithAccount(4),
                    UserModels.GetValidUserWithAccount(5)
                });
            var mockDocumentRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ImsDocument>, ImsDocument>(documents);
            mockUnitOfWork.RegisterMockRepository(mockDocumentRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockUserRepo.Object);
            _validatorToTest = new DeleteUserDocumentOriginatorValidator(mockUnitOfWork.Object, GetPermissionChecker());
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentOriginatorValidator"/> given a null <see cref="UnitOfWork"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IntantiateValidator_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserDocumentOriginatorValidator(null, GetPermissionChecker());
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentOriginatorValidator"/> given a null <see cref="PermissionChecker"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IntantiateValidator_GivenNullPermissionChecker_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserDocumentOriginatorValidator(new Mock<UnitOfWork>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("permissionChecker", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling GetOriginatorsDocuments() given an originator, it returns documents.
        /// </summary>
        [TestMethod]
        public void GetOriginatorsDocuments_GivenOriginator_ReturnsDocuments()
        {
            var documents = _validatorToTest.GetOriginatorsDocuments(_originatorUser);
            foreach (var document in documents)
            {
                Assert.AreEqual(_originatorUser, document.OriginatingUser);
                Assert.IsNotNull(document);
            }
        }

        /// <summary>
        /// Ensures that when calling GetOriginatorsDocuments() given a user that is not an originator of any documents, it returns an empty list.
        /// </summary>
        [TestMethod]
        public void GetOriginatorsDocuments_GivenUserThatIsNotOriginator_ReturnsNoDocuments()
        {
            var documents = _validatorToTest.GetOriginatorsDocuments(UserModels.GetValidUserWithAccount());
            Assert.AreEqual(0, documents.Count());
        }

        /// <summary>
        /// Ensures that when calling ValidateNewUserAssigned() given an invalid user, it throws an <see cref="InvalidUserAssignedException"/>.
        /// </summary>
        [TestMethod]
        public void ValidateNewUserAssigned_GivenInvalidUser_ThrowsInvalidUserAssignedException()
        {
            try
            {
                _validatorToTest.ValidateNewUserAssigned(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUserWithAccount());
                Assert.Fail($"{nameof(InvalidUserAssignedException)} was not thrown");
            }
            catch (InvalidUserAssignedException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling ValidateNewUSerAssigned() given a user that is valid, it does not throw an <see cref="InvalidUserAssignedException"/>.
        /// </summary>
        [TestMethod]
        public void ValidateNewUserAssigned_GivenValidUser_DoesNotThrowInvalidUserAssignedException()
        {
            _validatorToTest.ValidateNewUserAssigned(GetDocument(), UserModels.GetValidUserWithAccount());

            // Nothing to do, expected behaviour was observed.
        }

        /// <summary>
        /// Ensures that when calling GetUsersForNewDocumentOriginator(), given a valid document and user, it returns eligible users.
        /// </summary>
        [TestMethod]
        public void GetUsersForNewDocumentOriginator_GivenValidDocumentAndUser_ReturnsEligibleUsers()
        {
            var users = _validatorToTest.GetUsersForNewDocumentOriginator(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUserWithAccount());
            Assert.AreEqual(4, users.Count);
        }

        /// <summary>
        /// Gets a document for use in tests.
        /// </summary>
        /// <returns>A, <see cref="Nhqc3sDocument"/>.</returns>
        private Nhqc3sDocument GetDocument()
        {
            var branch = new Branch()
            {
                Name = "2CB",
                BranchHead = UserModels.GetValidUserWithAccount(400)
            };
            var doc = new Nhqc3sDocument(
                    branch,
                    5,
                    2018,
                    GroupModels.GetValidCapabilityTeamGroup(),
                    _originatorUser,
                    "NHQC3SDOC",
                    _originatorUser.GetUserOwner(),
                    DocumentTypeModels.GetValidImsDocumentType());
            doc.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());
            return doc;
        }

        /// <summary>
        /// Gets a permission checker with group manager document permissions to initialize the builder with.
        /// </summary>
        /// <returns>A <see cref="PermissionChecker"/></returns>
        private PermissionChecker GetPermissionChecker()
        {
            var mockGlobalPermissionRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<GlobalPermission>, GlobalPermission>(
                new List<GlobalPermission> {
                    GlobalPermissionModels.GetGlobalPermission(Permission.CheckOutInDgwmDraft, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.CreateDgwmDocument, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.NewDgwmDocumentRevision, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.ViewDgwmDraft, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.ViewPublishedDgwmDocumentMetadata, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.ViewPublishedDgwmDocumentRevision, PermissionRole.GroupManager)
                });
            var mockAccountPermissionRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<AccountPermission>, AccountPermission>(
                new List<AccountPermission> {
                    AccountPermissionModels.GetAccountPermission(Permission.CheckOutInDgwmDraft),
                    AccountPermissionModels.GetAccountPermission(Permission.CreateDgwmDocument),
                    AccountPermissionModels.GetAccountPermission(Permission.NewDgwmDocumentRevision),
                    AccountPermissionModels.GetAccountPermission(Permission.ViewDgwmDraft),
                    AccountPermissionModels.GetAccountPermission(Permission.ViewPublishedDgwmDocumentMetadata),
                    AccountPermissionModels.GetAccountPermission(Permission.ViewPublishedDgwmDocumentRevision)
                });
            return new PermissionChecker(mockGlobalPermissionRepo.Object, mockAccountPermissionRepo.Object);
        }
    }
}
