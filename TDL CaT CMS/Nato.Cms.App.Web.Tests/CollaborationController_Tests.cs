using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Moq;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CollaborationController"/>.
    /// </summary>
    [TestClass]
    public class CollaborationController_Tests : DocumentsServiceTestsBase
    {
        /// <summary>
        /// Used to serialise JSON data.
        /// </summary>
        private JavaScriptSerializer serializer = new JavaScriptSerializer();

        /// <summary>
        /// Get a <see cref="CollaborationController"/> for use within a test.
        /// Other repositories can be passed in
        /// </summary>
        /// <typeparam name="TEntity">Domain model that exists in the database</typeparam>
        /// <param name="repository">Pipeline to the database</param>
        /// <returns>Returns a <see cref="CollaborationController"/> with Mocked objects.</returns>
        private CollaborationController GetMockedCollaborationsController<TEntity>(GenericRepository<TEntity> repository)
            where TEntity : DataStoreEntityBase
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            mockContext.RegisterMockRepository(repository);
            return GetCollaborationController(mockContext);
        }

        /// <summary>
        /// Get a <see cref="CollaborationController"/> for use within a test.
        /// </summary>
        /// <returns>Returns a <see cref="CollaborationController"/> with Mocked objects.</returns>
        private CollaborationController GetMockedCollaborationsController()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            return GetCollaborationController(mockContext);
        }

        /// <summary>
        /// Builds a <see cref="CollaborationController"/> with a mocked context
        /// </summary>
        /// <param name="mockContext">Mocked Unit of Work</param>
        /// <returns>Returns a mocked Collaboration Controller</returns>
        private CollaborationController GetCollaborationController(Mock<UnitOfWork> mockContext)
        {
            var collaborationController = new CollaborationController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                MockObject.Get<INotificationService>(),
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>()
            );
            return collaborationController;
        }

        /// <summary>
        /// Simple test.
        /// Collaboration Controller contains a method for ending any elapsed collaborations
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_HasMethod_DoesNotThrowAnyExceptions()
        {
            var controller = GetMockedCollaborationsController();

            try
            {
                controller.EndElapsedCollaborations();
            }
            catch (Exception exception)
            {
                Assert.Fail(exception.Message);
            }
        }

        /// <summary>
        /// The EndElapsedCollaborations action should return a Json Result as a means to get feedback on the actions success
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_ReturnsJson_TypeOfJsonResult()
        {
            var controller = GetMockedCollaborationsController();

            var result = controller.EndElapsedCollaborations();

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// If there are no errors, then the Json result should contain Success = true
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_ReturnsJson_Success()
        {
            // Revision is set to UnderCollaboration here.
            var expiredCollaborations = GetExpiredCollaborations();

            MockDocumentCollaborationRepository.Setup(
                repo => repo.Get(It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(), It.IsAny<bool>()))
                .Returns(expiredCollaborations);

            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            var result = controller.EndElapsedCollaborations();

            Assert.AreEqual(serializer.Serialize(new { Success = true, Exception = string.Empty }), serializer.Serialize(result.Data));
        }

        /// <summary>
        /// When an empty list is returned, the exception message should read "No Revisions to end collaboration for"
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_ReturnsJson_Fails()
        {
            MockDocumentCollaborationRepository.Setup(
                repo => repo.Get(It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(), It.IsAny<bool>()))
                .Returns(new List<DocumentCollaboration>());

            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            var result = controller.EndElapsedCollaborations();

            Assert.AreEqual(serializer.Serialize(new { Success = false, Exception = "No Revisions to end collaboration for" }), serializer.Serialize(result.Data));
        }
    }
}
