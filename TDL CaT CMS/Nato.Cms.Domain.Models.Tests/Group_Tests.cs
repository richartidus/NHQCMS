using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the group class
    /// </summary>
    [TestClass]
    public class GroupTests
    {
        /// <summary>
        /// Ensure that the Group has a way to return all of its open and closed Meetings.
        /// </summary>
        [TestMethod]
        public void GetAllOpenAndClosedMeetings_ForAllMeetingsInGroup_ReturnAllNonPlannedMeetings()
        {
            var group = GetGroup();
            var expected = group.Meetings
                .Where(meeting => meeting.Status != MeetingStatus.Planned)
                .ToList();

            var actual = group.GetAllOpenAndClosedMeetings()
                .ToList();

            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Ensure that the Group has a way to return all of its open and closed Meetings that are after the 16-10-2011.
        /// </summary>
        [TestMethod]
        public void GetAllNewOpenAndClosedMeetings_ForAllMeetingsInGroup_ReturnAllNonPlannedMeetingsAfterCutoffDate()
        {
            var group = GetGroup();
            var expected = group.Meetings
                .Where(meeting => meeting.Status != MeetingStatus.Planned &&
                meeting.Start >= new DateTime(2011, 10, 16))
                .ToList();

            var actual = group.GetAllNewOpenAndClosedMeetings()
                .ToList();

            CollectionAssert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Get a single group with set up meetings.
        /// </summary>
        /// <returns>A group with an open, closed and planned meeting</returns>
        private Group GetGroup()
        {
            var group = new CapabilityTeam("Test Capability Team");
            var closedMeeting = new Meeting(1, new DateTime(1999, 5, 1), new DateTime(1999, 5, 4), group)
            {
                Status = MeetingStatus.Closed
            };
            var openMeeting = new Meeting(1, new DateTime(1999, 5, 1), new DateTime(1999, 5, 4), group)
            {
                Status = MeetingStatus.Open
            };

            var newMeeting = new Meeting(1, new DateTime(2011, 10, 16), new DateTime(2011, 10, 20), group)
            {
                Status = MeetingStatus.Planned
            };
            group.Meetings.Add(closedMeeting);
            group.Meetings.Add(openMeeting);
            group.Meetings.Add(newMeeting);

            return group;
        }
    }
}
