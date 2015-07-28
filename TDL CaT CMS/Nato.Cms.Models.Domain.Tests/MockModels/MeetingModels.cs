using System;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mocked meetings for use in tests.
    /// </summary>
    static class MeetingModels
    {
        /// <summary>
        /// Gets a mocked TDL CaT meeting.
        /// </summary>
        /// <returns>Mock meeting for the TDL CaT.</returns>
        public static Meeting GetTdlCatMeeting()
        {
            var mockMeeting = MockModelHelpers.GetStrictMockRepository().Create<Meeting>(
                11, new DateTime(2015, 2, 24), new DateTime(2015, 2, 27), GroupModels.GetTdlCat(), 7132);
            mockMeeting.SetupAllProperties();
            mockMeeting.Object.Location = "NATO HQ Brussels, BEL";
            mockMeeting.SetupGet(meeting => meeting.Host).Returns(SupportStaffModels.GetDataLinkSupportStaff);

            return mockMeeting.Object;
        }
    }
}
