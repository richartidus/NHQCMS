using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="Meeting"/> class
    /// </summary>
    [TestClass]
    public class Meeting_Tests
    {
        
        /// <summary>
        /// Creates a group for testing
        /// </summary>
        /// <returns></returns>
        private Group MakeGroup()
        {
            var group = new Group("TDL CaT");
            return group;
        }
        
        /// <summary>
        /// Checks that constructor for meeting works
        /// </summary>
        [TestMethod]
        public void SimpleConstructor_Test()
        {
            int meetingNumber = 2, id = 1;
            var meeting = new Meeting(meetingNumber, MakeGroup(), id);

            Assert.AreEqual(meetingNumber, meeting.Number);
            Assert.AreEqual(id, meeting.Id);
        }

        /// <summary>
        /// Ensure only valid start dates can be set
        /// </summary>
        [TestMethod]
        public void InvalidStartDatesFail_Test()
        {
            var meeting = new Meeting(2, MakeGroup());
            meeting.End = new DateTime(2014, 06, 20);

            var badValues = new DateTime[]
            {
                DateTime.MinValue,
                DateTime.MaxValue,
                new DateTime(2014,06,21) //invalid as it is after end date
            };

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<Meeting, ArgumentException, DateTime>(meeting, badValues, m => m.Start);
        }

        /// <summary>
        /// Ensures invalid end dates for meeting cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidEndDatesFail_Test()
        {
            var meeting = new Meeting(2, MakeGroup());
            meeting.Start = new DateTime(2014, 06, 15);

            var badValues = new DateTime[]
            {
                DateTime.MinValue,
                DateTime.MaxValue,
                new DateTime(2014,06,14) //invalid as it is before start date
            };

            TestHelpers.AssignInvalidValuesToProperty_TestHelper<Meeting, ArgumentException, DateTime>(meeting, badValues, m => m.End);
        }
    }
}
