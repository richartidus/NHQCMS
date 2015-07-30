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
        public static Revision GetValidRevision()
        {
            var mockRevision = new Mock<Revision>();
            mockRevision.Object.Status = RevisionStatus.Approved;
            mockRevision.SetupGet(revision => revision.Meeting).Returns(MeetingModels.GetValidMeeting);
            mockRevision.SetupGet(revision => revision.Releasability).Returns(ReleasabilityModels.GetValidReleasability);

            return mockRevision.Object;
        }
    }
}
