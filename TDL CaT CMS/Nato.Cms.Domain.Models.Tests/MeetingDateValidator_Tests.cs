using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="MeetingDateValidator"/>class
    /// </summary>
    [TestClass]
    public class MeetingDateValidator_Tests
    {
        /// <summary>
        /// Set of existing meetings to be used by most tests
        /// </summary>
        private List<Meeting> ExistingMeetings { get; set; }

        /// <summary>
        /// Group used by tests
        /// </summary>
        private Group TdlCaT { get; set; }

        /// <summary>
        /// Sets up data for each test
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            TdlCaT = new Group("TDL CaT");
            var meetings = new List<Meeting>()
            {
                new Meeting(
                    9,
                    DateTime.ParseExact("16/06/2014", "dd/MM/yyyy", null),
                    DateTime.ParseExact("19/06/2014", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    8,
                    DateTime.ParseExact("17/03/2014", "dd/MM/yyyy", null),
                    DateTime.ParseExact("20/03/2014", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    7,
                    DateTime.ParseExact("28/10/2013", "dd/MM/yyyy", null),
                    DateTime.ParseExact("31/10/2013", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    6,
                    DateTime.ParseExact("03/06/2013", "dd/MM/yyyy", null),
                    DateTime.ParseExact("07/06/2013", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    5,
                    DateTime.ParseExact("18/02/2013", "dd/MM/yyyy", null),
                    DateTime.ParseExact("21/02/2013", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    4,
                    DateTime.ParseExact("05/11/2012", "dd/MM/yyyy", null),
                    DateTime.ParseExact("09/11/2012", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    3,
                    DateTime.ParseExact("11/06/2012", "dd/MM/yyyy", null),
                    DateTime.ParseExact("15/06/2012", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    2,
                    DateTime.ParseExact("06/02/2012", "dd/MM/yyyy", null),
                    DateTime.ParseExact("09/02/2012", "dd/MM/yyyy", null),
                    TdlCaT),
                new Meeting(
                    1,
                    DateTime.ParseExact("17/10/2011", "dd/MM/yyyy", null),
                    DateTime.ParseExact("20/10/2011", "dd/MM/yyyy", null),
                    TdlCaT)
            };

            ExistingMeetings = meetings;
        }

        /// <summary>
        /// Ensures the validator passes when no other meetings exist
        /// </summary>
        [TestMethod]
        public void CreateFirstMeeting_Test()
        {
            var number = 1;
            var existingMeetings = new List<Meeting>();
            var start = DateTime.Now.Date;
            var end = DateTime.Now.Date.AddDays(5);

            AssertMeetingCreatedSuccessfully_TestHelper(number, start, end, existingMeetings);
        }

        /// <summary>
        /// Test that valid meeting passes validation
        /// </summary>
        [TestMethod]
        public void ValidateNewMeetingAgainstExistingMeetings_Test()
        {
            AssertMeetingCreatedSuccessfully_TestHelper(10, "14/10/2014", "17/10/2014");
        }

        /// <summary>
        /// Ensure that validator allows an old meeting being added to pass
        /// </summary>
        [TestMethod]
        public void ValidateCreationOfOldMeeting_Test()
        {
            AssertMeetingCreatedSuccessfully_TestHelper(55, "09/05/2011", "11/05/2011");
        }

        /// <summary>
        /// Ensure a meeting where the start date is in the range of the open meeting period fails
        /// </summary>
        [TestMethod]
        public void MeetingStartDateClashWithOpenMeetingFails_Test()
        {
            var existingMeetings = ExistingMeetings;

            // Create an open period by creating two meetings that are before and after today and add to the list
            var lastMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(25, 0, 0, 0));
            var lastMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(20, 0, 0, 0));
            var lastMeeting = new Meeting(10, lastMeetingStart, lastMeetingFinish, TdlCaT);
            existingMeetings.Add(lastMeeting);

            var nextMeetingStart = DateTime.Now.Date.Add(new TimeSpan(20, 0, 0, 0));
            var nextMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(25, 0, 0, 0));
            var nextMeeting = new Meeting(11, nextMeetingStart, nextMeetingFinish, TdlCaT);
            existingMeetings.Add(nextMeeting);

            var newMeetingStart = DateTime.Now.Add(new TimeSpan(23, 0, 0, 0));
            var newMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(28, 0, 0, 0));

            AssertMeetingCreateFails_TestHelper(TdlCaT, existingMeetings, newMeetingStart, newMeetingFinish);
        }

        /// <summary>
        /// Ensure validator fails a meeting which ends during the currently open meeting period
        /// </summary>
        [TestMethod]
        public void MeetingEndDateClashWithOpenMeetingFails_Test()
        {
            var existingMeetings = ExistingMeetings;

            // Create an open period by creating two meetings that are before and after today and add to the list
            var lastMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(25, 0, 0, 0));
            var lastMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(23, 0, 0, 0));
            var lastMeeting = new Meeting(10, lastMeetingStart, lastMeetingFinish, TdlCaT);
            existingMeetings.Add(lastMeeting);

            var nextMeetingStart = DateTime.Now.Date.Add(new TimeSpan(20, 0, 0, 0));
            var nextMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(25, 0, 0, 0));
            var nextMeeting = new Meeting(11, nextMeetingStart, nextMeetingFinish, TdlCaT);
            existingMeetings.Add(nextMeeting);

            var newMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(28, 0, 0, 0));
            var newMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(23, 0, 0, 0));

            AssertMeetingCreateFails_TestHelper(TdlCaT, existingMeetings, newMeetingStart, newMeetingFinish);
        }

        /// <summary>
        /// Ensure validator fails a meeting which start date clashes with meeting dates already in the database
        /// </summary>
        [TestMethod]
        public void EnsureNewMeetingStartDateClashWithExistingMeetingFails_Test()
        {
            AssertMeetingCreateFails_TestHelper(TdlCaT, ExistingMeetings, "19/06/2014", "24/06/2014");
        }

        /// <summary>
        /// Ensures validator fails a meeting which has an end date that clashes with an existing meeting
        /// </summary>
        [TestMethod]
        public void EnsureNewMeetingEndDateClashWithExistingMeetingFails_Test()
        {
            AssertMeetingCreateFails_TestHelper(TdlCaT, ExistingMeetings, "15/06/2014", "19/06/2014");
        }

        /// <summary>
        /// Test to ensure that re-validation on of an existing meeting passes when dates haven't changed
        /// </summary>
        [TestMethod]
        public void RevalidatingExistingMeetingPassesNoDateChange_Test()
        {
            var meetingToChange = ExistingMeetings.FirstOrDefault(meeting => meeting.Number == 1);

            if (meetingToChange != null)
            {
                var validator = new MeetingDateValidator(ExistingMeetings);

                meetingToChange.Location = "Cardiff";
                validator.Validate(meetingToChange);
            }
            else
            {
                Assert.Inconclusive("Cannot finish test as cannot find meeting");
            }
        }

        /// <summary>
        /// Test to ensure that re-validation of an existing meeting passes where the date has changed passes
        /// </summary>
        [TestMethod]
        public void RevalidatingExistingMeetingPassesDateChanges_Test()
        {
            var meetingToChange = ExistingMeetings.FirstOrDefault(meeting => meeting.Number == 1);

            if (meetingToChange != null)
            {
                var validator = new MeetingDateValidator(ExistingMeetings);

                meetingToChange.ChangesDates(meetingToChange.Start, meetingToChange.End.AddDays(1));

                validator.Validate(meetingToChange);
            }
            else
            {
                Assert.Inconclusive("Cannot finish test as cannot find meeting");
            }
        }

        /// <summary>
        /// Ensure that revalidating a meeting where the dates have been changed to clash with another meeting fails
        /// </summary>
        [TestMethod]
        public void RevalidatingExistingMeetingDateClashFails_Test()
        {
            var meetingToChange = ExistingMeetings.FirstOrDefault(meeting => meeting.Number == 1);

            if (meetingToChange != null)
            {
                var validator = new MeetingDateValidator(ExistingMeetings);

                meetingToChange.ChangesDates(new DateTime(2012, 02, 01), new DateTime(2012, 02, 06));

                try
                {
                    validator.Validate(meetingToChange);
                    Assert.Fail();
                }
                catch (ArgumentException)
                {
                    // pass!!
                }
            }
            else
            {
                Assert.Inconclusive("Cannot finish test as cannot find meeting");
            }
        }

        /// <summary>
        /// Ensure revalidation of a meeting that is part of the open meeting period passes
        /// </summary>
        [TestMethod]
        public void RevalidatingOpenMeetingPeriodPass_Test()
        {
            var existingMeetings = ExistingMeetings;

            // Create an open period by creating two meetings that are before and after today and add to the list
            var lastMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(25, 0, 0, 0));
            var lastMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(20, 0, 0, 0));
            var lastMeeting = new Meeting(10, lastMeetingStart, lastMeetingFinish, TdlCaT);
            existingMeetings.Add(lastMeeting);

            var nextMeetingStart = DateTime.Now.Date.Add(new TimeSpan(20, 0, 0, 0));
            var nextMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(25, 0, 0, 0));
            var nextMeeting = new Meeting(11, nextMeetingStart, nextMeetingFinish, TdlCaT);
            existingMeetings.Add(nextMeeting);

            var futureMeetingStart = DateTime.Now.Date.Add(new TimeSpan(100, 0, 0, 0));
            var futureMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(105, 0, 0, 0));
            var futureMeeting = new Meeting(12, futureMeetingStart, futureMeetingFinish, TdlCaT);
            existingMeetings.Add(futureMeeting);

            var validator = new MeetingDateValidator(existingMeetings);

            nextMeeting.ChangesDates(nextMeeting.Start.AddDays(2), nextMeeting.End);
            validator.Validate(nextMeeting);
        }

        /// <summary>
        /// Ensure that when revalidating a meeting thats part of the open meeting period it fails when the new dates clash with another meeting
        /// </summary>
        [TestMethod]
        public void RevalidatingOpenMeetingPeriodWithClashFails_Test()
        {
            var existingMeetings = ExistingMeetings;

            // Create an open period by creating two meetings that are before and after today and add to the list
            var lastMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(25, 0, 0, 0));
            var lastMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(20, 0, 0, 0));
            var lastMeeting = new Meeting(10, lastMeetingStart, lastMeetingFinish, TdlCaT);
            existingMeetings.Add(lastMeeting);

            var nextMeetingStart = DateTime.Now.Date.Add(new TimeSpan(20, 0, 0, 0));
            var nextMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(25, 0, 0, 0));
            var nextMeeting = new Meeting(11, nextMeetingStart, nextMeetingFinish, TdlCaT);
            existingMeetings.Add(nextMeeting);

            var futureMeetingStart = DateTime.Now.Date.Add(new TimeSpan(100, 0, 0, 0));
            var futureMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(105, 0, 0, 0));
            var futureMeeting = new Meeting(12, futureMeetingStart, futureMeetingFinish, TdlCaT);
            existingMeetings.Add(futureMeeting);

            var validator = new MeetingDateValidator(existingMeetings);

            nextMeeting.ChangesDates(nextMeeting.End.AddDays(-5), futureMeeting.End.AddDays(-2));

            try
            {
                validator.Validate(nextMeeting);
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // pass
            }
        }

        /// <summary>
        /// Ensures that the new dates don't result in a meeting within a meeting scenario
        /// </summary>
        [TestMethod]
        public void MeetingWithinAMeetingScenarioFails_Test()
        {
            var innerMeeting = ExistingMeetings.FirstOrDefault(m => m.Number == 2);

            if (innerMeeting != null)
            {
                var newMeetingStart = innerMeeting.Start.AddDays(-2);
                var newMeetingEnd = innerMeeting.End.AddDays(2);
                var newMeeting = new Meeting(4, newMeetingStart, newMeetingEnd, TdlCaT);

                var validator = new MeetingDateValidator(ExistingMeetings);

                try
                {
                    validator.Validate(newMeeting);
                    Assert.Fail();
                }
                catch (ArgumentException)
                {
                    // pass
                }
            }
            else
            {
                Assert.Inconclusive("No inner meeting found to carry out test");
            }
        }

        /// <summary>
        /// Ensure that if <see cref="Meeting.ChangesDates(DateTime, DateTime)"/> is called with the
        /// same date, that no <see cref="ArgumentException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void ChangeDates_SameDate_DoesNotThrow()
        {
            var startEnd = new DateTime(1999, 1, 1);
            var newMeeting = new Meeting(42, startEnd, startEnd, TdlCaT);

            try
            {
                newMeeting.ChangesDates(startEnd, startEnd);
            }
            catch (ArgumentException)
            {
                Assert.Fail();
            }
        }

        /// <summary>
        /// Ensure that if <see cref="Meeting.ChangesDates(DateTime, DateTime)"/> is called with a start date
        /// that is greater than the end date, that an <see cref="ArgumentException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void ChangeDates_StartDateGreaterThanEndDate_Throws()
        {
            var startEnd = new DateTime(1999, 1, 1);
            var newMeeting = new Meeting(42, startEnd, startEnd, TdlCaT);

            var start = new DateTime(2000, 1, 1);
            var end = new DateTime(1999, 1, 1);

            try
            {
                newMeeting.ChangesDates(start, end);
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // Test passed, nothing to do here.
            }
        }

        /// <summary>
        /// Helper method that asserts the creation of the meeting fails
        /// </summary>
        /// <param name="group">Group meeting is for</param>
        /// <param name="existingMeetings">Meetings that already exist</param>
        /// <param name="newMeetingStart">New meeting start</param>
        /// <param name="newMeetingFinish">New meeting end</param>
        private static void AssertMeetingCreateFails_TestHelper(
            Group group,
            List<Meeting> existingMeetings,
            DateTime newMeetingStart,
            DateTime newMeetingFinish)
        {
            try
            {
                var validator = new MeetingDateValidator(existingMeetings);

                var meeting = new Meeting(11, newMeetingStart, newMeetingFinish, group);

                validator.Validate(meeting);
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // pass
            }
        }

        /// <summary>
        /// Helper class that attempts to create a meeting with the assertion the factory will find it valid
        /// </summary>
        /// <param name="meetingNumber">Number the meeting is to have</param>
        /// <param name="startDate">the start date</param>
        /// <param name="endDate">the end date</param>
        private void AssertMeetingCreatedSuccessfully_TestHelper(int meetingNumber, string startDate, string endDate)
        {
            AssertMeetingCreatedSuccessfully_TestHelper(meetingNumber, startDate, endDate, ExistingMeetings);
        }

        /// <summary>
        /// Helper class that attempts to create a meeting with the assertion the factory will find it valid
        /// </summary>
        /// <param name="meetingNumber">Number the meeting is to have</param>
        /// <param name="startDate">the start date</param>
        /// <param name="endDate">the end date</param>
        /// <param name="existingMeetings">Set of existing meetings to use</param>
        private void AssertMeetingCreatedSuccessfully_TestHelper(
            int meetingNumber,
            string startDate,
            string endDate,
            IEnumerable<Meeting> existingMeetings)
        {
            var start = DateTime.ParseExact(startDate, "dd/MM/yyyy", null);
            var end = DateTime.ParseExact(endDate, "dd/MM/yyyy", null);

            AssertMeetingCreatedSuccessfully_TestHelper(meetingNumber, start, end, existingMeetings);
        }

        /// <summary>
        ///  Helper class that attempts to create a meeting with the assertion the factory will find it valid
        /// </summary>
        /// <param name="meetingNumber"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="existingMeetings"></param>
        private void AssertMeetingCreatedSuccessfully_TestHelper(
            int meetingNumber,
            DateTime startDate,
            DateTime endDate,
            IEnumerable<Meeting> existingMeetings)
        {
            var validator = new MeetingDateValidator(existingMeetings);
            var meeting = new Meeting(meetingNumber, startDate, endDate, TdlCaT);
            validator.Validate(meeting);

            Assert.AreEqual(meetingNumber, meeting.Number);
            Assert.AreEqual(startDate, meeting.Start);
            Assert.AreEqual(endDate.Date.AddDays(1).AddSeconds(-1), meeting.End);
            Assert.AreEqual(TdlCaT, meeting.Group);
        }

        /// <summary>
        /// Helper method that asserts the creation of the meeting fails
        /// </summary>
        /// <param name="group">Group meeting is for</param>
        /// <param name="existingMeetings">Meetings that already exist</param>
        /// <param name="newMeetingStart">New meeting start</param>
        /// <param name="newMeetingFinish">New meeting end</param>
        private static void AssertMeetingCreateFails_TestHelper(
            Group group,
            List<Meeting> existingMeetings,
            string newMeetingStart,
            string newMeetingFinish)
        {
            var start = DateTime.ParseExact(newMeetingStart, "dd/MM/yyyy", null);
            var end = DateTime.ParseExact(newMeetingFinish, "dd/MM/yyyy", null);
            AssertMeetingCreateFails_TestHelper(group, existingMeetings, start, end);
        }
    }
}
