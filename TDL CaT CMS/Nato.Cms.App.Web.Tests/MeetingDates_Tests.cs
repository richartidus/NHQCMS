using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for ensuring that the Meeting's End Voting and End Association dates are set in accordance to business rules:
    ///     End Voting: Default one week before Meeting Start Date.
    ///     End Association: Default two weeks before End Voting date.
    ///     Both dates should be set to the next Friday.
    /// </summary>
    [TestClass]
    public class MeetingDates_Tests
    {
        /// <summary>
        /// Given a Meeting, return the correct End Voting date.
        /// </summary>
        [TestMethod]
        public void GetVotingDatesForMeeting_ReturnEndVoting_OneWeekFromMeetingStart()
        {
        }
    }
}
