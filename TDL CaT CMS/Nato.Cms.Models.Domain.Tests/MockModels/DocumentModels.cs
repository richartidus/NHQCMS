using System.Collections.Generic;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample document models for use in tests.
    /// </summary>
    public static class DocumentModels
    {
        /// <summary>
        /// Gets a paper that is considered valid in tests.
        /// </summary>
        /// <returns>Paper that is valid in tests.</returns>
        public static Paper GetValidPaper()
        {
            var mockRevisions = new List<Revision>
            {
                RevisionModels.GetValidRevision()
            };

            var mockPaper = new Mock<Paper>();
            mockPaper.SetupGet(paper => paper.Revisions).Returns(mockRevisions);

            return mockPaper.Object;
        }

        /// <summary>
        /// Sets the releasability on the latest revision of a mock document.
        /// </summary>
        /// <param name="document">The document to change the releasability of.</param>
        /// <param name="newReleasability">Releasability to use for the document.</param>
        public static void SetMockDocumentReleasability(Document document, Releasability newReleasability)
        {
            Mock.Get(document.GetLatestRevision())
                .Setup(revision => revision.Releasability)
                .Returns(newReleasability);
        }

        /// <summary>
        /// Replaces the meeting on a mock document with a new meeting for the passed group.
        /// </summary>
        /// <param name="document">The document to change the group of.</param>
        /// <param name="newGroup">The group to use for the document.</param>
        public static void SetMockDocumentGroup(Document document, Group newGroup)
        {
            var meetingWithNewGroupMock = Mock.Get(MeetingModels.GetValidMeeting());
            meetingWithNewGroupMock.Setup(meeting => meeting.Group).Returns(newGroup);
            Mock.Get(document.GetLatestRevision())
                .Setup(revision => revision.Meeting)
                .Returns(meetingWithNewGroupMock.Object);
        }
    }
}
