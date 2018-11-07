using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentOriginatorViewModelBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/> to test.
        /// </summary>
        private DeleteUserDocumentOriginatorViewModelBuilder _builderToTest;

        /// <summary>
        /// The originator user to test.
        /// </summary>
        private User _originatorUser;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _originatorUser = UserModels.GetValidUserWithAccount(400);
            _builderToTest = new DeleteUserDocumentOriginatorViewModelBuilder(GetValidatorWithOriginatorDocuments());
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null validator, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserDocumentOriginatorViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserDocumentOriginatorValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling Build() without setting the <see cref="User"/> it throws a <see cref="BuilderException"/>
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user and _domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling Build() without setting the <see cref="DeleteUserDocumentOriginatorRequest"/> it throws a <see cref="BuilderException"/>
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user and _domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling Build(), given a user that is the originator of 5 documents, it returns the view model with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsDocumentOriginator_ReturnsViewModelWithRequiredActions()
        {
            var viewModel = _builderToTest
                .SetUser(_originatorUser)
                .Build();

            Assert.AreEqual(5, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Documents);
            Assert.IsTrue(viewModel.RequiresAction);
            Assert.AreEqual(_originatorUser.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling Build(), given a user that is not the originator of any documents, it returns the view model with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotDocumentOriginator_ReturnsViewModelWithNoActionsRequired()
        {
            var viewModel = _builderToTest
                .SetUser(UserModels.GetValidUserWithAccount(1))
                .Build();

            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.IsNull(viewModel.Documents);
            Assert.IsFalse(viewModel.RequiresAction);
            Assert.AreEqual(1, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling Build(), given an invalid domain model, it returns the view model with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidDomainModel_ReturnsViewModelWithRequiredActions()
        {
            var viewModel = _builderToTest
                .SetDomainModel(GetDomainModel(_originatorUser))
                .Build();

            Assert.AreEqual(5, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Documents);
            Assert.IsTrue(viewModel.RequiresAction);
            Assert.AreEqual(_originatorUser.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling Build(), given a valid domain model, it returns the view model with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidDomainModel_ReturnsViewModelNoActionsRequired()
        {
            var viewModel = _builderToTest
                .SetDomainModel(GetDomainModel(UserModels.GetValidUserWithAccount(1)))
                .Build();

            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(0, viewModel.Documents.Count());
            Assert.IsFalse(viewModel.RequiresAction);
            Assert.AreEqual(1, viewModel.UserId);
        }

        /// <summary>
        /// Method for building and returning a <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.
        /// </summary>
        /// <param name="user">The user to build the domain model for.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        private DeleteUserDocumentOriginatorRequest GetDomainModel(User user)
        {
            var validator = GetValidatorWithOriginatorDocuments();

            return new DeleteUserDocumentOriginatorRequest()
            {
                OriginatorsDocuments = validator.GetOriginatorsDocuments(user),
                User = user
            };
        }

        /// <summary>
        /// Gets a validator with originator documents in the unit of work repo.
        /// </summary>
        /// <returns>Validator to instantiate the builder with.</returns>
        private DeleteUserDocumentOriginatorValidator GetValidatorWithOriginatorDocuments()
        {
            var documents = new List<ImsDocument>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var branch = new Branch()
            {
                Name = "2CB",
                BranchHead = UserModels.GetValidUserWithAccount(400)
            };

            // Makes 5 documents.
            for (int i = 0; i < 5; i++)
            {
                // Newing up document so that the originator can be set.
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
            return new DeleteUserDocumentOriginatorValidator(mockUnitOfWork.Object, GetPermissionChecker());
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
