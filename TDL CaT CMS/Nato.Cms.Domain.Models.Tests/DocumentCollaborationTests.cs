using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="DocumentCollaboration"/> class.
    /// </summary>
    [TestClass]
    public class DocumentCollaborationTests
    {
        /// <summary>
        /// Ensures that the <see cref="DocumentCollaboration"/> status returns <see cref="DocumentCollaborationStatus.Open"/>
        /// when an <see cref="DocumentCollaboration.EndDate"/> has not been set.
        /// </summary>
        [TestMethod]
        public void Status_GivenEndDateNull_ReturnsOpen()
        {
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow.AddHours(2), RevisionModels.GetValidRevision(), UserModels.GetValidUser());
            documentCollaboration.EndDate = null;

            Assert.AreEqual(DocumentCollaborationStatus.Open, documentCollaboration.Status);
        }

        /// <summary>
        /// Ensures that the <see cref="DocumentCollaboration"/> status returns <see cref="DocumentCollaborationStatus.Closed"/>
        /// when an <see cref="DocumentCollaboration.EndDate"/> has been set.
        /// </summary>
        [TestMethod]
        public void Status_GivenEndDatePopulated_ReturnsClosed()
        {
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());
            documentCollaboration.EndDate = DateTime.UtcNow;

            Assert.AreEqual(DocumentCollaborationStatus.Closed, documentCollaboration.Status);
        }

        /// <summary>
        /// Ensures that providing null to a <see cref="DocumentCollaboration"/> in relation to the <see cref="User"/> parameter,
        /// Throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void DocumentCollaboration_GivenNullUser_ThrowsArgumentNullException()
        {
            try
            {
                var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(nameof(User), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a <see cref="User"/> argument associates it to both the <see cref="DocumentCollaboration.Collaborators"/>
        /// set and the <see cref="DocumentCollaboration.OriginatorUser"/> property.
        /// </summary>
        [TestMethod]
        public void DocumentCollaboration_GivenUser_AssociatesUser()
        {
            var user = UserModels.GetValidUser();
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());

            // Retrieve the users contained within Collaborators to determine if the user was set correctly.
            var collaborationUsers = documentCollaboration.Collaborators.Select(collaborator => collaborator.User);

            Assert.AreEqual(user, documentCollaboration.OriginatorUser);
            Assert.IsTrue(collaborationUsers.Contains(user));
        }

        /// <summary>
        /// Ensures that providing a null <see cref="Revision"/> value throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void DocumentCollaboration_GivenNullRevision_ThrowsArgumentNullException()
        {
            try
            {
                var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, null, UserModels.GetValidUser());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(nameof(Revision), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a <see cref="Revision"/> argument associates it to the <see cref="DocumentCollaboration.Revision"/>
        /// property.
        /// </summary>
        [TestMethod]
        public void DocumentCollaboraiton_GivenRevision_AssociatesRevision()
        {
            var revision = RevisionModels.GetValidRevision();
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, revision, UserModels.GetValidUser());

            Assert.AreEqual(revision, documentCollaboration.Revision);
        }
    }
}
