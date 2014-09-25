using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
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
        [TestInitialize()]
        public void Initialize()
        {
            TdlCaT = new Group("TDL CaT");           
            var meetings = new List<Meeting>()
            {
                new Meeting(9,DateTime.ParseExact("16/06/2014","dd/MM/yyyy",null),DateTime.ParseExact("19/06/2014","dd/MM/yyyy",null),TdlCaT),
                new Meeting(8,DateTime.ParseExact("17/03/2014","dd/MM/yyyy",null),DateTime.ParseExact("20/03/2014","dd/MM/yyyy",null),TdlCaT),
                new Meeting(7,DateTime.ParseExact("28/10/2013","dd/MM/yyyy",null),DateTime.ParseExact("31/10/2013","dd/MM/yyyy",null),TdlCaT),
                new Meeting(6,DateTime.ParseExact("03/06/2013","dd/MM/yyyy",null),DateTime.ParseExact("07/06/2013","dd/MM/yyyy",null),TdlCaT),
                new Meeting(5,DateTime.ParseExact("18/02/2013","dd/MM/yyyy",null),DateTime.ParseExact("21/02/2013","dd/MM/yyyy",null),TdlCaT),
                new Meeting(4,DateTime.ParseExact("05/11/2012","dd/MM/yyyy",null),DateTime.ParseExact("09/11/2012","dd/MM/yyyy",null),TdlCaT),
                new Meeting(3,DateTime.ParseExact("11/06/2012","dd/MM/yyyy",null),DateTime.ParseExact("15/06/2012","dd/MM/yyyy",null),TdlCaT),
                new Meeting(2,DateTime.ParseExact("06/02/2012","dd/MM/yyyy",null),DateTime.ParseExact("09/02/2012","dd/MM/yyyy",null),TdlCaT),
                new Meeting(1,DateTime.ParseExact("17/10/2011","dd/MM/yyyy",null),DateTime.ParseExact("20/10/2011","dd/MM/yyyy",null),TdlCaT)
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

            //Create an open period by creating two meetings that are before and after today and add to the list
            var lastMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(25,0,0,0));
            var lastMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(20,0,0,0));
            var lastMeeting = new Meeting(10,lastMeetingStart,lastMeetingFinish,this.TdlCaT);
            existingMeetings.Add(lastMeeting);

            var nextMeetingStart = DateTime.Now.Date.Add(new TimeSpan(20, 0, 0, 0));
            var nextMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(25, 0, 0, 0));
            var nextMeeting = new Meeting(11, nextMeetingStart, nextMeetingFinish, this.TdlCaT);
            existingMeetings.Add(nextMeeting);

            var newMeetingStart = DateTime.Now.Add(new TimeSpan(23,0,0,0));
            var newMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(28, 0, 0, 0));

            AssertMeetingCreateFails_TestHelper(this.TdlCaT, existingMeetings, newMeetingStart, newMeetingFinish);

        }

        /// <summary>
        /// Ensure validator fails a meeting which ends during the currently open meeting period
        /// </summary>
        [TestMethod]
        public void MeetingEndDateClashWithOpenMeetingFails_Test()
        {
            var existingMeetings = ExistingMeetings;

            //Create an open period by creating two meetings that are before and after today and add to the list
            var lastMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(25,0,0,0));
            var lastMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(23,0,0,0));
            var lastMeeting = new Meeting(10,lastMeetingStart,lastMeetingFinish,this.TdlCaT);
            existingMeetings.Add(lastMeeting);

            var nextMeetingStart = DateTime.Now.Date.Add(new TimeSpan(20, 0, 0, 0));
            var nextMeetingFinish = DateTime.Now.Date.Add(new TimeSpan(25, 0, 0, 0));
            var nextMeeting = new Meeting(11, nextMeetingStart, nextMeetingFinish, this.TdlCaT);
            existingMeetings.Add(nextMeeting);

            var newMeetingStart = DateTime.Now.Date.Subtract(new TimeSpan(28,0,0,0));
            var newMeetingFinish = DateTime.Now.Date.Subtract(new TimeSpan(23, 0, 0, 0));

            AssertMeetingCreateFails_TestHelper(this.TdlCaT, existingMeetings, newMeetingStart, newMeetingFinish);
        }

        /// <summary>
        /// Ensure validator fails a meeting which start date clashes with meeting dates already in the database
        /// </summary>
        [TestMethod]
        public void EnsureNewMeetingStartDateClashWithExistingMeetingFails_Test()
        {

            AssertMeetingCreateFails_TestHelper(this.TdlCaT, ExistingMeetings, "19/06/2014", "24/06/2014");

        }

        /// <summary>
        /// Ensures validator fails a meeting which has an end date that clashes with an existing meeting
        /// </summary>
        [TestMethod]
        public void EnsureNewMeetingEndDateClashWithExistingMeetingFails_Test()
        {

            AssertMeetingCreateFails_TestHelper(this.TdlCaT, ExistingMeetings, "15/06/2014", "19/06/2014");
        }

        /// <summary>
        /// Helper method that asserts the creation of the meeting fails
        /// </summary>
        /// <param name="group">Group meeting is for</param>
        /// <param name="existingMeetings">Meetings that already exist</param>
        /// <param name="newMeetingStart">New meeting start</param>
        /// <param name="newMeetingFinish">New meeting end</param>
        private static void AssertMeetingCreateFails_TestHelper(Group group, List<Meeting> existingMeetings, DateTime newMeetingStart, DateTime newMeetingFinish)
        {
            try
            {
                var validator = new MeetingDateValidator(existingMeetings);

                var meeting = new Meeting(11,newMeetingStart, newMeetingFinish, group);

                validator.Validate(meeting);
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                //pass
            }
        }

        /// <summary>
        /// Helper class that attempts to create a meeting with the assertion the factory will find it valid
        /// </summary>
        /// <param name="meetingNumber">Number the meeting is to have</param>
        /// <param name="start">the start date</param>
        /// <param name="end">the end date</param>
        private void AssertMeetingCreatedSuccessfully_TestHelper(int meetingNumber, string startDate, string endDate)
        {
            AssertMeetingCreatedSuccessfully_TestHelper(meetingNumber, startDate, endDate,ExistingMeetings);
        }

        /// <summary>
        /// Helper class that attempts to create a meeting with the assertion the factory will find it valid
        /// </summary>
        /// <param name="meetingNumber">Number the meeting is to have</param>
        /// <param name="startDate">the start date</param>
        /// <param name="endDate">the end date</param>
        /// <param name="group">Group that new meeting will belong to</param>
        /// <param name="existingMeetings">Set of existing meetings to use</param>
        private void AssertMeetingCreatedSuccessfully_TestHelper(int meetingNumber, string startDate, string endDate, IEnumerable<Meeting> existingMeetings)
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
        private void AssertMeetingCreatedSuccessfully_TestHelper(int meetingNumber, DateTime startDate, DateTime endDate, IEnumerable<Meeting> existingMeetings)
        {
            var validator = new MeetingDateValidator(existingMeetings);
            var meeting = new Meeting(meetingNumber, startDate, endDate, this.TdlCaT);
            validator.Validate(meeting);

            Assert.AreEqual(meetingNumber, meeting.Number);
            Assert.AreEqual(startDate, meeting.Start);
            Assert.AreEqual(endDate, meeting.End);
            Assert.AreEqual(this.TdlCaT, meeting.Group);
        }

        /// <summary>
        /// Helper method that asserts the creation of the meeting fails
        /// </summary>
        /// <param name="group">Group meeting is for</param>
        /// <param name="existingMeetings">Meetings that already exist</param>
        /// <param name="newMeetingStart">New meeting start</param>
        /// <param name="newMeetingFinish">New meeting end</param>
        private static void AssertMeetingCreateFails_TestHelper(Group group, List<Meeting> existingMeetings, string newMeetingStart, string newMeetingFinish)
        {
            var start = DateTime.ParseExact(newMeetingStart, "dd/MM/yyyy", null);
            var end = DateTime.ParseExact(newMeetingFinish, "dd/MM/yyyy", null);
            AssertMeetingCreateFails_TestHelper(group, existingMeetings, start, end);
        }

   
    }
}
