using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="Meeting"/> class
    /// </summary>
    [TestClass]
    public class Meeting_Tests
    {
        /// <summary>
        /// Checks that constructor for meeting works
        /// </summary>
        [TestMethod]
        public void SimpleConstructor_Test()
        {
            int meetingNumber = 2, id = 1;
            var start = DateTime.UtcNow.Date;
            var end = DateTime.UtcNow.Date.AddDays(5);
            var meeting = new Meeting(meetingNumber, start, end, MakeGroup(), id);

            Assert.AreEqual(meetingNumber, meeting.Number);
            Assert.AreEqual(id, meeting.Id);
        }

        /// <summary>
        /// Ensure only valid start dates can be set
        /// </summary>
        [TestMethod]
        public void InvalidStartDatesFail_Test()
        {
            var badValues = new[]
            {
                DateTime.MinValue,
                DateTime.MaxValue,
                new DateTime(2014, 06, 21) // invalid as it is after end date
            };

            foreach (var badValue in badValues)
            {
                try
                {
                    var end = new DateTime(2014, 06, 20);
                    var meeting = new Meeting(2, badValue, end, MakeGroup());
                    Assert.Fail();
                }
                catch (ArgumentException)
                {
                    // pass
                }
            }
        }

        /// <summary>
        /// Ensures invalid end dates for meeting cannot be set
        /// </summary>
        [TestMethod]
        public void InvalidEndDatesFail_Test()
        {
            var badValues = new[]
            {
                DateTime.MinValue,
                DateTime.MaxValue,
                new DateTime(2014, 06, 14) // invalid as it is before start date
            };

            foreach (var badValue in badValues)
            {
                try
                {
                    var start = new DateTime(2014, 06, 15);
                    var meeting = new Meeting(2, start, badValue, MakeGroup());
                    Assert.Fail();
                }
                catch (ArgumentException)
                {
                    // pass
                }
            }
        }

        /// <summary>
        /// Ensures that the <see cref="Meeting.ToString"/> method operates as expected.
        /// </summary>
        [TestMethod]
        public void ToString_GivenMeeting_ReturnsString()
        {
            var meeting = new Meeting(1, DateTime.UtcNow, DateTime.UtcNow.AddDays(1), GroupModels.GetValidGroup());

            Assert.AreEqual($"{meeting.Group} Meeting {meeting.Number}", meeting.ToString());
        }

        /// <summary>
        /// Creates a group for testing
        /// </summary>
        /// <returns></returns>
        private Group MakeGroup()
        {
            var group = new Group("TDL CaT");
            return group;
        }
    }
}
