using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Tests for the service for checking permissions between users and documents.
    /// </summary>
    [TestClass]
    public class DocumentPermissionService_Tests
    {
        /// <summary>
        /// Ensures that a user can view a document if they are in the documents group.
        /// </summary>
        [TestMethod]
        public void UserGroupValid_Test()
        {
            var documentPermissionService = new DocumentPermissionService(
                DocumentModels.GetValidPaper(), GetValidSystemUser());

            documentPermissionService.CheckUserCanView();
            //If an exception is not thrown, user's group is valid.
        }

        /// <summary>
        /// Ensures that CheckUserCanView throws if the user is not in the group the document belongs to.
        /// </summary>
        [TestMethod]
        public void UserGroupInvalid_Test()
        {
            var document = DocumentModels.GetValidPaper();
            DocumentModels.SetMockDocumentGroup(document, GroupModels.GetInvalidGroup());
            var documentPermissionService = new DocumentPermissionService(document, GetValidSystemUser());

            try
            {
                documentPermissionService.CheckUserCanView();
                Assert.Fail("GroupPermissionException was not thrown.");
            }
            catch (GroupPermissionException) { } //This should happen.
        }

        /// <summary>
        /// Ensures that a user can view a document with the same releasability as their nationality.
        /// </summary>
        [TestMethod]
        public void UserReleasabilityValid_Test()
        {
            var documentPermissionService = new DocumentPermissionService(
                DocumentModels.GetValidPaper(), GetValidSystemUser());

            documentPermissionService.CheckUserCanView();
            //If an exception is not thrown, user's releasability is valid.
        }

        /// <summary>
        /// Ensures that CheckUserCanView throws if the users nationality is not the correct releasability.
        /// </summary>
        [TestMethod]
        public void UserReleasabilityInvalid_Test()
        {
            var document = DocumentModels.GetValidPaper();
            DocumentModels.SetMockDocumentReleasability(document, ReleasabilityModels.GetInvalidReleasability());

            var documentPermissionService = new DocumentPermissionService(document, GetValidSystemUser());

            try
            {
                documentPermissionService.CheckUserCanView();
                Assert.Fail("ReleasabilityPermissionException was not thrown.");
            }
            catch (ReleasabilityPermissionException) { } //This should happen.
        }

        private SystemUser GetValidSystemUser()
        {
            return new SystemUser(null, null, UserModels.GetValidUser(), GetValidUnitOfWork());
        }

        private UnitOfWork GetValidUnitOfWork()
        {
            var mockAccounts = new List<Account>
            {
                AccountModels.GetValidAccount()
            };

            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Get(false)).Returns(mockAccounts);

            return mockUnitOfWork.Object;
        }
    }
}
