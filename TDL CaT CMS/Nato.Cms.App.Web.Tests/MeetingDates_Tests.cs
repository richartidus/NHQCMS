using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;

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
        /// Helper for generating test Meetings.
        /// </summary>
        /// <returns>A Meeting with a given start date.</returns>
        private Meeting GetMeeting(DateTime startDate)
        {
            return new Meeting(It.IsAny<int>(), startDate, new DateTime(2015, 9, 30), new CapabilityTeam("Test Group"));
        }

        /// <summary>
        /// For Monday, it will go back 7 days to the Monday and then back three more day to the Friday (10 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsMonday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 14)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 4).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// For Tuesday, it will go back 7 days to the Tuesday and then back four more day to the Friday (11 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsTuesday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 22)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 11).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// For Wednesday, it will go back 7 days to the Wednesday and then back five more day to the Friday (12 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsWednesday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 16)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 4).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// For Thursday, the date will keep going back to the next Friday (13 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsThursday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 17)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 4).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// For Friday, the date will go back 7 days to the Friday, and then back to the next Friday again (14 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsFriday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 25)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 11).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// For Saturday, it will go back 7 days to the Saturday and then back one more day to the Friday (8 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsSaturday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 26)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 18).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// For Sunday, it will go back 7 days to the Sunday and then back two more day to the Friday (9 days).
        /// </summary>
        [TestMethod]
        public void EndVoting_MeetingStartsSunday_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 27)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 18).Date, meetingDates.EndVoting.Date);
        }

        /// <summary>
        /// Ensures that the End Voting date is at the end of the day.
        /// </summary>
        [TestMethod]
        public void EndVoting_DateIsAtEndOfDay_CorrectDateEndOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 27)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 18).AddDays(1).AddSeconds(-1), meetingDates.EndVoting);
        }

        /// <summary>
        /// Ensures that the Voting Association date is two weeks before the Voting End date.
        /// </summary>
        [TestMethod]
        public void VotingAssociation_14DaysBeforeEndOfVoting_CorrectDateOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 27)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 4).Date, meetingDates.EndAssociation.Date);
        }

        /// <summary>
        /// Ensures that the Voting Association date is at the end of the day.
        /// </summary>
        [TestMethod]
        public void VotingAssociation_DateIsAtEndOfDay_CorrectDateEndOnFriday()
        {
            var meetingDatesHelper = new MeetingDatesHelper();
            meetingDatesHelper.SetMeeting(GetMeeting(new DateTime(2015, 9, 27)));

            var meetingDates = meetingDatesHelper.GetDates();

            Assert.AreEqual(new DateTime(2015, 9, 4).AddDays(1).AddSeconds(-1), meetingDates.EndAssociation);
        }
    }
}
