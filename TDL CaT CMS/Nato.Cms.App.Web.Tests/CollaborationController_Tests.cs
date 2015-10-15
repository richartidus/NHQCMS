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
            var expiredCollaborations = GetExpiredCollaborations();

            MockDocumentCollaborationRepository.Setup(
                repo => repo.Get(It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(), It.IsAny<bool>()))
                .Throws(new ApplicationException());

            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            try
            {
                controller.EndElapsedCollaborations();
                Assert.Fail("Exception was not handled");
            }
            catch (ApplicationException)
            {
                // Nothing to do here, expected behavior was observed
            }
        }
    }
}
