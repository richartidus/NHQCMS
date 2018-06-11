using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Collaborations;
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
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow.AddDays(2), RevisionModels.GetValidRevision(), UserModels.GetValidUser());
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
        /// Ensures that the <see cref="DocumentCollaboration"/> status returns <see cref="DocumentCollaborationStatus.AwaitingAcknowledgement"/>
        /// when the <see cref="DocumentCollaboration.AwaitingOriginatorAcknowledgement"/> has been set to true.
        /// </summary>
        [TestMethod]
        public void Status_GivenAwaitingOriginatorAcknowledgement_ReturnsAwaitingAcknowledgement()
        {
            var endDate = DateTime.UtcNow.AddDays(-1);

            var documentCollaboration = new DocumentCollaboration(endDate, RevisionModels.GetValidRevision(), UserModels.GetValidUser());
            documentCollaboration.AwaitingOriginatorAcknowledgement = true;

            Assert.AreEqual(DocumentCollaborationStatus.AwaitingAcknowledgement, documentCollaboration.Status);
        }

        /// <summary>
        /// Ensures that the <see cref="DocumentCollaboration"/> status returns <see cref="DocumentCollaborationStatus.DueToExpire"/>
        /// when the <see cref="DocumentCollaboration.TargetEndDate"/> is to be exceeded by a period.
        /// </summary>
        [TestMethod]
        public void Status_GivenExpiryPeriod_ReturnsDueToExpire()
        {
            var endDate = DateTime.UtcNow.AddHours(5);

            var documentCollaboration = new DocumentCollaboration(endDate, RevisionModels.GetValidRevision(), UserModels.GetValidUser());
            documentCollaboration.TargetEndDate = endDate;

            Assert.AreEqual(DocumentCollaborationStatus.DueToExpire, documentCollaboration.Status);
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
                Assert.AreEqual("user", exception.ParamName);
            }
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
                Assert.AreEqual("revision", exception.ParamName);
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

        /// <summary>
        /// Ensures that if the <see cref="DocumentCollaboration.TargetEndDate"/> has been exceeded,
        /// the <see cref="DocumentCollaboration.AwaitingOriginatorAcknowledgement"/> property is set to true.
        /// </summary>
        [TestMethod]
        public void IsExpired_GivenDateExceededTarget_ReturnsTrue()
        {
            var endDate = DateTime.UtcNow.AddDays(-1);
            var documentCollaboration = new DocumentCollaboration(endDate, RevisionModels.GetValidRevision(), UserModels.GetValidUser());

            Assert.IsTrue(documentCollaboration.IsExpired);
        }

        /// <summary>
        /// Ensures that if the <see cref="DocumentCollaboration.TargetEndDate"/> has not been exceeded,
        /// the <see cref="DocumentCollaboration.AwaitingOriginatorAcknowledgement"/> property is set to false.
        /// </summary>
        [TestMethod]
        public void IsExpired_GivenDateNotExceededTarget_ReturnsFalse()
        {
            var endDate = DateTime.UtcNow.AddDays(1);
            var documentCollaboration = new DocumentCollaboration(endDate, RevisionModels.GetValidRevision(), UserModels.GetValidUser());

            Assert.IsFalse(documentCollaboration.AwaitingOriginatorAcknowledgement);
        }

        /// <summary>
        /// Ensures that if the <see cref="DocumentCollaboration.EndDate"/> has not been set,
        /// the <see cref="DocumentCollaboration.IsClosed"/> property is set to false.
        /// </summary>
        [TestMethod]
        public void IsClosed_GivenEndDateNotSet_ReturnsFalse()
        {
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());
            documentCollaboration.EndDate = null;

            Assert.IsFalse(documentCollaboration.IsClosed);
        }

        /// <summary>
        /// Ensures that if the <see cref="DocumentCollaboration.EndDate"/> has been set,
        /// the <see cref="DocumentCollaboration.IsClosed"/> property is set to true.
        /// </summary>
        [TestMethod]
        public void IsClosed_GivenEndDateSet_ReturnsTrue()
        {
            var endDate = DateTime.UtcNow.AddDays(-1);

            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());
            documentCollaboration.EndDate = endDate;

            Assert.IsTrue(documentCollaboration.IsClosed);
        }
    }
}
