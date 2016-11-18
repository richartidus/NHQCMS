using System;
using System.Collections.Generic;
using Moq;
using Nato.Cms.Domain.Models.Enums;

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
        /// <param name="id">ID for the sample object.</param>
        /// <returns>Meeting that is valid in tests.</returns>
        public static Meeting GetValidMeeting(int id = 1)
        {
            const int meetingNumber = 1;

            // Create mock meeting with null group so we can set-up callback for it later with a method group.
            var mockMeeting = new Mock<Meeting>(
                meetingNumber,
                DateTime.Parse("17/10/2011"),
                DateTime.Parse("20/10/2011"),
                null,
                id);

            // Set up properties not set in the constructor. Navigation properties are set using method groups to
            // ensure they are called only when needed (preventing loops in unit tests when a model references a
            // model).
            mockMeeting.Object.Status = MeetingStatus.Open;
            mockMeeting.SetupGet(meeting => meeting.Group).Returns(GroupModels.GetValidGroup);
            mockMeeting.SetupGet(meeting => meeting.Host).Returns(() => NationModels.GetValidNation());
            mockMeeting.SetupGet(meeting => meeting.Releasability).Returns(() => ReleasabilityModels.GetValidReleasability());
            mockMeeting.SetupGet(meeting => meeting.Attendees).Returns(() => new List<User>()
            {
                UserModels.GetValidUser(1),
                UserModels.GetValidUser(2),
                UserModels.GetValidUser(3)
            });

            return mockMeeting.Object;
        }
    }
}
