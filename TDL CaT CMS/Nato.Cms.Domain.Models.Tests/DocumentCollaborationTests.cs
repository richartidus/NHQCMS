using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow.AddHours(2), RevisionModels.GetValidRevision());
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
            var documentCollaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision());
            documentCollaboration.EndDate = DateTime.UtcNow;

            Assert.AreEqual(DocumentCollaborationStatus.Closed, documentCollaboration.Status);
        }
    }
}
