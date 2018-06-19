using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders.Collaborations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Tests.Builders.Collaborations
{
    /// <summary>
    /// Unit tests for <see cref="CollaborationHistoryItemViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class CollaborationHistoryItemViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDocumentCollaborationService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentCollaborationService> _collaborationService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _collaborationService = new Mock<IDocumentCollaborationService>();
        }

        /// <summary>
        /// Ensures that an <see cref="ArgumentNullException"/> gets thrown when the builder is given a null collaboration service.
        /// </summary>
        [TestMethod]
        public void InitializeBuilder_GivenNullCollaborationService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new CollaborationHistoryItemViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: collaborationService cannot be null.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that when given a null <see cref="DocumentCollaboration"/> when calling SetCollaboration, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void SetCollaboration_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new CollaborationHistoryItemViewModelBuilder(_collaborationService.Object);
                builder.SetCollaboration(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: collaboration cannot be null.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that when given a null <see cref="User"/> when calling SetCurrentUser, It throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void SetCurrentUser_GivenNullUser_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new CollaborationHistoryItemViewModelBuilder(_collaborationService.Object);
                builder.SetCurrentUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: user cannot be null.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that when you try to call Build without setting the collaboration, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingCollaboration_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new CollaborationHistoryItemViewModelBuilder(_collaborationService.Object);
                var returnObject = builder
                    .SetCurrentUser(UserModels.GetValidUser(1))
                    .Build();

                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: _collaboration has not been set or SetCollaboration not called.", ex.Message);
            }
        }

        /// <summary>
        /// Ensures that when you try to call Build without setting the current user, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingCurrentUser_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new CollaborationHistoryItemViewModelBuilder(_collaborationService.Object);
                var returnObject = builder
                    .SetCollaboration(new Mock<DocumentCollaboration>().Object)
                    .Build();

                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("Value cannot be null.\r\nParameter name: _currentUser has not been set or SetCurrentUser not called.", ex.Message);
            }
        }
    }
}
