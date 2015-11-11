using System;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock Revision models for use in tests.
    /// </summary>
    public static class RevisionModels
    {
        /// <summary>
        /// Gets a Revision that is considered valid within tests.
        /// </summary>
        /// <returns>Revision that is valid in tests.</returns>
        public static CapabilityTeamDocumentRevision GetValidRevision()
        {
            return GetValidRevisionMock().Object;
        }

        /// <summary>
        /// Gets a mock of a revision that can be further edited
        /// </summary>
        /// <returns></returns>
        public static Mock<CapabilityTeamDocumentRevision> GetValidRevisionMock()
        {
            var mockRevision = new Mock<CapabilityTeamDocumentRevision>();
            mockRevision.Object.SetToApproved(DateTime.Now);
            mockRevision.SetupGet(revision => revision.Meeting).Returns(MeetingModels.GetValidMeeting);
            var releasability = ReleasabilityModels.GetValidReleasability();
            mockRevision.SetupGet(revision => revision.Releasability).Returns(releasability);

            return mockRevision;
        }

        /// <summary>
        /// Replaces the meeting on a mock revision with a new meeting for the passed group.
        /// </summary>
        /// <param name="currentRevision">The revision to change the group of.</param>
        /// <param name="newGroup">The group to use for the revision.</param>
        public static void SetMockRevisionGroup(CapabilityTeamDocumentRevision currentRevision, CapabilityTeam newGroup)
        {
            var meetingWithNewGroupMock = Mock.Get(MeetingModels.GetValidMeeting());
            meetingWithNewGroupMock.Setup(meeting => meeting.Group).Returns(newGroup);
            Mock.Get(currentRevision)
                .Setup(revision => revision.Meeting)
                .Returns(meetingWithNewGroupMock.Object);
        }

        /// <summary>
        /// Sets the releasability on the latest revision of a mock revision.
        /// </summary>
        /// <param name="currentRevision">The revision to change the releasability of.</param>
        /// <param name="newReleasability">Releasability to use for the revision.</param>
        public static void SetMockRevisionReleasability(CapabilityTeamDocumentRevision currentRevision, Releasability newReleasability)
        {
            Mock.Get(currentRevision)
                .Setup(revision => revision.Releasability)
                .Returns(newReleasability);
        }
    }
}
