using Moq;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked meetings for use in tests.
    /// </summary>
    public static class MeetingModels
    {
        /// <summary>
        /// Gets a meeting that is considered valid in tests.
        /// </summary>
        /// <returns>Meeting that is valid in tests.</returns>
        public static Meeting GetValidMeeting()
        {
            var mockMeeting = new Mock<Meeting>();
            mockMeeting.Object.Status = Enums.MeetingStatus.Open;
            mockMeeting.SetupGet(meeting => meeting.Group).Returns(GroupModels.GetValidCapabilityTeam);
            return mockMeeting.Object;
        }
    }
}
