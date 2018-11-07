using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentOriginatorRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentOriginatorRequestBuilderTests
    {
        /// <summary>
        /// <see cref="DeleteUserDocumentOriginatorValidator"/> for use in tests.
        /// </summary>
        private DeleteUserDocumentOriginatorValidator _documentOriginatorValidator;

        /// <summary>
        /// The <see cref="DeleteUserDocumentOriginatorRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserDocumentOriginatorRequestBuilder _builderToTest;

        /// <summary>
        /// The originator user.
        /// </summary>
        private User _originatorUser;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _originatorUser = UserModels.GetValidUserWithAccount(400);
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var documents = new List<ImsDocument>();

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
            _documentOriginatorValidator = new DeleteUserDocumentOriginatorValidator(mockUnitOfWork.Object, GetPermissionChecker());
            _builderToTest = new DeleteUserDocumentOriginatorRequestBuilder(_documentOriginatorValidator);
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="DeleteUserDocumentOriginatorValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentOriginatorRequestBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("validator", ex.ParamName);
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
        /// Ensures that when calling Build() given a user that is not an originator, it returns a valid request object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotOriginator_ReturnsValidRequestObject()
        {
            var user = UserModels.GetValidSupportStaffUser();
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsTrue(request.IsValid);
            Assert.AreEqual(0, request.OriginatorsDocuments.Count());
            Assert.AreEqual(user, request.User);
        }

        /// <summary>
        /// Ensures that when calling Build() given a user that is an originator, it returns an invalid request object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsAnOriginator_ReturnsInvalidRequestObject()
        {
            var request = _builderToTest
                .SetUser(_originatorUser)
                .Build();

            Assert.IsFalse(request.IsValid);
            Assert.IsTrue(request.OriginatorsDocuments.Count() > 0);
            Assert.AreEqual(_originatorUser, request.User);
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
